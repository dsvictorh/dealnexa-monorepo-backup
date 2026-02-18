# Common

The common unit consists of reusable utilities that are used throughout the application. All files created inside the different modules inside this unit need to be exported in each folder's respective `index.ts` file.

## Common Modules

- **Constants**: constant literal values.
- **Dtos**: type definitions and validators for expected values to pass and receive on API calls.
- **Enums**: enum definitons and helper objects for those enums.
- **Extensions**: extension methods made available through an import in app.ts
- **Interfaces**: generic type definitions for short lived values, parameters or type enforcement of reusable functionality. DO NOT USE TO DEFINE STATEFUL OBJECTS IN THE APP, USE MODELS INSTEAD.
- **Utils**: generic functional utilities.

## Define new common folder

Ensure that the newly common folder has an `index.ts` file created inside to allow for module export rules.
