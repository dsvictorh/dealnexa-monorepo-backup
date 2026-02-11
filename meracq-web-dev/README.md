# Meracq Web

This repository stores the source code for the Merge & Acquisitions platform web application.

## Development Prerequisites

- Node.js (v25+)

## Development Setup

1. Run `npm install` to restore project packages.
2. Copy `src/environments/environment.ts` file in the same directory and rename the copy `environment.local.ts` to run local environment and override development services to local services as needed.
3. Install all required VS Code extensions to work on the project.
4. Before sending any commit make sure to run `npm run precommit` and fix all linting errors.

**IMPORTANT**: Do not create any angular elements without using the `package.json` commands. If a command is not present for something discuss with your lead and use one time or create the appropriate reusable command.

For all non-shared commands execute the commmand specifying the full path of the element and the module it will belong to in the `--module` flag:

```shell
# Create a page in a module example
npm run gen:page -- --module modules/my-module modules/my-module/pages/my-new-page

# Create a component in a module example
npm run gen:component -- --module modules/my-module modules/my-module/components/my-new-component
```

### VS Code Extensions

- [Prettier](https://marketplace.visualstudio.com/items?itemName=esbenp.prettier-vscode)
- [Angular Language Service](https://marketplace.visualstudio.com/items?itemName=Angular.ng-template)

## Units Instructions

Please read through every specific unit's instructions before working with the files contained to ensure standards are kept:

### Units

- [APIs Instructions](src/app/apis/README.md)
- [Common Instructions](src/app/common/README.md)
- [Guards Instructions](src/app/guards/README.md)
- [Interceptors Instructions](src/app/interceptors/README.md)
- [Models Instructions](src/app/models/README.md)
- [Modules Instructions](src/app/modules/README.md)
- [Services Instructions](src/app/services/README.md)
- [Styles Instructions](src/app/styles/README.md)

### Naming Convention

All folders and files need to be formatted with lowercase letters separated by hyphens in between words and respect the suffixes and prefixes described in every unit's README.

### Create New Unit

To create a new unit approval from development leadership must be given, a folder must be created with a `README.md` file to explain its use and standards. Also an alias entry on paths in `tsconfig.json` needs to be created with the format `@meracq/[unit-name]` for clean importing standards and linting rules.
