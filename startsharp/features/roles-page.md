# Roles Page

The Roles page, *Administration / Roles*, is where you decide what each role can do and who has it. The roles are on the
left with their member counts. The selected role is on the right, with its permissions and its members on two tabs.

![The roles page with the permissions of a role](../../release-notes/img/10.9.0/roles-page.png)

A user gets every permission of every role they have. You can also grant or revoke a permission for a single user in the
[User Management Page](user-management-page.md), which wins over the roles.

## Permissions

The permission keys of the application are shown as a tree, grouped by their prefixes, e.g. *Administration* and
*Northwind*. Each group tells how many of its permissions are granted, and has a checkbox that grants or removes all of them.

- **Search permissions** finds a permission by its name.
- **Implied by** marks a permission that the role gets from another one, see
  [Implicitly Granted Permissions](implicitly-granted-permissions.md).
- **Compare with role** marks the permissions that only one of the two roles has. **Only differences** hides the others.

Changes are not saved one by one. They are counted at the top until you click **Save changes** or discard them, and the
page asks before they are lost, e.g. when you select another role. Only what you changed is saved, so what another
administrator saved in the meantime stays.

A role can have a permission that your application doesn't list anymore, e.g. after you removed a module. It is in the
**Not listed anymore** group at the end, where you can remove it but not grant it again. **Clone** and **Copy permissions
from…** leave such permissions out and tell you which ones.

## Creating a Role from Another One

| Command | What it does |
| --- | --- |
| **Clone** | Creates a role with the saved permissions of the selected one, without its members. |
| **Copy permissions from…** | Adds the permissions of another role to the selected one, or replaces them. Nothing is saved until you save the changes. |

## Members

The **Members** tab lists the users of the role. You can search them, add more, and remove them. These changes are saved at once.

## Name and Key of a Role

A role has a **Name**, and an optional **Key**. The key is what your code and settings use for the role when it should not
depend on its name, as users may rename a role. See [Role-Based Access Control](role-based-access-control.md) for checking
roles in code, and [Stable role keys](../../framework/authorization.md#stable-role-keys).

## Permissions You Can't Grant

Not everybody who can open this page should be able to grant every permission. A permission that you can't grant is locked,
and its hint tells why: only a super admin can grant it, or you don't have it yourself.

A role that has such a permission, or whose own key is limited in the settings, e.g. `Role:Board`, is locked as well. You
can't change its members, clone it or delete it, as each of these would give the permission to somebody or take it away. See
[Validating Permission Grants](../../framework/authorization.md#validating-permission-grants) for the rules and their settings.

## Notes and History

The page shows the **History** tab with the changes of the role, its permissions and its members, as the `RoleRow` of
StartSharp has `[DataAuditLog]`. It also shows the **Notes** tab when you add `[EntityNotes]` to the row. See
[Audit Log](data-audit-log.md#permission-changes) and [Notes on Records](entity-notes.md).

## Changing the Page

The page is the `RolesPage` class of `@serenity-is/pro.extensions`, which your application opens in `RolePage.ts`:

```ts
import { panelPageInit } from "@serenity-is/corelib";
import { RolesPage } from "@serenity-is/pro.extensions";

export default (options?: any) => panelPageInit(RolesPage, { sendOriginals: true, ...options });
```

With `sendOriginals`, the page tells the service what it had loaded, so the service saves only your changes. It needs the
`OriginalPermissions` property of `RolePermissionUpdateRequest`, which projects created before it don't have.

You can add tabs, buttons and menu items with its options, or change the built-in ones with a subclass. See
[The Roles Page](user-management-page.md#the-roles-page) section of the User Management Page.

The page calls the services in the `Administration/Role`, `RolePermission` and `UserRole` folders of your application, so a
rule that you add to a handler there applies to the page too.

## See Also

- [User Management Page](user-management-page.md)
- [Role-Based Access Control](role-based-access-control.md)
- [Authentication and Authorization](../../framework/authorization.md)
