[@serenity-is/corelib](../../../../README.md) / [Authorization](../README.md) / isPermissionInSet

# Function: isPermissionInSet()

> **isPermissionInSet**(`permissionSet`, `permission`, `isLoggedIn?`): `boolean`

Defined in: [src/base/authorization.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/authorization.ts)

Tests whether a permission hash-set contains the specified permission or expression.

## Parameters

### permissionSet

\{ \[`key`: `string`\]: `boolean`; \}

Dictionary of granted permissions (key → `true`). `null`/`undefined` yields `false`.

### permission

`string`

Permission key or expression with `&`, `|`, `!` and parentheses. `null` returns `false`.

### isLoggedIn?

`boolean` = `true`

Whether the user is logged in, which `?` in an expression asks for.

## Returns

`boolean`

`true` if the permission is implied by the set, otherwise `false`.

## Remarks

Handles logical operators: `"A&B"` requires all listed permissions, `"A|B"`
requires at least one, and `"!A"` that there isn't one. `&` binds tighter than `|`, so `"A&B|C"` is
`(A AND B) OR C`. Parentheses can group them, and a key that contains spaces or one of these
characters can be in double quotes. An exact key match is checked first before parsing operators.

## Examples

```ts
Authorization.isPermissionInSet({ "A": true, "B": true }, "A&B"); // true
```

```ts
Authorization.isPermissionInSet({ "A": true }, "A|C"); // true
```

```ts
Authorization.isPermissionInSet({ "A": true }, "A&B"); // false
```
