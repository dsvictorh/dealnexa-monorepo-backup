# Create Pull Request

Creates a GitHub Pull Request with comprehensive metadata including labels, assignees, and reviewers. This action simplifies PR creation in automated workflows with full control over PR properties.

## Features

- **Complete PR Creation**: Create PRs with title, body, base, and head branches
- **Auto-Labeling**: Apply multiple labels during PR creation
- **Assignees & Reviewers**: Assign users and request reviews from individuals or teams
- **Output Information**: Get PR number and URL for downstream actions
- **Input Validation**: Validates required fields (title, head, base) are not empty
- **Graceful Degradation**: PR creation succeeds even if labels/assignees/reviewers fail to apply

## Inputs

| Input            | Description                                                     | Required | Default |
| Input             | Description                                                     | Required | Default |
| `github-token`   | GitHub token for authentication                                 | ✅ Yes   | -       |
| `title`          | PR title                                                        | ✅ Yes   | -       |
| `head`           | Branch where changes are implemented                            | ✅ Yes   | -       |
| `base`           | Branch to merge changes into                                    | ✅ Yes   | -       |
| `body`           | PR body/description (supports markdown)                         | ✅ Yes   | -       |
| `labels`         | Comma-separated list of labels (e.g., "release,automated")     | ❌ No    | `''`    |
| `assignees`      | Comma-separated list of GitHub usernames to assign              | ❌ No    | `''`    |
| `reviewers`      | Comma-separated list of GitHub usernames to request as reviewers| ❌ No    | `''`    |
| `team-reviewers` | Comma-separated list of GitHub team slugs for review requests   | ❌ No    | `''`    |

## Outputs

| Output      | Description                     |
| ----------- | ------------------------------- |
| `pr_number` | The number of the created PR    |
| `pr_url`    | The URL of the created PR       |

## Usage

### Basic PR Creation

```yaml
- name: Create Pull Request
  uses: deal-nexa/dealnexa-actions/create-pr@v1
  with:
    github-token: ${{ github.token }}
    title: "Release v1.2.0"
    head: "release/v1.2.0"
    base: "main"
    body: |
      ## Release v1.2.0
      
      This release includes:
      - New features
      - Bug fixes
      - Performance improvements
```

### PR with Labels and Assignees

```yaml
- name: Create PR with metadata
  uses: deal-nexa/dealnexa-actions/create-pr@v1
  with:
    github-token: ${{ github.token }}
    title: "Automated dependency updates"
    head: "deps/update-dependencies"
    base: "develop"
    body: "Updates all dependencies to latest versions"
    labels: "dependencies,automated"
    assignees: "john-doe,jane-smith"
```

### PR with Reviewers

```yaml
- name: Create PR with reviewers
  uses: deal-nexa/dealnexa-actions/create-pr@v1
  with:
    github-token: ${{ github.token }}
    title: "Feature: Add user authentication"
    head: "feature/user-auth"
    base: "develop"
    body: "Implements user authentication with OAuth2"
    labels: "feature,security"
    reviewers: "lead-developer,senior-engineer"
    team-reviewers: "security-team,backend-team"
```

### Using PR Outputs

```yaml
- name: Create Pull Request
  id: create-pr
  uses: deal-nexa/dealnexa-actions/create-pr@v1
  with:
    github-token: ${{ github.token }}
    title: "Hotfix: Critical bug fix"
    head: "hotfix/critical-issue"
    base: "main"
    body: "Fixes critical production issue"

- name: Comment on PR
  run: |
    echo "PR created: ${{ steps.create-pr.outputs.pr_url }}"
    echo "PR number: ${{ steps.create-pr.outputs.pr_number }}"

- name: Post to Slack
  uses: slackapi/slack-github-action@v1
  with:
    payload: |
      {
        "text": "New PR created: ${{ steps.create-pr.outputs.pr_url }}"
      }
```

### Complete Workflow Example

```yaml
name: Create Release PR
on:
  workflow_dispatch:
    inputs:
      version:
        description: 'Release version'
        required: true

jobs:
  create-release-pr:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      pull-requests: write
    
    steps:
      - name: Checkout repository
        uses: actions/checkout@v4
        with:
          fetch-depth: 0
      
      - name: Create release branch
        run: |
          git checkout -b release/v${{ github.event.inputs.version }}
          git push origin release/v${{ github.event.inputs.version }}
      
      - name: Generate release notes
        id: notes
        run: |
          echo "notes<<EOF" >> $GITHUB_OUTPUT
          git log --pretty=format:"- %s" HEAD~10..HEAD >> $GITHUB_OUTPUT
          echo "EOF" >> $GITHUB_OUTPUT
      
      - name: Create Pull Request
        id: create-pr
        uses: deal-nexa/dealnexa-actions/create-pr@v1
        with:
          github-token: ${{ github.token }}
          title: "Release v${{ github.event.inputs.version }}"
          head: "release/v${{ github.event.inputs.version }}"
          base: "main"
          body: |
            ## Release v${{ github.event.inputs.version }}
            
            ### Changes
            ${{ steps.notes.outputs.notes }}
            
            ---
            *Automated release PR*
          labels: "release,automated"
          reviewers: "tech-lead,qa-lead"
          team-reviewers: "release-team"
      
      - name: Output PR details
        run: |
          echo "Release PR created successfully"
          echo "PR #${{ steps.create-pr.outputs.pr_number }}"
          echo "${{ steps.create-pr.outputs.pr_url }}"
```

## Required Permissions

This action requires the following GitHub token permissions:

- `pull-requests: write` - To create pull requests and add labels
- `contents: read` - To read repository content

### Setting Permissions in Workflows

```yaml
permissions:
  contents: read
  pull-requests: write
```

## Team Reviewers

When using `team-reviewers`, ensure:

1. Teams exist in your organization
2. Teams have access to the repository
3. Use the team **slug** (not display name)
   - Example: `backend-team` not `Backend Team`

## Notes

- **Markdown Support**: The `body` input supports full GitHub-flavored markdown
- **Multiple Values**: Use commas to separate multiple labels, assignees, or reviewers
- **Whitespace Handling**: Spaces around commas are automatically trimmed
- **Empty Inputs**: Optional inputs can be left empty or omitted
- **Branch Requirements**: Both `head` and `base` branches must exist before creating the PR

## Common Use Cases

### Automated Release PRs

Create release PRs automatically when tags are pushed or on schedule.

### Dependency Updates

Create PRs for automated dependency updates from Dependabot or Renovate.

### Environment Promotion

Create PRs to promote changes between environments (dev → staging → prod).

### Hotfix Automation

Automatically create hotfix PRs from emergency branches.

## Troubleshooting

### PR Creation Fails

**Issue**: Empty title, head, or base branch  
**Solution**: The action validates that title, head, and base inputs are not empty. Ensure all required fields are provided.

**Issue**: PR creation fails with authentication error  
**Solution**: Ensure `github-token` has `pull-requests: write` permission

**Issue**: Branch not found error  
**Solution**: Verify both `head` and `base` branches exist before creating PR

**Issue**: Team reviewers not found  
**Solution**: Use team slug (lowercase with hyphens) and ensure team has repository access

### Labels/Assignees/Reviewers Not Applied

**Issue**: Labels, assignees, or reviewers not added to PR  
**Solution**: The action uses graceful degradation. If these operations fail, the PR is still created successfully and a warning is logged. Check the action logs for specific error messages.

**Common causes**:

- Labels don't exist in the repository
- Assignees/reviewers don't have repository access
- Team reviewers don't exist or lack permissions

## Error Handling

This action includes comprehensive error handling:

- **Input Validation**: Validates title, head, and base are not empty
- **Graceful Degradation**: PR creation succeeds even if metadata (labels, assignees, reviewers) fails
- **Detailed Warnings**: Non-critical failures are logged as warnings, not errors
- **Safe Outputs**: Always sets outputs (empty strings on critical failure) to prevent downstream errors

---
