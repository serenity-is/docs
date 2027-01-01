[@serenity-is/corelib](../../../../README.md) / [Authorization](../README.md) / usernameAsync

# Variable: usernameAsync

> `let` **usernameAsync**: `Promise`\<`string`\>

Defined in: [src/base/authorization.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/authorization.ts)

Username of the currently logged-in user (asynchronous).

## Remarks

Awaits [Authorization.userDefinitionAsync](userDefinitionAsync.md).

## Example

```ts
const name = await Authorization.usernameAsync;
```
