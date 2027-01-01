[@serenity-is/corelib](../../../../README.md) / [Authorization](../README.md) / isLoggedInAsync

# Variable: isLoggedInAsync

> `let` **isLoggedInAsync**: `Promise`\<`boolean`\>

Defined in: [src/base/authorization.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/authorization.ts)

Whether the current user is logged in (asynchronous).

## Remarks

Awaits [Authorization.userDefinitionAsync](userDefinitionAsync.md) so it never blocks the UI thread.

## Example

```ts
if (await Authorization.isLoggedInAsync) {
    // user is authenticated
}
```
