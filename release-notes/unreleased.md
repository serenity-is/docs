# Unreleased

These notes cover the changes in Serenity and StartSharp since 10.15.0. For a complete list, see the [Serenity Change Log](https://github.com/serenity-is/Serenity/blob/master/CHANGELOG.md).

This release brings a global search to StartSharp, in a new header over the sidebar and the page. Ctrl+S keeps a dialog open again, and dialogs are more careful with edits that are not saved yet.

## Global Search (StartSharp)

The search finds the pages, records and commands of your application in one place. Press `Ctrl+K` or `/` anywhere in a page, or click the search in the header:

![The search box over the Orders page, with the customers and orders found for "alfreds"](img/unreleased/global-search.png)

What you type still filters the menus of the sidebar. Before you type, the box lists the records you opened recently. You can also search more precisely:

| Text | Finds |
| --- | --- |
| `order: alfreds` | Only the orders |
| `#10248` | The record with that number, in any type |
| `> dark` | Only the commands |

Commands create a record, change the language or the theme, or run your own code:

![The search box with the commands, such as New Order and New Customer](img/unreleased/global-search-commands.png)

Add `[GlobalSearch]` to a row to make its records searchable:

```cs
[GlobalSearch(DisplayFields = [nameof(CustomerCompanyName), nameof(OrderDate)], ValueField = nameof(Total))]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow, INameRow
```

Records are found by their `[QuickSearch]` fields, with the list handler of the row. Users only find the records they can read. A rule that only your endpoint has does not apply, so move it to the list handler before you add the attribute.

Add your own commands with `GlobalSearch.addCommands`, and other records with an `IGlobalSearchProvider`. The `GlobalSearch` section of `appsettings.json` can turn a type off or give it a short name.

New StartSharp projects have the search, and [existing ones can add it](#adding-the-global-search-to-an-existing-project). See [Global Search](../startsharp/features/global-search.md) for the options.

## Application Header (StartSharp)

The header that was only for small screens can now be shown on wide ones too, over the sidebar and the page. It has the logo, the search, and the language, theme and user menus, so the sidebar is left to the navigation:

![The Orders page with the header, which has the logo, the search and the user menus](img/unreleased/app-header.png)

It is the `s-app-header` class of the header in `Views/Shared/_Sidebar.cshtml`. You can add your own buttons to its start or end, and change its colors with `--s-app-header-bg` and `--s-app-header-border`.

New StartSharp projects have it. To keep that space for your pages, you can remove the class and open the search from the input of the sidebar instead. See [The Header](../startsharp/features/global-search.md#the-header) and [The Search in the Sidebar](../startsharp/features/global-search.md#the-search-in-the-sidebar).

## Save Shortcuts of Dialogs

Ctrl+S is for **Save & Keep Open** again, as in 10.14.0, and **Save** has Ctrl+Shift+Enter:

![The menu of the Save button, with Ctrl+S beside Save & Keep Open](img/unreleased/save-menu.png)

- In a dialog without Save & Keep Open, Ctrl+S saves and closes it. So Ctrl+S always saves.
- Ctrl+Shift+Enter also works from rich text editors, notes and long text cells, which keep Ctrl+Enter for themselves.
- The Save button has a tooltip with its shortcut. Change its text with `Controls.EntityDialog.SaveAndCloseHint`, or set the `hint` of the button.

See [Breaking Changes and Upgrading](#breaking-changes-and-upgrading) for a table of the keys, and [Entity Dialog](../dialogs/entitydialog.md) for the buttons.

## Save Button Spinner

The save button shows a spinner while the save is in progress, and the save buttons and shortcuts do nothing meanwhile. So a double click, or a second Ctrl+S, no longer saves twice.

Your dialogs get this without a change. If you override `saveHandler`, call `super.saveHandler` to keep it. To show the same spinner on another toolbar button, set `aria-busy="true"` on it while it works.

## Unsaved Grid Edits

Dialogs with the [unsaved changes guard](../dialogs/entitydialog.md) now also ask before a grid line that is still being edited is lost. Before, they only knew about the edits that were already in the form.

Grids with `GridEditController` take part without a change. Your own editors can do the same with a `hasPendingEdits` method that returns true while something is being edited.

## Other Improvements

- **Shared hotkeys.** Toolbar buttons can have the same hotkey. It clicks the one that is shown, and when several are, the one that has it earlier in its `hotkey` array (@serenity-is/corelib).
- **Record links on your pages.** `DetailRoute` has `edit` and `onNew` options, so a page that shows its records without a dialog can open links like `#edit/5` and `#new` (Pro.Extensions).

## Bug Fixes

- Users no longer lose the permissions of a role after it is renamed, or get the ones of another role that takes its old name. Existing projects need a [small change](#role-permissions-after-a-rename) (Serene, StartSharp).
- After a message or confirmation is closed, the focus returns to the field you were in, or to its dialog. It went to the page before, so the next shortcut or Tab did not work in the dialog, e.g. after a failed save (@serenity-is/corelib).
- The User Management and Roles pages open the record of links like `#edit/5`, and a new one for `#new`, which they ignored (Pro.Extensions).
- The User Management and Roles pages also ask about unsaved changes when a link or the Back button goes to another record. They only asked when you clicked one in the page (Pro.Extensions).
- Links like `#edit/5` and `#new` open their dialog again on pages of `panelPageInit` whose panel creates its grid during its deferred initialization. They only worked when the page was already open (@serenity-is/corelib).
- `GridEditController` shows the old values of a row again when its automatic save fails. It kept showing the new ones, which were not saved (Pro.Extensions).
- `GridEditController` no longer fails with "Cannot read properties of null" when its grid is closed during a save or delete. If the save itself fails, you now see its error (Pro.Extensions).
- You can type notes and comments in applications without the rich text editor (tiptap). The plain text editor blocked the keys there (Pro.Extensions).
- `ClientGrid` hides the `responsiveColumns` that have no room before it fits the others. The visible columns got too narrow on small screens, and the hidden ones were still narrow when they were shown again (Pro.Extensions).

## Breaking Changes and Upgrading

The shortcuts of the save buttons of a dialog changed:

| Button | 10.14.0 | 10.15.0 | Now |
| --- | --- | --- | --- |
| Save (and close) | Ctrl+Enter, Alt+S | Ctrl+S, Alt+S | Ctrl+Shift+Enter, Alt+S |
| Save & Keep Open | Ctrl+S, Alt+A | Ctrl+Shift+S, Alt+A | Ctrl+S, Alt+A |

On a Mac, use Command in place of Ctrl. Save also has Ctrl+S in the dialogs that don't show Save & Keep Open. To use other keys in a dialog, set the `hotkey` of the buttons in its `getToolbarButtons`. If you did that to get the keys of 10.14.0 back, check whether you still need it.

The style source files are no longer in the Serenity.Extensions and Serenity.Pro.Extensions packages, e.g. `~/Serenity.Pro.Extensions/style/sidebar.css`. Projects that only use the built `common-theme.css` and `pro-theme.css`, as the templates do, are not affected. If your `appsettings.bundles.json`, views or CSS files use a file under the `style` folder of these packages, use the built files instead, or copy the ones you need to your project. The files under `pages` are still in the package.

`GridEditController` no longer treats a row as saved when the `validateEntity` method of its `GridEditorBase` returns false. The row stays changed, or shows its old values after an automatic save, and the dialog of the grid is not saved. Make sure that your `validateEntity` tells the user what is wrong when it returns false.

### Role Permissions after a Rename

In existing Serene and StartSharp projects, add this line to the `InvalidateCacheOnCommit` method of `RoleSaveHandler`:

```cs
Cache.InvalidateOnCommit(UnitOfWork, UserRoleRow.Fields);
```

Without it, the users of a role that is renamed lose its permissions until the application restarts or their roles are saved again.

### Adding the Global Search to an Existing Project

The search and the header are off until you add them to your StartSharp project:

1. Add `services.AddGlobalSearch();` to `Startup.cs`.
2. Add `Modules/Common/script-init/globalsearch-init.ts` from the template, which calls `GlobalSearch.enable()`, and import it in the `index.ts` beside it.
3. Take the sidebar and the header from the `Views/Shared/_Sidebar.cshtml` of the template. If you changed this file, merge your changes into the new one.
4. Add `[GlobalSearch]` to the rows you want to search. Users have it in the template, and so do the main rows of the Northwind and Work Log samples.

If your users share an account, e.g. in a public demo, set `GlobalSearch:Recent` to `0`, so they don't see the recent records of each other.
