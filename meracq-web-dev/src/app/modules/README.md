# Modules

The modules unit consists of the application modules that represent the visual experience. The unit consists of specific modules created for specific views and portions of the system and a shared module with reusable components, layouts and pipes.

## Generate New Module

To create a new module run the following npm command:

```shell
npm run gen:module
```

## Generate New Component in Module

To create a new component inside a module make sure a `components` folder exists and execute the following command:

```shell
npm run gen:component -- --module modules/[module-name] modules/[module-name]/components/[component-name]
```

## Generate New Page in Module

To create a new page inside a module make sure a `pages` folder exists and execute the following command:

```shell
npm run gen:page -- --module modules/[module-name] modules/[module-name]/pages/[page-name]
```

## Generate New Pipe in Module

To create a new pipe inside a module make sure a `pipes` folder exists and execute the following command:

```shell
npm run gen:pipe -- --module modules/[module-name] modules/[module-name]/pipes/[pipe-name]
```

## Generate New Shared Component

To create a new shared component inside the `shared` module execute the following command:

```shell
npm run gen:shared:component
```

## Generate New Shared Layout

To create a new shared layout inside the `shared` module execute the following command:

```shell
npm run gen:shared:layout
```

## Generate New Shared Pipe

To create a new shared pipe inside the `shared` module execute the following command:

```shell
npm run gen:shared:pipe
```
