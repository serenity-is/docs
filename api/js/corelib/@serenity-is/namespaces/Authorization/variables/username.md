[@serenity-is/corelib](../../../../README.md) / [Authorization](../README.md) / username

# Variable: username

> `let` **username**: `string`

Defined in: [src/base/authorization.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/authorization.ts)

Username of the currently logged-in user (synchronous).

## Remarks

Getter over [Authorization.userDefinition](userDefinition.md)`.Username`. Prefer
[Authorization.usernameAsync](usernameAsync.md) if `UserData` may not be loaded yet.
Returns `undefined` when no user is logged in.

## Example

```ts
const name = Authorization.username;
```
