# Auto Label Pull Request

Automatically labels pull requests based on changed files and PR size. This action analyzes the files modified in a PR and applies relevant labels to help with organization and filtering.

## Features

- **Automatic File-Based Labeling**: Labels PRs based on file types and patterns
- **Size-Based Labeling**: Adds size labels (XS, S, M, L, XL) based on the number of changes
- **Customizable Patterns**: Built-in patterns for infrastructure, CI/CD, documentation, dependencies, tests, and configuration files
- **Input Validation**: Validates PR number is a valid positive integer
- **Error Handling**: Gracefully handles API failures with detailed error messages

## Supported Label Categories

| Label | Triggers |
| ------- | ---------- |
| `infrastructure` | Terraform files (.tf, .tfvars), CloudFormation, YAML, HCL |
| `ci` | GitHub workflows, Azure Pipelines, Jenkins files |
| `documentation` | Markdown files, docs folder, README files |
| `dependencies` | Package files (package.json, requirements.txt, go.mod, Cargo.toml, etc.) |
| `tests` | Test files and spec files |
| `configuration` | Config files, environment files, settings files |
| `size/XS` | < 10 changes |
| `size/S` | 10-49 changes |
| `size/M` | 50-199 changes |
| `size/L` | 200-499 changes |
| `size/XL` | 500+ changes |

## Inputs

| Input          | Description                         | Required | Default |
|:---------------|:------------------------------------|:--------:|:-------:|
| `github-token` | GitHub token for authentication     |   ✅ Yes |    -    |
| `pr-number`    | Pull request number to label        |   ✅ Yes |    -    |

## Outputs

| Output         | Description                                    |
|:--------------:|:----------------------------------------------:|
| `labels-added` | Comma-separated list of labels that were added |
| `labels-count` | Number of labels added                         |

## Usage

### Basic Usage

```yaml
name: Auto Label PR
on:
  pull_request:
    types: [opened, synchronize]

jobs:
  label:
    runs-on: ubuntu-latest
    steps:
      - name: Auto label PR
        uses: deal-nexa/dealnexa-actions/auto-label-pr@v1
        with:
          github-token: ${{ github.token }}
          pr-number: ${{ github.event.pull_request.number }}
```

### With Output Usage

```yaml
- name: Auto label PR
  id: auto-label
  uses: deal-nexa/dealnexa-actions/auto-label-pr@v1
  with:
    github-token: ${{ github.token }}
    pr-number: ${{ github.event.pull_request.number }}

- name: Display labels
  run: |
    echo "Labels added: ${{ steps.auto-label.outputs.labels-added }}"
    echo "Total count: ${{ steps.auto-label.outputs.labels-count }}"
```

### Complete Workflow Example

```yaml
name: PR Auto Label
on:
  pull_request:
    types: [opened, synchronize, reopened]

jobs:
  auto-label:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      pull-requests: write
    
    steps:
      - name: Auto label PR based on changes
        uses: deal-nexa/dealnexa-actions/auto-label-pr@v1
        with:
          github-token: ${{ github.token }}
          pr-number: ${{ github.event.pull_request.number }}
```

## Required Permissions

This action requires the following GitHub token permissions:

- `pull-requests: write` - To add labels to pull requests
- `contents: read` - To read the files changed in the PR

### Setting Permissions in Workflows

```yaml
permissions:
  contents: read
  pull-requests: write
```

## Prerequisites

### Repository Labels

Ensure your repository has the following labels created:

- `infrastructure`
- `ci`
- `documentation`
- `dependencies`
- `tests`
- `configuration`
- `size/XS`
- `size/S`
- `size/M`
- `size/L`
- `size/XL`

You can create these labels manually or use a label sync action to ensure consistency across repositories.

## How It Works

1. Fetches all files changed in the specified pull request
2. Analyzes each file against predefined patterns
3. Adds category labels based on file types and paths
4. Calculates total changes and adds appropriate size label
5. Applies all matched labels to the PR in a single operation

## Examples of Auto-Labeling

| Changed Files | Labels Applied |
| --------------- | ---------------- |
| `main.tf`, `variables.tf` | `infrastructure`, `size/S` |
| `.github/workflows/ci.yml` | `ci`, `size/XS` |
| `README.md`, `docs/guide.md` | `documentation`, `size/S` |
| `package.json`, `package-lock.json` | `dependencies`, `size/M` |
| `src/app.test.js` | `tests`, `size/XS` |
| `config/settings.json` | `configuration`, `size/XS` |

## Error Handling

This action includes comprehensive error handling:

- **Input Validation**: Validates PR number is a positive integer before processing
- **Smart Label Addition**: Attempts batch label addition first for efficiency, falls back to individual adds if needed
- **Resilient Labeling**: Skips non-existent labels and continues adding valid ones
- **Detailed Logging**: Provides clear success/failure messages for each label
- **Accurate Outputs**: Returns only successfully added labels in outputs

### Behavior with Missing Labels

If some labels don't exist in the repository:

1. **Batch attempt**: First tries to add all labels at once (most efficient)
2. **Fallback**: If batch fails, tries adding each label individually
3. **Skip failures**: Non-existent labels are skipped with a warning
4. **Continue processing**: Valid labels are still added successfully
5. **Report results**: Outputs contain only successfully added labels

**Example:**

```text
Attempting to add: infrastructure, size/M, nonexistent-label
✓ Added label: infrastructure
✓ Added label: size/M
✗ Failed to add label 'nonexistent-label': Label does not exist
Successfully added 2 label(s): infrastructure, size/M
```

### Common Errors

#### Invalid PR Number

```text
Invalid PR number: "abc". Must be a positive integer.
```

**Solution**: Ensure you're passing a valid PR number (e.g., `${{ github.event.pull_request.number }}`)

#### Missing Labels (Warning Only)

```text
Failed to add label 'nonexistent-label': Label does not exist
```

**Solution**: Create missing labels in your repository. The action will still succeed and add labels that do exist.

---
