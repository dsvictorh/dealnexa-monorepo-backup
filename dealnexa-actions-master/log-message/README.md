# Log Message

Logs formatted messages to the GitHub Actions console with customizable titles, content, types, and optional emojis. Perfect for creating clear, visually organized output in your workflows.

## Features

- **Formatted Output**: Creates visually distinct messages with clear boundaries
- **Message Types**: Support for info, success, warning, and error types
- **Optional Emojis**: Add emojis to make messages more visual (can be disabled)
- **Multiline Support**: Handle multiple lines of content with proper formatting
- **Simple Integration**: Easy to use in any step of your workflow
- **Input Validation**: Validates message type is one of the supported values

## Inputs

| Input | Description | Required | Default |
| ------- | ------------- | ---------- | --------- |
| `title` | Title of the log message | ✅ Yes | - |
| `message` | Content/body of the log message (supports multiple lines) | ❌ No | `''` |
| `type` | Type of message: `info`, `success`, `warning`, `error` | ❌ No | `info` |
| `emoji` | Custom emoji to display (overrides type default) | ❌ No | `''` |
| `use-emoji` | Whether to use emojis in the title (`true`/`false`) | ❌ No | `false` |

## Message Types and Default Emojis

| Type | Default Emoji | Use Case |
| ------ | --------------- | ---------- |
| `info` | ℹ | General information |
| `success` | ✓ | Successful operations |
| `warning` | ⚠ | Warnings and cautions |
| `error` | ✗ | Errors and failures |

## Usage

### Basic Message

```yaml
- name: Log deployment start
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Starting Deployment"
```

### Message with Content

```yaml
- name: Log configuration
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Configuration Details"
    message: |
      Environment: Production
      Region: us-east-1
      Instance Type: t3.medium
```

### Success Message with Emoji

```yaml
- name: Log success
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Deployment Successful"
    type: "success"
    use-emoji: "true"
    message: "Application deployed to production successfully"
```

### Warning Message

```yaml
- name: Log warning
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Deprecation Warning"
    type: "warning"
    use-emoji: "true"
    message: |
      The old API endpoint will be deprecated on 2025-12-31
      Please migrate to the new endpoint
```

### Error Message

```yaml
- name: Log error
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Build Failed"
    type: "error"
    use-emoji: "true"
    message: "Compilation failed with 3 errors"
```

### Custom Emoji

```yaml
- name: Log with custom emoji
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Rocket Launch"
    emoji: "🚀"
    use-emoji: "true"
    message: "Application is now live!"
```

### Complete Workflow Example

```yaml
name: Deploy Application
on:
  push:
    branches: [main]

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Log deployment start
        uses: deal-nexa/dealnexa-actions/log-message@v1
        with:
          title: "Starting Deployment Process"
          type: "info"
          use-emoji: "true"
          message: |
            Branch: ${{ github.ref_name }}
            Commit: ${{ github.sha }}
            Triggered by: ${{ github.actor }}
      
      - name: Build application
        run: npm run build
      
      - name: Log build completion
        uses: deal-nexa/dealnexa-actions/log-message@v1
        with:
          title: "Build Completed"
          type: "success"
          use-emoji: "true"
      
      - name: Deploy to production
        run: ./deploy.sh
      
      - name: Log deployment success
        uses: deal-nexa/dealnexa-actions/log-message@v1
        with:
          title: "Deployment Successful"
          type: "success"
          use-emoji: "true"
          message: |
            Application deployed successfully!
            URL: https://app.example.com
            Version: ${{ github.sha }}
      
      - name: Log deployment failure
        if: failure()
        uses: deal-nexa/dealnexa-actions/log-message@v1
        with:
          title: "Deployment Failed"
          type: "error"
          use-emoji: "true"
          message: |
            The deployment process encountered an error.
            Please check the logs for more details.
```

## Output Format

The action creates formatted console output like this:

### Without Emoji

```text
============================================================
   Starting Deployment
============================================================
```

### With Emoji (Success Type)

```text
============================================================
   ✓ Deployment Successful
============================================================

 Application deployed to production successfully

============================================================
```

### With Message Content

```text
============================================================
   Configuration Details
============================================================

 Environment: Production
 Region: us-east-1
 Instance Type: t3.medium

============================================================
```

## Required Permissions

This action does not require any special GitHub token permissions as it only writes to the console output.

## Use Cases

### Workflow Section Markers

Use log messages to clearly separate different sections of your workflow for better readability.

```yaml
- name: Section - Build
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "BUILD PHASE"
    type: "info"
    use-emoji: "true"

# Build steps...

- name: Section - Test
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "TEST PHASE"
    type: "info"
    use-emoji: "true"

# Test steps...
```

### Configuration Summary

Display important configuration information at the start of a workflow.

```yaml
- name: Display configuration
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Workflow Configuration"
    message: |
      Environment: ${{ inputs.environment }}
      Version: ${{ inputs.version }}
      Dry Run: ${{ inputs.dry-run }}
```

### Status Updates

Provide clear status updates throughout long-running workflows.

```yaml
- name: Update - Database migration
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Running Database Migrations"
    type: "info"
    use-emoji: "true"
    message: "This may take several minutes..."
```

### Error Reporting

Create clear, formatted error messages when failures occur.

```yaml
- name: Report error
  if: failure()
  uses: deal-nexa/dealnexa-actions/log-message@v1
  with:
    title: "Workflow Failed"
    type: "error"
    use-emoji: "true"
    message: |
      Step: ${{ steps.failing-step.name }}
      Exit Code: ${{ steps.failing-step.outputs.exit-code }}
      Please review the logs and try again.
```

## Tips

- **Visibility**: Use emojis in CI/CD pipelines to make different message types quickly identifiable
- **Multiline Content**: Use YAML's `|` syntax for multiline messages to preserve formatting
- **Conditional Messages**: Combine with GitHub Actions conditions (`if:`) to show messages only when needed
- **Variable Substitution**: Use GitHub Actions expressions in messages to show dynamic content

## Notes

- Messages are written to stdout and appear in the GitHub Actions log
- Multiline messages are automatically indented for better readability
- Empty messages will only show the title section
- The emoji parameter overrides the default emoji for the specified type
- **Input Validation**: The `type` parameter is validated and must be one of: `info`, `success`, `warning`, or `error`. Invalid values will fail the action with a clear error message.

---
