# EntityGrid CRUD Workflows

`EntityGrid` extends `DataGrid` and adds entity/CRUD integration: service calls, dialogs, routing, permissions, and the standard toolbar buttons. This page walks through the CRUD workflow — how a grid loads, adds, edits, and deletes entities.

## The CRUD Flow

1. **List** — the grid's `RemoteView` calls the list service (e.g. `Administration/User/List`) to load rows.
2. **Add** — clicking the add button opens a new-item dialog.
3. **Edit** — clicking an edit link (or a hash route like `#edit/123`) opens an edit dialog.
4. **Save** — the dialog calls the save service (`.../Create` or `.../Update`).
5. **Delete** — the dialog (or a delete button) calls the delete service (`.../Delete`).
6. **Refresh** — after a dialog saves or deletes, the grid refreshes to reflect the change.

## Service Integration

The grid determines its service from `getService()`. By default this is derived from the entity type (e.g. `Administration.User` → `Administration/User`), but generated grids override it explicitly:

```ts
protected override getService() { return UserService.baseUrl; }
```

The list request is sent to `~/Services/<service>/List` (see `getServiceUrl()` / `getServiceMethod()`).

## Opening Dialogs

The add button calls `addButtonClick()`, which calls `editItem(new Object())`. `editItem()` creates the dialog via `createEntityDialog()`, loads the entity (or a new instance), and opens it:

```ts
protected override editItem(entityOrId: any): void {
    this.createEntityDialog(this.getItemType(), dlg => {
        var dialog = safeCast(dlg, IEditDialog);
        if (dialog != null) {
            dialog.load(entityOrId, () => {
                dialog.dialogOpen(this.openDialogsAsPanel ?? DataGrid.defaultOptions.openDialogsAsPanel);
            });
            return;
        }
        // ...
    });
}
```

The dialog type is resolved by `getDialogType()`, which looks it up in the `DialogTypeRegistry` (and can load it lazily).

A grid with the row cursor (`enableCellNavigation: "row"`, see [Selection](selection.md#row-cursor)) opens the dialog of the
row on Enter, like a click on its edit link, unless it is edited in place.

## Routing

`EntityGrid` handles hash-based routing. When the URL hash is `#new` or `#edit/123`, the grid opens the corresponding dialog:

- `#new` — opens a new-item dialog.
- `#edit/123` — opens an edit dialog for id `123`.
- `#SomeType/new` or `#SomeType/edit/123` — for polymorphic item types.

This is wired in the constructor via the `handleroute` event, and `routeDialog()` keeps the hash in sync with the open dialog.

### Page Routes

A page that keeps its own state in the address (e.g. a card list beside the details of the selected card) registers a
[PageRouteHandler](../api/js/corelib/interfaces/PageRouteHandler.md) with `Router.registerPageRoute(handler)`
(`registerPageRoute` of `IClassicRouter`):

```ts
Router.registerPageRoute({
    match: route => route.startsWith("view/"),
    handle: route => this.showRecord(route.substring(5))
});
```

The page owns the first segment of the hash (e.g. `#view/12`) and is told when it changes, while the routes of the dialogs
opened on the page keep following it (`#view/12/+/!1`). Page routes are kept out of the `handleroute` event, so the
`.route-handler` element of the page (e.g. its entity grid) only sees the dialog routes.

A dialog that the user opens adds an entry to the history of the browser, which closing it goes back to, so it leaves nothing
behind for the Back button. The router tells the hash changes it makes itself apart from the user's by their value, instead of
ignoring the ones that follow it for a while.

A static panel that the page opens by itself is different. It is a part of the page, so it adds no entry, and Back does not
close it. See [Dialog Size and Scrolling](../dialogs/entitydialog.md#dialog-size-and-scrolling).

`panelPageInit` resolves the route of the address on load when the panel has a route handler, e.g. an entity grid, so
refreshing `#edit/ALFKI` on a page that hosts an entity grid in a panel opens the dialog of that record. It waits for
initialization when the panel creates its grid asynchronously.

For a StartSharp page that shows details without an entity grid, `DetailRoute` can also handle `#edit/ID` and `#new`.
See [Global Search: How a Result Opens](../startsharp/features/global-search.md#how-a-result-opens) for an example.

## Permissions

The grid checks permissions from the row definition to enable/disable actions:

| Method | Permission |
| --- | --- |
| `hasInsertPermission()` | `getInsertPermission()` (row's `insertPermission`) |
| `hasUpdatePermission()` | `getUpdatePermission()` (row's `updatePermission`) |
| `hasDeletePermission()` | `getDeletePermission()` (row's `deletePermission`) |
| `hasUndeletePermission()` | `getUndeletePermission()` (row's `undeletePermission`) |

`undeletePermission` is emitted for rows with an active or deleted (soft-delete) property, using the row's `[UndeletePermission]`, falling back to its delete, modify, then read permission — so the grid checks the undelete permission separately from the delete permission. `hasUndeletePermission()` returns `true` when no permission is defined (nothing to restrict).

For example, the add button is disabled when the user lacks insert permission:

```ts
buttons.push({
    title: this.getAddButtonCaption(),
    action: 'add',
    cssClass: 'add-button',
    icon: faIcon("plus", "green"),
    hotkey: 'alt+n',
    onClick: () => { this.addButtonClick(); },
    disabled: () => !this.hasInsertPermission() || this.readOnly
});
```

## Toolbar Buttons

`getButtons()` builds the standard toolbar:

- **Add** — opens a new-item dialog (disabled without insert permission).
- **Refresh** — reloads the grid.
- **Column Picker** — lets users choose visible columns.
- **Filter** — opens the advanced filter dialog.

`createToolbarExtensions()` adds the include-deleted toggle (when the row has an is-active/is-deleted property) and the quick search input. `EntityGrid` overrides `createIncludeDeletedButton()` so the toggle is only created when `hasUndeletePermission()` is `true`, and so the list request may only include deleted rows for users who may restore them. The toggle is now a toolbar button with action `CommonActionKeys.IncludeDeleted`; it no longer has an inner link. See [Toolbar](toolbar.md#button-types-and-appearance).

An entity grid also supplies itself as the navigation source for its dialogs, allowing previous/next record navigation
across pages. Override `getRecordNavigationSource()` to return null for this grid; see
[Record Navigation](../dialogs/entitydialog.md#record-navigation) for dialog and application options.

## Refreshing After a Dialog Saves

When a dialog saves or deletes, it notifies the grid through `SubDialogHelper.bindToDataChange`, which calls `subDialogDataChange()`. This refreshes the grid so the new data appears.

## See Also

- [EntityGrid (API reference)](../api/js/corelib/classes/EntityGrid.md) — the full `EntityGrid` API.
- [DataGrid (API reference)](../api/js/corelib/classes/DataGrid.md) — the base grid API.
- [DataGrid Architecture](architecture.md) — how the grid stack fits together.
- [Creating and Configuring Grids](creating-grids.md) — building grids step by step.
- [EntityDialog and CRUD Workflows](../dialogs/entitydialog.md) — the dialog side of CRUD.
- [Authorization and Permissions](../framework/authorization-client.md) — permission-based UI.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.