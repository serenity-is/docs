# EntityDialog and CRUD Workflows

`EntityDialog` is the base class for edit dialogs in Serenity. It hosts a `PropertyGrid` for editing an entity and provides the full CRUD workflow: loading (retrieve), saving (create/update), deleting, undeleting, and the toolbar buttons that drive these operations.

## The Dialog Hierarchy

| Class | Purpose |
| --- | --- |
| `BaseDialog` | Base dialog with modal/panel behavior, title, and buttons. |
| `PropertyDialog` | A dialog that edits a single entity's properties with a property grid and OK/Cancel buttons. |
| `EntityDialog` | The full CRUD dialog: property grid + save/delete/undelete + localization + toolbar buttons. |

## Creating an EntityDialog

A typical generated dialog extends `EntityDialog` and overrides a few methods:

```ts
export class LanguageDialog<P = {}> extends EntityDialog<LanguageRow, P> {
    static override[Symbol.typeInfo] = this.registerClass(nsAdministration);

    protected override getFormKey() { return LanguageForm.formKey; }
    protected override getRowDefinition() { return LanguageRow; }
    protected override getService() { return LanguageService.baseUrl; }
}
```

| Method | Purpose |
| --- | --- |
| `getFormKey()` | The form script key (e.g. `LanguageForm.formKey`). |
| `getRowDefinition()` | The row class (provides permissions, id property, etc.). |
| `getService()` | The service base URL (e.g. `LanguageService.baseUrl`). |

## The Lifecycle

### Initialization

An entity dialog supports deferred initialization (`Attributes.deferInit("optional")`), so it loads its form either in
its constructor or in `deferredInit()`, e.g. asynchronously, once the constructors of its subclasses are done — see
[Deferred Initialization](../widgets/deferred_initialization.md). Either way the steps are:

1. `getPropertyItemsData()` loads the form's `PropertyItem[]`, or `getPropertyItemsDataAsync()` when the dialog defers
   its initialization.
2. `propertyItemsReady()` calls `initPropertyGrid()` and `initLocalizer()`.
3. `afterInit()` is called as a hook for subclasses.

`init()` returns at once, and `initAsync()` resolves once the form and the lookups of its editors are there. Anything that
needs the form waits for the dialog itself, so opening a dialog doesn't change: `load`, `loadById`,
`loadByIdAndOpenDialog`, `loadEntityAndOpenDialog`, `loadNewAndOpenDialog` and `dialogOpen` wait for it, and the
callbacks of the `load` methods run after it, with the entity loaded. `readOnly` can be set before it, and is applied when
the dialog loads an entity.

### Loading an Entity

`load(entityOrId, done, fail)` loads an entity into the dialog:

- If `entityOrId` is `null`, a new empty entity is loaded.
- If it's a string/number, the dialog calls the retrieve service (`.../Retrieve`) via `loadById()`.
- If it's an object, it's loaded directly.

```ts
dialog.load(entityOrId, () => {
    dialog.dialogOpen(asPanel);
});
```

Once the record is in the form, the dialog raises `onAfterLoadEntity`, on the class (for every entity dialog) and on the
instance, with the dialog as the argument:

```ts
EntityDialog.onAfterLoadEntity.subscribe(({ dialog }) => {
    // the record of any entity dialog is loaded
});

this.onAfterLoadEntity.subscribe(({ dialog }) => {
    // the record of this dialog is loaded, e.g. to load its related rows
});
```

`entityType` gives the entity type of the dialog, e.g. `Northwind.Order`, which is its class name without its root
namespace and `Dialog` suffix unless the dialog overrides `getEntityType()`. `BaseDialog.onAfterInit` tells when a dialog
is initialized, once for its whole life; see [Dialog Addons](dialog-addons.md) for the features that subscribe to these
events.

### Saving

`save(callback, initiator)` validates the form, builds a `SaveRequest`, and calls the save service (`.../Create` or `.../Update`):

1. `validateBeforeSave()` — validate the form (override to add custom validation).
2. `getSaveRequest()` — builds the `SaveRequest` from the property grid values.
3. `saveHandler()` — calls the service.
4. `onSaveSuccess()` — handles the response (e.g. notifying the grid to refresh).

### Deleting and Undeleting

- `doDelete(callback)` — calls the delete service (`.../Delete`).
- `undelete(callback)` — calls the undelete service (`.../Undelete`).

The standard toolbar buttons show a confirmation before calling these methods; Delete defaults to the safer No choice.

## Toolbar Buttons

`getToolbarButtons()` builds the standard buttons:

| Button | Action |
| --- | --- |
| **Save and Close** | Saves and closes the dialog. |
| **Save & Keep Open** | Saves and reloads the entity (the apply-changes action). |
| **Delete** | Deletes the entity (edit mode, not deleted). |
| **Undelete** | Restores a deleted entity. |
| **Edit** | Switches from view mode to edit mode. |
| **Duplicate** | Creates a copy of the entity; hidden by default. |
| **Localization** | Toggles the localization fields. |

The copy starts without the files of file and image upload editors. If your service copies the files itself, override
`getCloningEntity` and add these fields back.

Duplicate retains the `clone` action, `clone-button` class, `cloneToolButton` helper and
`Controls.EntityDialog.CloneButton` text key. Save and Close has Ctrl+Shift+Enter (Command+Shift+Enter on a Mac) and
Alt+S; Save & Keep Open has Ctrl+S (Command+S) and Alt+A. In a dialog without Save & Keep Open, Ctrl+S is for Save and
Close. The browser's save dialog is suppressed when the shortcut activates the button.

Ctrl+Shift+Enter also saves from rich text editors, notes and long text cells. They use Ctrl+Enter for their own actions.

The button of Save and Close is labelled "Save". Its tooltip tells the rest, "Save and close the dialog
(Ctrl+Shift+Enter)", whose text is `Controls.EntityDialog.SaveAndCloseHint`. Set the `hint` of the button to replace it.

While a save is in progress, the button that started it shows a spinner and the save buttons and their shortcuts do
nothing. A save from the split button's menu shows the spinner on its main button.

This happens in `saveHandler`. If you override it, call `super.saveHandler` to keep the spinner and duplicate-save
protection.

Escape closes a dialog, also one that is opened as a panel, unless something else uses the key: an open list, calendar or
menu, or a cell that is edited. Unsaved changes are still asked about. Set `closeOnEscape` to false to turn it off:

```ts
protected override getDialogOptions() {
    const opt = super.getDialogOptions();
    opt.closeOnEscape = false;
    return opt;
}
```

To change the default for panels and modals, set `Dialog.defaults.closeOnEscape = false` in your script initialization.
By default, Escape closes the dialogs that have a close button.

Each button's visibility and disabled state are controlled by the dialog's mode and permissions. To customize a button,
find it by action in `getToolbarButtons()`:

```ts
import { CommonActionKeys, ToolButton } from "@serenity-is/corelib";

protected override getToolbarButtons(): ToolButton[] {
    const buttons = super.getToolbarButtons();
    const save = buttons.find(x => x.action === CommonActionKeys.SaveAndClose);
    if (save)
        save.hint = "Save the order and close (Ctrl+Shift+Enter)";
    return buttons;
}
```

A `hint` replaces the whole tooltip, so include the shortcut in it if you want to show it.

To change the buttons of all entity dialogs, set `EntityDialog.defaultOptions.entityToolbarButtons` in your script
initialization. It gets the standard buttons and the dialog, and can change them in place or return other ones:

```ts
EntityDialog.defaultOptions.entityToolbarButtons = (buttons, dialog) => {
    const apply = buttons.find(x => x.action === CommonActionKeys.ApplyChanges);
    apply && (apply.title = "Apply Changes");
};
```

It runs before the split button and the button placement below, so a title given to Apply Changes is also its title in
the split button's menu, and the placement still decides where each button goes. It also runs for the dialogs of
`EntityGridDialog`. A dialog's own `getToolbarButtons()` override gets the buttons after it.

`EntityDialog.defaultOptions`, like `DataGrid.defaultOptions` for grids, are settings that are read when one is
needed. They are not merged into the options of each instance. A dialog or grid that needs another value for itself
overrides the related method, e.g. `useSaveSplitButton()` or `useButtonPlacement()` for a dialog.

### Split Save and Button Placement

Both options are off by default in corelib and enabled by the StartSharp template in
`Modules/Common/script-init/entitydialog-init.ts`:

```ts
EntityDialog.defaultOptions.saveSplitButton = true;
EntityDialog.defaultOptions.buttonPlacement = true;
```

The split button saves and closes from its main part. Its menu has **Save & New** for a new
record, and **Save & Next** when the current record has a next record in its navigation source. Save & New starts with
the values the dialog was opened with, such as a master ID; override `getSaveAndNewEntity()` to change those values or
`canSaveAndNew()` to omit it. `GridEditorDialog` omits it. Override `canSaveAndNext()` to omit Save & Next. If the
saved record leaves the list, Save & Next follows the record that took its place; if no next record can be loaded, it
reloads the saved record. Override `useSaveSplitButton()` for one dialog.

Without button placement, the menu also has **Save & Keep Open**. Apply Changes is then an item of Save, not an entry of
`getToolbarButtons()`, so do not splice an index of -1 when you remove it.

Button placement moves Save and Cancel to the footer and the other buttons into the title bar; Duplicate, when the
dialog shows it, and Delete go into the actions menu, Delete as the last danger item. To keep Duplicate in the title
bar of a dialog, set the `inActionsMenu` of its button (`CommonActionKeys.Clone`) to `false` in `getToolbarButtons()`.
`useButtonPlacement()` can override the placement per dialog. Any dialog can put a custom
button in the footer with `placement: "footer"`. In the Pro theme, header buttons move into the actions menu on a
narrow title bar unless `inActionsMenu: false` is set. A footer save button shows a hotkey hint when Mousetrap is
available. It prefers Ctrl+S (Command+S on a Mac), or uses the button's first hotkey if it has no Ctrl+S.
The hint is hidden when saving is unavailable or the
unsaved-changes message is shown, and by the Pro theme on narrow or touch screens.

#### Where Save & Keep Open Goes

With button placement, Save & Keep Open is a link in the hotkey hint, "Ctrl S to save & keep open". It doesn't close the
dialog, unlike the buttons in the footer. Where the hint isn't shown, e.g. on a phone, it is a normal footer button.

To have it as the first button of the toolbar instead, as an icon with a tooltip:

```ts
EntityDialog.defaultOptions.applyChangesPlacement = "toolbar";
```

Override `getApplyChangesPlacement()` to decide this for one dialog.

#### Changing the Hint

The hint has two texts, `SaveAndKeepOpenHotkeyHint` and `SaveHotkeyHint`. The part in square brackets is the link, e.g.
`{0} to [save]`, and `{0}` is the hotkey.

Override `getSaveHotkeyHint(hotkey, keepsOpen)` to change or remove the hint. `keepsOpen` tells whether the hotkey keeps
the dialog open now. If your hint has no link, or you return `null` to have no hint, Save & Keep Open is a normal footer
button.

### Unsaved Changes Guard

The guard is off by default in corelib; StartSharp enables it. To enable it in an existing application:

```ts
import { EntityDialog } from "@serenity-is/corelib";

EntityDialog.enableUnsavedChangesGuard(args => {
    // Set args.cancel = true to exclude a dialog.
});
```

A dialog can override `useUnsavedChangesGuard()` to opt in or out. The guard compares what the form would save to
the state captured on load. Closing with changes shows **Keep editing** and **Discard changes** in the footer, or a
discard confirmation when no footer cancel button is available. Leaving the page also prompts. Use
`leaveGuarded(() => ...)` for custom actions that leave the record. After saving a form value separately and updating
the form, `resetUnsavedChanges()` takes a new baseline; take care not to mark unrelated edits as saved.

Changed translations of the record count too, and what is still being edited in an editor of the form, e.g. a line of a grid with
`GridEditController`. Your own
editors can take part by implementing `hasPendingEdits(): boolean`, next to `commitEdits()`.

`addUnsavedChangesCheck(() => boolean)` covers independently saved work outside the form, including in view mode and
on save-close. Addon components can implement `hasUnsavedChanges()` for the same purpose; see
[Dialog Addons](dialog-addons.md). The guard replaces `DialogUtils.pendingChangesConfirmation` for dialogs using it;
remove a separate confirmation to avoid asking twice.

### Record Navigation

Entity grids set themselves as `navigationSource` for dialogs they open. Previous/next buttons show the record's
position and follow the grid's order and filters, including across pages (Alt+PageUp / Alt+PageDown). They are hidden
for new records or a list of one. Navigation uses the unsaved-changes guard and updates the route. To opt out, set
`EntityDialog.defaultOptions.recordNavigation = false`, override `useRecordNavigation()` in a dialog, or return null
from a grid's `getRecordNavigationSource()`.

Other lists can implement `RecordNavigationSource`: `getRecordPosition(id)` returns a zero-based index, total (or
null), `hasPrevious` and `hasNext`; `getAdjacentRecordId(id, direction, lastIndex)` returns the neighboring ID or
null, synchronously or as a promise. `lastIndex` helps when the current record has left the list. Optional
`subscribeRecordsChanged(handler)` returns an unsubscribe function. Assign the source to the dialog's
`navigationSource`. Override `getRecordNavigationButton()` to customize or omit its stepper.

## Permissions

The dialog checks permissions from the row definition:

| Method | Permission |
| --- | --- |
| `hasSavePermission()` | Row's `insertPermission`/`updatePermission`. |
| `hasDeletePermission()` | Row's `deletePermission`. |
| `hasUndeletePermission()` | Row's `undeletePermission`. |

The **Undelete** button checks `hasUndeletePermission()` — the row metadata's `undeletePermission` (from `[UndeletePermission]`, falling back to the delete, modify, then read permission) — instead of the delete permission, so restoring a record can be authorized separately from deleting it.

## Optimistic Concurrency

If the row definition has a `concurrencyVersionProperty` (emitted for rows implementing `IConcurrencyVersionRow`), the dialog copies the version value from the loaded entity into the save request, even though the read-only version field has no form field. This lets the server detect a record that was modified or deleted by someone else since it was loaded, and raise a `ConcurrencyConflict` validation error — see [Optimistic Concurrency](../services/save_request_handler.md#optimistic-concurrency).

## Modes

The dialog has several modes:

- **Edit mode** — editing an existing entity.
- **Insert mode** — creating a new entity.
- **View mode** — read-only view (with an Edit button).
- **Deleted** — the entity is soft-deleted (shows Undelete).

These are checked with `isEditMode()`, `isViewMode()`, `isDeleted()`, etc.

## Titles, Subtitles and Side Panes

`getEntityTitle()` may return text or an element; `getEntitySubtitle()` supplies an optional subtitle applied by
`updateTitle()`. Code using the result of `super.getEntityTitle()` as a string must narrow it first. Other dialogs can
set `dialogTitle` and call `setSubtitle`; `Dialog` also has title and subtitle options. Override
`BaseDialog.getSidePane()` to return content created once beside the form, for example a summary that stays visible
across tabs. The Pro theme places the pane below the form on narrow screens.

Message dialogs focus their default button unless an input already has focus. `confirmDialog` defaults to Yes; for an
irreversible operation use `confirmDialog("Delete record?", doDelete, { defaultButton: "no" })`. Custom
`DialogButton`s can set `default: true`. When a message is closed, the focus returns to the element that had it, or to
the dialog below the message, unless an `onClose` handler moved it.

## Dialog Size and Scrolling

The `DialogOptions` of a Bootstrap modal decide its size and how it scrolls ([DialogOptions](../api/js/corelib/interfaces/DialogOptions.md)):

- `height` — `"auto"` (the default, sizes the modal to its content), `"md"`, `"lg"`, `"xl"` or `"full"`. A modal with a fixed
  height keeps its size and position while its content changes, and its body scrolls. `"md"`, `"lg"` and `"xl"` take the
  `--s-modal-height-md` (40rem), `--s-modal-height-lg` (48rem) and `--s-modal-height-xl` (66rem) tokens, `"full"` the height of the viewport, and all of them
  are capped to it.
- `centered` — `true` (the default) centers the modal. When `false`, it is placed at the `--s-modal-top` token
  (`max(1.75rem, 8dvh)`) instead of the top of the viewport, so it grows downwards instead of moving as its content grows,
  and with `scrollable` its body scrolls once it reaches the bottom of the viewport.
- `scrollable` — adds the `modal-dialog-scrollable` class of Bootstrap (it used to add `modal-scrollable`, which does not
  exist), so the body of the dialog scrolls instead of the page.

The modal layout rules are included in the built themes used by Serene and StartSharp.

On a narrow screen a dialog can open as a **panel** instead of a modal (`openDialogsAsPanel`), which takes the place of the
page content. A panel is scrolled into view when it opens, and the scroll position of the page, saved before the content is
hidden, is restored when it closes, so the user returns to the row that opened it.

Entity dialogs open as panels when the application turns panels on, but a dialog with a small form, no tabs and at most
6 visible fields like the ones of lookup tables, opens as a modal dialog, which suits such a form better than a whole
page. Change the limit with `EntityDialog.defaultOptions.smallFormFields` in your script initialization, or set it to 0
to turn this off. A dialog class with a panel attribute of its own, `dialogOpen(true)`, or `OpenDialogAsPanel = true`
of an inplace add still opens a panel; `OpenDialogAsPanel = false` opens a modal for any form, and leaving it unset
lets the dialog decide. A dialog can decide for itself by overriding `getPreferPanel`, or change what counts as a
small form by overriding `isSmallForm`.

A panel that is opened from a modal dialog, e.g. by inplace add, hides the modal and its backdrop, and lets the page
scroll, until it closes.

A **static panel** is a panel that the user cannot close. Add `Attributes.staticPanel` to the dialog class to get one. It
has no close button, Escape does not close it, and an entity dialog has no Cancel button in its footer.

When the page opens a static panel by itself, the panel is a part of the page. The router adds no hash for it, so the Back
button does not close it. A static panel that a grid opens with a route still gets its step in the history.

A dialog that opens inside such a panel uses the full id of its owner in its route, so the route still resolves after
a refresh.

## See Also

- [EntityDialog (API reference)](../api/js/corelib/classes/EntityDialog.md) — the full `EntityDialog` API.
- [Deferred Initialization](../widgets/deferred_initialization.md) — how a dialog loads its form after its constructor.
- [Dialog Addons](dialog-addons.md) — adding tabs and buttons to the dialogs of an entity type.
- [PropertyDialog (API reference)](../api/js/corelib/classes/PropertyDialog.md) — the property dialog base.
- [BaseDialog (API reference)](../api/js/corelib/classes/BaseDialog.md) — the base dialog.
- [PropertyGrid and Forms](../editors/propertygrid.md) — the form engine inside the dialog.
- [EntityGrid CRUD](../grids/entitygrid-crud.md) — the grid side of CRUD.
- [Type Registration](../framework/ui/type-registration.md) — registering dialog types.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.