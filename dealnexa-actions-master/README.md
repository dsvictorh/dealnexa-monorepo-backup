# DEAL-NEXA GitHub Actions

A collection of reusable GitHub Actions and Workflows for automating CI/CD, releases, and other common tasks across the organization repositories.

## Available Actions

| Action | Description | Documentation |
|--------|-------------|---------------|
| [Auto Label PR](auto-label-pr/) | Automatically labels PRs based on changed files and size | [View Docs](auto-label-pr/README.md) |
| [Create PR](create-pr/) | Creates pull requests with labels, assignees, and reviewers | [View Docs](create-pr/README.md) |
| [Log Message](log-message/) | Logs formatted messages to console with customizable styling | [View Docs](log-message/README.md) |

## Reusable Workflows

| Workflow | Description | Example |
|----------|-------------|---------|
| [CI - .NET](/.github/workflows/ci-dotnet.yml) | Build, test, and validate .NET projects | [Example](examples/workflows/ci-dotnet-trigger.yml) |
| [Release - Validate (.NET)](/.github/workflows/release-validate-dotnet.yml) | Validate release PR requirements (labels, version, CI) | [Example](examples/workflows/release-validate-dotnet-trigger.yml) |
| [Release - Prepare (.NET)](/.github/workflows/release-prepare-dotnet.yml) | Create release branch, update versions, and create PR | [Example](examples/workflows/release-prepare-dotnet-trigger.yml) |
| [Release - Packages (.NET)](/.github/workflows/release-packages-dotnet.yml) | Build packages, publish to NuGet, create release | [Example](examples/workflows/release-publish-dotnet-trigger.yml) |
| [Update Versions (.NET)](/.github/workflows/update-versions-dotnet.yml) | Update version numbers in .csproj files | Called by other workflows |
| [Sync Branches](/.github/workflows/sync-branches.yml) | Sync commits from source branch to target branch | [Example](examples/workflows/sync-master-to-dev.yml) |

## Quick Start

### Using Actions in Your Workflows

To use any action from this repository, reference it using the following format:

```yaml
- uses: deal-nexa/dealnexa-actions/<action-name>@<version>
```

**Example:**

```yaml
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1
  with:
    github-token: ${{ secrets.GITHUB_TOKEN }}
    pr-number: ${{ github.event.pull_request.number }}
```

### Using Reusable Workflows

To use reusable workflows from this repository, reference them in the `jobs` section:

```yaml
jobs:
  ci:
    uses: deal-nexa/dealnexa-actions/.github/workflows/ci-dotnet.yml@v1
    with:
      dotnet_version: '10.0.x'
      run_tests: true
```

**See the [examples directory](examples/workflows/) for complete workflow examples you can copy to your repository.**

### Version References

We support multiple ways to reference versions:

- **Specific version**: `@v1.0.0` - Pin to an exact release
- **Major version**: `@v1` - Always use the latest v1.x.x release
- **Branch**: `@main` - Use the latest commit on main branch (not recommended for production)
- **Commit SHA**: `@abc123` - Pin to a specific commit

**Recommended**: Use major version tags (`@v1`) for stability with automatic bug fixes and improvements.

## Examples

The [examples/workflows](examples/workflows/) directory contains ready-to-use workflow templates:

- **[pr-labeler.yml](examples/workflows/pr-labeler.yml)** - Automatically label PRs based on changed files
- **[ci-dotnet-trigger.yml](examples/workflows/ci-dotnet-trigger.yml)** - CI/CD for .NET projects
- **[release-validate-dotnet-trigger.yml](examples/workflows/release-validate-dotnet-trigger.yml)** - Validate release PR requirements
- **[release-prepare-dotnet-trigger.yml](examples/workflows/release-prepare-dotnet-trigger.yml)** - Prepare release branch and PR
- **[release-publish-dotnet-trigger.yml](examples/workflows/release-publish-dotnet-trigger.yml)** - Publish packages and create releases
- **[sync-master-to-dev.yml](examples/workflows/sync-master-to-dev.yml)** - Sync master to dev after releases

**To use:** Copy the example to your repository's `.github/workflows/` folder and customize as needed.

## Required Permissions

Most actions in this repository require specific GitHub token permissions. Always configure permissions in your workflow:

```yaml
jobs:
  example:
    runs-on: ubuntu-latest
    permissions:
      contents: read           # Read repository contents
      pull-requests: write     # Create/modify pull requests
    steps:
      # Your steps here
```

See individual action documentation for specific permission requirements.

## Versioning Strategy

This repository follows [Semantic Versioning](https://semver.org/):

- **MAJOR** version (v1.x.x → v2.x.x): Breaking changes that require workflow updates
- **MINOR** version (v1.0.x → v1.1.x): New features, backward compatible
- **PATCH** version (v1.0.0 → v1.0.1): Bug fixes, backward compatible

### Version Tags

We maintain the following tags:

- **Specific releases**: `v1.0.0`, `v1.0.1`, `v1.1.0`, etc.
- **Major version tags**: `v1`, `v2`, etc. (updated automatically to point to latest minor/patch)

### Recommended Usage

```yaml
# ✅ Recommended - Get bug fixes automatically while staying on v1
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1

# ⚠️ Use with caution - Always get latest changes (may break)
- uses: deal-nexa/dealnexa-actions/auto-label-pr@main

# ✅ Good for stability - Pin to exact version
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1.0.0
```

## Migration from Project Repository

If you're migrating from using these actions in a `.github/actions/` directory within your project:

### Migrating Actions

**Before:**

```yaml
- uses: ./.github/actions/auto-label-pr
  with:
    github-token: ${{ secrets.GITHUB_TOKEN }}
```

**After:**

```yaml
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1
  with:
    github-token: ${{ secrets.GITHUB_TOKEN }}
```

### Migrating Workflows

If you have custom workflows that can be replaced by reusable workflows:

**Before:** Individual CI workflow in each repository

**After:**

```yaml
jobs:
  ci:
    uses: deal-nexa/dealnexa-actions/.github/workflows/ci-dotnet.yml@v1
    with:
      dotnet_version: '10.0.x'
```

**Steps:**

1. Review the [examples directory](examples/workflows/) for templates
2. Update workflow files to reference `deal-nexa/dealnexa-actions/...@v1`
3. Remove the local `.github/actions/` directory (if applicable)
4. Test workflows to ensure everything works correctly

## Contributing

### Adding New Actions

1. Create a new directory at the root level: `<action-name>/`
2. Add `action.yml` with the action definition
3. Create comprehensive `README.md` documentation
4. Update this main README to include the new action
5. Submit a pull request

### Adding New Reusable Workflows

1. Create workflow in `.github/workflows/<workflow-name>.yml`
2. Add `workflow_call` trigger with appropriate inputs
3. Create example usage in `examples/workflows/<workflow-name>-trigger.yml`
4. Update this main README to include the new workflow
5. Submit a pull request

### Updating Existing Actions

1. Make changes to the action files
2. Update documentation if needed
3. Follow semantic versioning for release tags
4. Test thoroughly before releasing

### Documentation Requirements

Each action must include:

- Clear description of purpose
- Complete input/output documentation
- Usage examples
- Required permissions

## Support

For issues, questions, or contributions:

- Open an issue in this repository
- Contact the DevOps team

## Resources

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [Creating Custom Actions](https://docs.github.com/en/actions/creating-actions)
- [Workflow Syntax](https://docs.github.com/en/actions/reference/workflow-syntax-for-github-actions)

---
