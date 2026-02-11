# Interceptors

The interceptors unit consists of reusable injectable http interceptors.

## Generate & Export New Interceptor

Ensure that the newly created interceptors are exported accordingly on `index.ts` and that they are referenced in `src/app/app-module.ts` inside the array parameter on the `withInterceptors` function.

To create a new interceptor run the following npm command:

```shell
npm run gen:interceptor
```
