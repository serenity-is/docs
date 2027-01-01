[@serenity-is/corelib](../README.md) / CommonActionKeys

# Variable: CommonActionKeys

> `const` **CommonActionKeys**: `object`

Defined in: [src/ui/widgets/toolbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx)

The actions of the toolbar buttons the framework itself creates, see `ToolButton.action`. Use them instead of
their strings when finding a button definition by its action, or when hiding or disabling the buttons of an action
with `Toolbar.setActionHidden` and `Toolbar.setActionDisabled`. An application or a package can have such an
object of its own for the actions of its buttons.

## Properties

### ActionsMenu

> `readonly` **ActionsMenu**: `"actions-menu"` = `"actions-menu"`

The button of the actions menu of a toolbar, which has the buttons that are `inActionsMenu`.

***

### Add

> `readonly` **Add**: `"add"` = `"add"`

The new record button of a grid.

***

### AddFile

> `readonly` **AddFile**: `"add-file"` = `"add-file"`

The add file button of an upload editor.

***

### ApplyChanges

> `readonly` **ApplyChanges**: `"apply-changes"` = `"apply-changes"`

The apply changes button of a dialog, which saves and keeps the dialog open.

***

### Cancel

> `readonly` **Cancel**: `"cancel"` = `"cancel"`

The cancel button of a dialog, which closes it without saving.

***

### Clone

> `readonly` **Clone**: `"clone"` = `"clone"`

The clone button of a dialog, which is hidden unless the dialog shows it.

***

### ColumnPicker

> `readonly` **ColumnPicker**: `"column-picker"` = `"column-picker"`

The column picker button of a grid.

***

### Delete

> `readonly` **Delete**: `"delete"` = `"delete"`

The delete button of a dialog, or the one that removes the file of an upload editor.

***

### DiscardChanges

> `readonly` **DiscardChanges**: `"discard-changes"` = `"discard-changes"`

The button that discards the unsaved changes of a dialog and leaves it, see `EntityDialog.useUnsavedChangesGuard`.

***

### Edit

> `readonly` **Edit**: `"edit"` = `"edit"`

The edit button of a dialog in view mode.

***

### EditFilter

> `readonly` **EditFilter**: `"edit-filter"` = `"edit-filter"`

The edit filter button of a grid.

***

### IncludeDeleted

> `readonly` **IncludeDeleted**: `"include-deleted"` = `"include-deleted"`

The toggle of a grid that shows the deleted records.

***

### KeepEditing

> `readonly` **KeepEditing**: `"keep-editing"` = `"keep-editing"`

The button that goes back to a dialog with unsaved changes, see `EntityDialog.useUnsavedChangesGuard`.

***

### Localization

> `readonly` **Localization**: `"localization"` = `"localization"`

The localization button of a dialog.

***

### NextRecord

> `readonly` **NextRecord**: `"next-record"` = `"next-record"`

The button of a dialog that loads the next record of the list it was opened from, see `EntityDialog.navigationSource`.

***

### PreviousRecord

> `readonly` **PreviousRecord**: `"previous-record"` = `"previous-record"`

The button of a dialog that loads the previous record of the list it was opened from.

***

### RecordNavigation

> `readonly` **RecordNavigation**: `"record-navigation"` = `"record-navigation"`

The stepper of a dialog with its previous and next record buttons.

***

### Refresh

> `readonly` **Refresh**: `"refresh"` = `"refresh"`

The refresh button of a grid.

***

### SaveAndClose

> `readonly` **SaveAndClose**: `"save-and-close"` = `"save-and-close"`

The save button of a dialog, which saves and closes the dialog.

***

### SaveAndNew

> `readonly` **SaveAndNew**: `"save-and-new"` = `"save-and-new"`

The save and new item of the save button of a dialog, which saves and loads a new record.

***

### SaveAndNext

> `readonly` **SaveAndNext**: `"save-and-next"` = `"save-and-next"`

The save and next item of the save button of a dialog, which saves and loads the next record of the list it was opened from.

***

### SelectAll

> `readonly` **SelectAll**: `"select-all"` = `"select-all"`

The select all button of a grid with row selection.

***

### UndoDelete

> `readonly` **UndoDelete**: `"undo-delete"` = `"undo-delete"`

The undelete button of a dialog.
