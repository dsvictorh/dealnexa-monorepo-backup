# Validate Team Membership

Validates that the current GitHub Actions user is a member of a specified GitHub team. Perfect for enforcing access control on sensitive operations like releases, deployments, and other privileged workflow actions.

## Features

- **Access Control**: Restrict workflow execution to authorized team members only
- **GitHub App Integration**: Uses GitHub App tokens for elevated permissions
- **Clear Error Messages**: Provides detailed feedback for different failure scenarios
- **Team Debugging**: Lists team members in logs to help troubleshoot access issues
- **Customizable Messages**: Configure error messages to match your use case
- **Automatic Validation**: Validates team exists and permissions are configured correctly

## Inputs

| Input | Description | Required | Default |
| ------- | ------------- | ---------- | --------- |
| `app_id` | GitHub App ID for elevated permissions | ✅ Yes | - |
| `app_private_key` | GitHub App Private Key for elevated permissions | ✅ Yes | - |
| `team_slug` | GitHub team slug to check membership against (leave empty to skip validation) | ❌ No | `''` |
| `username` | GitHub username to validate (defaults to workflow actor) | ❌ No | `''` |
| `error_message` | Custom error message to display if user is not a member | ❌ No | `is not a member of the team. Only team members can perform this action.` |

## Outputs

| Output | Description |
| -------- | ------------- |
| `is_member` | Whether the user is a member of the team (`'true'`, `'false'`, or `'skipped'`) |
| `team_member_count` | Number of members in the team (or `'0'` if skipped) |
| `validated_username` | The username that was validated |

## Usage

### Basic Usage

```yaml
- name: Validate user permissions
  uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
  with:
    app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
    app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
    team_slug: 'release-approvers'
```

### With Custom Error Message

```yaml
- name: Validate deployment permissions
  uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
  with:
    app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
    app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
    team_slug: 'deployment-team'
    error_message: 'is not authorized to deploy to production. Please contact a deployment team member.'
```

### Using Organization Variables

```yaml
- name: Validate release permissions
  uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
  with:
    app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
    app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
    team_slug: ${{ vars.RELEASE_APPROVERS_TEAM_NAME }}
    error_message: 'is not a member of the release approvers team. Only release approvers can trigger releases.'
```

### Optional Validation (Skip if No Team Configured)

```yaml
- name: Validate permissions (if team configured)
  id: validate
  uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
  with:
    app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
    app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
    team_slug: ${{ vars.RELEASE_APPROVERS_TEAM_NAME || '' }}  # Empty if not set

- name: Check validation result
  run: |
    echo "Validation result: ${{ steps.validate.outputs.is_member }}"
    if [ "${{ steps.validate.outputs.is_member }}" = "skipped" ]; then
      echo "No team validation configured"
    fi
```

### Validate Specific User

```yaml
- name: Validate specific user
  uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
  with:
    app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
    app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
    team_slug: 'deployment-team'
    username: 'johndoe'
```

### Using Outputs Without Failing

```yaml
- name: Check team membership
  id: check
  continue-on-error: true
  uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
  with:
    app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
    app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
    team_slug: 'release-approvers'

- name: Show membership info
  run: |
    echo "Is member: ${{ steps.check.outputs.is_member }}"
    echo "Team size: ${{ steps.check.outputs.team_member_count }}"
    echo "User checked: ${{ steps.check.outputs.validated_username }}"

- name: Run if authorized
  if: steps.check.outputs.is_member == 'true'
  run: echo "User is authorized to proceed"

### Complete Workflow Example

```yaml
name: Release - Publish Packages

on:
  workflow_dispatch:
  pull_request:
    types: [closed]

permissions:
  contents: write
  packages: write

jobs:
  validate-permissions:
    # Only validate on manual triggers
    if: github.event_name == 'workflow_dispatch'
    runs-on: ubuntu-latest
    outputs:
      is_authorized: ${{ steps.validate.outputs.is_member }}
    steps:
      - name: Checkout code
        uses: actions/checkout@v6
      
      - name: Validate user is release approver
        id: validate
        uses: deal-nexa/dealnexa-actions/validate-team-membership@v1
        with:
          app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
          app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
          team_slug: ${{ vars.RELEASE_APPROVERS_TEAM_NAME }}
          error_message: 'is not authorized to trigger releases. Please contact a release approver.'

  release:
    needs: validate-permissions
    if: |
      always() &&
      (needs.validate-permissions.result == 'success' || needs.validate-permissions.result == 'skipped')
    runs-on: ubuntu-latest
    steps:
      - name: Checkout code
        uses: actions/checkout@v6
      
      - name: Build and publish packages
        run: ./scripts/publish-packages.sh
      
      - name: Create GitHub release
        uses: actions/create-release@v1
        with:
          tag_name: v${{ github.event.inputs.version }}
          release_name: Release v${{ github.event.inputs.version }}
```

## Output Format

When the action runs, it produces detailed console output:

### Validation Skipped

```text
Team slug not provided - skipping validation
```

**Outputs:**

- `is_member`: `'skipped'`
- `team_member_count`: `'0'`
- `validated_username`: `'actor-name'`

### Successful Validation

```text
Checking membership for user: johndoe
Team slug: release-approvers
Organization: my-org

Attempting to list team members...
Found 5 members in team
✓ User johndoe is a member of release-approvers team
```

**Outputs:**

- `is_member`: `'true'`
- `team_member_count`: `'5'`
- `validated_username`: `'johndoe'`

### Failed Validation (User Not a Member)

```text
Checking membership for user: unauthorizeduser
Team slug: release-approvers
Organization: my-org

Attempting to list team members...
Found 5 members in team
Available members: alice, bob, charlie, johndoe, jane
Error: User unauthorizeduser is not authorized to trigger releases. Please contact a release approver.
```

**Outputs:**

- `is_member`: `'false'`
- `team_member_count`: `'5'`
- `validated_username`: `'unauthorizeduser'`

## Required Permissions

### GitHub App Permissions

The GitHub App used must have the following organization-level permissions:

- **Organization permissions: Members = Read-only**

### Workflow Permissions

No special workflow permissions are required beyond what's needed to run the workflow itself.

## Error Scenarios

The action handles several error scenarios with clear, actionable messages:

### Team Not Found (404)

```text
Team release-approvers not found or GitHub App lacks permissions. 
Verify: 1) Team exists, 2) App has 'Organization permissions: Members = Read'
```

**Solution**: Verify team exists and GitHub App has correct permissions.

### Insufficient Permissions (403)

```text
GitHub App lacks permissions to read team members. 
Grant 'Organization permissions: Members = Read-only' to the app.
```

**Solution**: Update GitHub App permissions in organization settings.

### User Not a Member

```text
User johndoe is not a member of release-approvers team. 
Only release approvers can manually trigger releases.
```

**Solution**: Add user to the team or use a different account.

## Tips

- **Use Organization Variables**: Store team slugs as organization variables (`${{ vars.TEAM_NAME }}`) for centralized management and easy updates
- **Optional Validation**: Leave `team_slug` empty to skip validation - useful for workflows that conditionally require team membership
- **Conditional Validation**: Use `if: github.event_name == 'workflow_dispatch'` to only validate on manual triggers, not automated ones
- **Team Slug Format**: Team slugs are lowercase, hyphenated versions of team names (e.g., "Release Approvers" becomes "release-approvers")
- **Multiple Teams**: For workflows requiring multiple team checks, add separate validation steps for each team
- **Error Message Context**: Customize error messages to include helpful information like who to contact or what access is needed
- **Combine with Needs**: Use `needs: validate-permissions` on subsequent jobs to ensure validation passes before execution
- **Use Outputs for Flexibility**: Use `continue-on-error: true` with outputs to check membership without failing the workflow
- **Check Specific Users**: Use the `username` input to validate arbitrary users instead of just the workflow actor
- **Skip Detection**: Check if `outputs.is_member == 'skipped'` to handle cases where no team was configured

## Notes

- The action uses GitHub App authentication for organization-level permissions
- Team membership is checked at workflow runtime, not at workflow configuration time
- The action will list team members in logs (useful for debugging, but be aware of privacy considerations)
- Failed validation will cause the workflow to fail, preventing subsequent jobs from running (unless `continue-on-error: true` is used)
- The action requires a GitHub App with organization member read permissions; personal access tokens (PATs) cannot access this API
- Team slugs must match exactly (case-sensitive in API calls, though GitHub typically uses lowercase)
- When `team_slug` is empty or not provided, validation is skipped and outputs are set with `is_member: 'skipped'`
- Outputs are always set (`is_member`, `team_member_count`, `validated_username`) regardless of validation result
- The `username` input defaults to `context.actor` (the user who triggered the workflow) if not specified

---
