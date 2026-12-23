# User Management Page

The **User Management** page of StartSharp lists the user accounts, and opens a user as a page of its own, with the
profile, the roles, the permissions, the security and the activity of the account. It comes ready in
`@serenity-is/pro.extensions` as `UserManagementPage`, so an application customizes it with options or a subclass rather
than by copying it.

> The tabs of the dialog addons, and the `tabs`, `actions`, `summary`, `addons` and `entityType` options, need a version
> after 10.14.0.

## Notes and History of a User

The users are not edited in an entity dialog, but their page shows the same [dialog addons](../../dialogs/dialog-addons.md)
as a dialog of the user row would:

- A **Notes** tab, when the `UserRow` has `[EntityNotes]`, or the `EntityNotes` settings include it. See
  [Notes on Records](entity-notes.md).
- A **History** tab, for the users who can see the history of the user row. It lists the changes of the
  fields of the user, and the changes of the roles and the permissions; the sign-ins and the other events of the account
  are on the **Activity** tab. See [Audit Log](data-audit-log.md#permission-changes).
- The tabs, the buttons and the links of your own addon providers for the entity type `Administration.User`.

```csharp
[DataAuditLog, EntityNotes]
public sealed class UserRow : LoggingRow<UserRow.RowFields>, /* ... */
```

The page asks for the addons of its `localTextPrefix`. Set `entityType` if the key of your row is another one, or
`addons: false` to show none of them.

## Adding to the Page with Options

Pass the options in `Modules/Administration/User/UserPage.ts`. This adds a tab, a menu item and a line of the summary, in a
file renamed to `UserPage.tsx`, as it has JSX:

```tsx
import { panelPageInit } from "@serenity-is/corelib";
import { UserManagementPage, type UserManagementPageOptions } from "@serenity-is/pro.extensions";
import "@serenity-is/pro.extensions/pages/user-management.css";

const pageOptions: UserManagementPageOptions = {
    tabs: [{
        key: "devices",
        title: "Devices",
        count: context => context.user.entity.DeviceCount,
        create: (host, context) => {
            const grid = new UserDeviceGrid({ element: el => host.append(el), userId: context.user.id });
            return {
                update: context => grid.load(context.user.id),
                destroy: () => grid.destroy()
            };
        }
    }],
    actions: [{
        key: "send-welcome",
        title: "Send Welcome Email",
        icon: "fa fa-envelope-o",
        visible: user => user.active && !!user.email,
        onClick: context => sendWelcome(context.user.id)
    }],
    summary: user => [["Department", user.entity.DepartmentName]]
};

export default (options?: any) => panelPageInit(UserManagementPage, { sendOriginals: true, ...pageOptions, ...options });
```

- **`sendOriginals`** saves only what you changed in the roles and permissions of a user, so what another administrator saved in
  the meantime stays. It needs the `OriginalRoles` and `OriginalPermissions` properties in the update requests of your project,
  which projects created before them don't have.
- **`tabs`** come after the built-in ones. `create` runs when the tab is first shown for a user, and its contents are kept
  while the other tabs are on show, so nothing written in them is lost. Return `hasUnsavedChanges` to have the page ask
  before another user is opened.
- **`actions`** are items of the `...` menu, or buttons with `placement: "button"`.
- **`summary`** gives more lines of the summary card, as pairs of a title and a value.

The `user` has the fields that the page knows, e.g. `name`, `email` and `active`, and the record as the List service
returned it in `entity`. The context also has `showTab(key)`, and `reload()` to read the user again after you change it.
A tab can call `setCount(count)` to change the count beside its title.

For columns of the list, use the `columns` option. The profile tab shows the form of the users, so add fields to
`UserForm.cs` as usual.

## Changing the Page with a Subclass

To change the order of the built-in parts or leave one out, override the method that gives them:

| Method | What it gives |
|---|---|
| `getRecordTabs(user)` | The tabs of a user, in their order |
| `getRecordActions(user)` | The buttons and the menu items of a user |
| `getSummaryItems(user)` | The lines of the summary card |
| `renderSummaryCards(user)` | The cards beside the tabs |
| `renderPageActions()` | The buttons at the top of the list |
| `initProfileForm(grid, mode)` | Called after the fields of the form are created, e.g. to add rules to an editor |

```tsx
export class MyUserManagementPage extends UserManagementPage {

    protected override getRecordTabs(user: UserItem) {
        // the permissions are only given by the roles here
        return super.getRecordTabs(user).filter(x => x.key !== "permissions");
    }

    protected override getRecordActions(user: UserItem) {
        return super.getRecordActions(user).filter(x => x.key !== "delete");
    }
}
```

The built-in tabs are `profile`, `roles`, `permissions`, `security` and `activity`, and the built-in actions are
`impersonate`, `toggle-active` and `delete`. Leaving one out only hides it: the services check the permissions.

## The Roles Page

`RolesPage`, the [page of the roles](roles-page.md), works the same way. It shows the addons of the entity type `Administration.Role`, e.g.
the **History** tab as the `RoleRow` has `[DataAuditLog]`, and the **Notes** tab when you add `[EntityNotes]` to it. The
history has the changes of the role itself, e.g. its name, and the ones of its permissions and members.

It has the `tabs`, `actions`, `addons` and `entityType` options, and the context has the `role` as the List service
returned it, instead of the `user`:

```tsx
panelPageInit(RolesPage, {
    ...options,
    tabs: [{
        key: "reports",
        title: "Reports",
        create: (host, context) => { host.append(<RoleReports roleId={context.role.RoleId} />); }
    }]
});
```

A subclass can override `getRecordTabs(role)`, `getRecordActions(role)` and `renderPageActions()`. The built-in tabs are
`permissions` and `members`, and the built-in actions are `edit-role`, `clone-role`, `copy-from` and `delete-role`. The tab
on show stays when another role is opened, and its contents are created again for that role.

## See Also

- [Login As User](login-as-user.md)
- [Role-Based Access Control](role-based-access-control.md)
- [Dialog Addons](../../dialogs/dialog-addons.md)
