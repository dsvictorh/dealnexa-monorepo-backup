# auth0-cli

CLI for deploying Auth0 actions and templates from CI/CD pipelines.

## Install

```bash
npm install
npm run build
```

## Setup

Create `.env` file:
```bash
AUTH0_DOMAIN=your-tenant.auth0.com
AUTH0_CLIENT_ID=your_client_id
AUTH0_CLIENT_SECRET=your_client_secret
```

## Usage

Deploy actions:
```bash
npm run deploy:actions
```

Deploy templates:
```bash
npm run deploy:templates
```

## File Structure

Actions in `./auth0/actions/`:
- `action-name.action.js` - action code
- `action-name.config.json` - action config

Templates in `./auth0/templates/`:
- `template-name.template.html` - email template
- `template-name.config.json` - template config

## Action Config

```json
{
  "name": "Add Custom Claims",
  "trigger": "post-login",
  "runtime": "node20",
  "secrets": [
    {
      "name": "API_KEY",
      "value": "ENV:MY_API_KEY"
    }
  ],
  "dependencies": []
}
```

Secrets with `ENV:` prefix pull from environment variables.

## Template Config

```json
{
  "template": "verify_email",
  "from": "noreply@example.com",
  "subject": "Verify your email",
  "syntax": "liquid",
  "enabled": true
}
```

Email provider must be configured in Auth0 Dashboard before deploying templates.

## Auth0 Action Triggers & Email Templates

- Auth0 Action Triggers: https://auth0.com/docs/customize/actions/triggers
- Auth0 Email Templates: https://auth0.com/docs/customize/email/templates

### Used Triggers
- post-login

### Used Email Templates
- verify_email

Refer to the above Auth0 documentation for the full list of supported triggers and templates. Invalid values will be handled by Auth0.

## CI/CD

GitHub Actions:
```yaml
- name: Deploy Auth0 Actions
  env:
    AUTH0_DOMAIN: ${{ secrets.AUTH0_DOMAIN }}
    AUTH0_CLIENT_ID: ${{ secrets.AUTH0_CLIENT_ID }}
    AUTH0_CLIENT_SECRET: ${{ secrets.AUTH0_CLIENT_SECRET }}
  run: |
    npm run build
    npm run deploy:actions
```
