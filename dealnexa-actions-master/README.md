# DEAL-NEXA GitHub Actions

A collection of reusable GitHub Actions and Workflows for automating CI/CD, releases, and other common tasks across the organization repositories.

## Usage In Projects

The [_examples/](_examples/) directory contains ready-to-use workflow templates ready to use on your own repositories.

**To use:** Copy the exact folders and file structure from the `all-languages` folder and the specific technology's example folder to your repository's root folder and customize as needed. DO NOT copy the `README.md` file in each language root folder, they are instructions of what values to replace. Other `README.md` files inside subfolders you do copy.

## Key Features

- **Complete CI/CD Pipelines**: Ready-to-use workflows for .NET and Docker projects
- **Automated Releases**: End-to-end release automation with validation, preparation, and publishing
- **Docker Support**: Build and publish multi-architecture Docker images to GHCR
- **Smart Image Naming**: Flexible registry configuration with automatic path composition
- **Enhanced Security**: Uses GitHub App tokens for elevated permissions and `github.actor` for GHCR authentication
- **Branch Synchronization**: Automatic branch syncing after releases
- **PR Automation**: Auto-labeling based on file changes and PR size

## Available Actions

| Action                          | Description                                                  | Documentation                        |
| ------------------------------- | ------------------------------------------------------------ | ------------------------------------ |
| [Auto Label PR](auto-label-pr/) | Automatically labels PRs based on changed files and size     | [View Docs](auto-label-pr/README.md) |
| [Create PR](create-pr/)         | Creates pull requests with labels, assignees, and reviewers  | [View Docs](create-pr/README.md)     |
| [Log Message](log-message/)     | Logs formatted messages to console with customizable styling | [View Docs](log-message/README.md)   |

## Reusable Workflows

### .NET Workflows

| Workflow                                                                    | Description                                            | Example                                                           |
| --------------------------------------------------------------------------- | ------------------------------------------------------ | ----------------------------------------------------------------- |
| [CI - .NET](/.github/workflows/ci-dotnet.yml)                               | Build, test, and validate .NET projects                | [Example](_examples/workflows/ci-dotnet-trigger.yml)               |
| [Release - Validate (.NET)](/.github/workflows/release-validate-dotnet.yml) | Validate release PR requirements (labels, version, CI) | [Example](_examples/workflows/release-validate-dotnet-trigger.yml) |
| [Release - Prepare (.NET)](/.github/workflows/release-prepare-dotnet.yml)   | Create release branch, update versions, and create PR  | [Example](_examples/workflows/release-prepare-dotnet-trigger.yml)  |
| [Release - Packages (.NET)](/.github/workflows/release-packages-dotnet.yml) | Build packages, publish to NuGet, create release       | [Example](_examples/workflows/release-packages-dotnet-trigger.yml) |
| [Update Versions (.NET)](/.github/workflows/update-versions-dotnet.yml)     | Update version numbers in .csproj files                | Called by other workflows                                         |

### Docker Workflows

| Workflow                                                                      | Description                                   | Example                                                           |
| ----------------------------------------------------------------------------- | --------------------------------------------- | ----------------------------------------------------------------- |
| [CI - Docker](/.github/workflows/ci-docker.yml)                               | Build and validate Docker images              | [Example](_examples/workflows/ci-docker-trigger.yml)               |
| [Release - Validate (Docker)](/.github/workflows/release-validate-docker.yml) | Validate Docker release PR requirements       | [Example](_examples/workflows/release-validate-docker-trigger.yml) |
| [Release - Prepare (Docker)](/.github/workflows/release-prepare-docker.yml)   | Create Docker release branch and PR           | [Example](_examples/workflows/release-prepare-docker-trigger.yml)  |
| [Release - Image (Docker)](/.github/workflows/release-image-docker.yml)       | Build, tag, and publish Docker images to GHCR | [Example](_examples/workflows/release-image-docker-trigger.yml)    |

### General Workflows

| Workflow                                              | Description                                      | Example                                              |
| ----------------------------------------------------- | ------------------------------------------------ | ---------------------------------------------------- |
| [Sync Branches](/.github/workflows/sync-branches.yml) | Sync commits from source branch to target branch | [Example](_examples/workflows/sync-master-to-dev.yml) |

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
    github-token: ${{ github.token }}
    pr-number: ${{ github.event.pull_request.number }}
```

### Using Reusable Workflows

To use reusable workflows from this repository, reference them in the `jobs` section:

#### .NET Example

```yaml
jobs:
  ci:
    uses: deal-nexa/dealnexa-actions/.github/workflows/ci-dotnet.yml@v1
    with:
      dotnet_version: '10.0.x'
      run_tests: true
```

#### Docker Example

```yaml
jobs:
  release:
    uses: deal-nexa/dealnexa-actions/.github/workflows/release-image-docker.yml@v2
    with:
      image_name: 'my-service'
      registry: 'ghcr.io'
      registry_subcontext: 'deal-nexa'
      platforms: 'linux/amd64,linux/arm64'
    secrets:
      app_id: ${{ secrets.DEVOPS_ENGINE_APP_ID }}
      app_private_key: ${{ secrets.DEVOPS_ENGINE_PRIVATE_KEY }}
```

**See the [examples directory](_examples/workflows/) for complete workflow examples you can copy to your repository.**

## Docker Workflows Features

The Docker workflows provide comprehensive support for building and releasing containerized applications:

### Smart Image Naming

The Docker release workflow automatically handles image naming with flexible configuration:

- **Registry Configuration**: Supports any container registry (defaults to GHCR)
- **Subcontext Support**: Optional registry subcontext/organization path
- **Automatic Path Composition**: Intelligently combines registry, subcontext, and image name
- **Duplicate Prevention**: Detects and handles full image paths (e.g., `ghcr.io/org/image`)

**Examples:**

```yaml
# Simple image name - automatically prepends registry and subcontext
image_name: 'my-service'
# Result: ghcr.io/deal-nexa/my-service

# Full image path - uses as-is without duplication
image_name: 'ghcr.io/deal-nexa/my-service'
# Result: ghcr.io/deal-nexa/my-service (no duplication)

# Custom registry without subcontext
registry: 'docker.io'
registry_subcontext: ''
image_name: 'myorg/service'
# Result: docker.io/myorg/service
```

### Multi-Architecture Builds

Build and publish images for multiple platforms:

```yaml
platforms: 'linux/amd64,linux/arm64'  # Multi-arch support
```

### Version Management

Supports multiple versioning strategies:

- Auto-detection from VERSION.txt or version source file
- Manual version specification via workflow input
- Extraction from release branch names
- Automatic semantic version tags (major, minor, patch)
- Optional `latest` tag creation

### GHCR Authentication

Properly configured for GitHub Container Registry:

- Uses `github.actor` for username (per official docker/login-action docs)
- Supports custom registry credentials via secrets
- Automatic token management with `github.token`
- Fallback to custom PAT for enhanced permissions

### Version References

We support multiple ways to reference versions:

- **Specific version**: `@v1.0.0` - Pin to an exact release
- **Major version**: `@v1` - Always use the latest v1.x.x release
- **Branch**: `@main` - Use the latest commit on main branch (not recommended for production)
- **Commit SHA**: `@abc123` - Pin to a specific commit

**Recommended**: Use major version tags (`@v1`) for stability with automatic bug fixes and improvements.

## Required Permissions

Most actions and workflows in this repository require specific GitHub token permissions. Always configure permissions in your workflow:

### Basic Permissions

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

### Release Workflows Permissions

For release workflows (especially Docker image publishing):

```yaml
permissions:
  contents: write        # Create releases and tags
  pull-requests: write   # Manage release PRs
  packages: write        # Publish to GitHub Packages/GHCR
  attestations: write    # Create attestations
  id-token: write        # OIDC token for attestations
```

### Token Usage Best Practices

- Use `github.token` for standard operations (automatically has workflow permissions)
- Use GitHub App tokens (`app_id` + `app_private_key`) for elevated permissions
- For GHCR authentication, use `github.actor` as username
- Custom PATs via secrets for cross-repository or enhanced permissions

See individual action/workflow documentation for specific permission requirements.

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
# Recommended - Get bug fixes automatically while staying on v1
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1

# Use with caution - Always get latest changes (may break)
- uses: deal-nexa/dealnexa-actions/auto-label-pr@main

# Good for stability - Pin to exact version
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1.0.0
```

## Migration from Project Repository

If you're migrating from using these actions in a `.github/actions/` directory within your project:

### Migrating Actions

**Before:**

```yaml
- uses: ./.github/actions/auto-label-pr
  with:
    github-token: ${{ github.token }}
```

**After:**

```yaml
- uses: deal-nexa/dealnexa-actions/auto-label-pr@v1
  with:
    github-token: ${{ github.token }}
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

1. Review the [examples directory](_examples/) for templates and navigate to the specific language `.github/workflows/` directory  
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
3. Create example usage in `_examples/workflows/<workflow-name>-trigger.yml`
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

