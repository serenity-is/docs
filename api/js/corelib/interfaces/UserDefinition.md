[@serenity-is/corelib](../README.md) / UserDefinition

# Interface: UserDefinition

Defined in: [src/base/userdefinition.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/userdefinition.ts)

Describes the currently authenticated user as resolved on the client.
Typically populated from the server's user definition script.

## Properties

### DisplayName?

> `optional` **DisplayName**: `string`

Human-readable display name of the current user.

***

### IsAdmin?

> `optional` **IsAdmin**: `boolean`

Whether the user is a super-admin with implicit access to all permissions.
This is distinct from membership in an Administrators role, which may not
grant every permission individually.

***

### Permissions?

> `optional` **Permissions**: `object`

Map of permission keys granted to the user (explicitly or via roles).
Client-side checks should only drive UI enable/disable; always re-validate
permissions on the server.

#### Index Signature

\[`key`: `string`\]: `boolean`

***

### Username?

> `optional` **Username**: `string`

Username / login name of the current user.
