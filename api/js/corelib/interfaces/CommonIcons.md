[@serenity-is/corelib](../README.md) / CommonIcons

# Interface: CommonIcons

Defined in: [src/base/icons.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts)

The icons the framework uses for the purposes shared between its widgets and pages, e.g. the buttons of the grids
and dialogs, see [commonIcons](../variables/commonIcons.md). A package can add the icons of its own purposes by declaration merging:
```ts
declare module "@serenity-is/corelib" {
    interface CommonIcons { pin: string; }
}
commonIcons.pin ??= faIcon("thumb-tack");
```

## Properties

### add

> **add**: `string`

Adding a record or item, e.g. the new record button of a grid, see `CommonActionKeys.Add`.

***

### applyChanges

> **applyChanges**: `string`

The apply changes button of a dialog, see `CommonActionKeys.ApplyChanges`.

***

### cardActions

> **cardActions**: `string`

A button that opens the menu of the actions of a card, or of something else that is not a row, e.g. a dialog.

***

### clear

> **clear**: `string`

Clearing a value or filters, e.g. a clear filters button.

***

### clone

> **clone**: `string`

The clone button of a dialog, see `CommonActionKeys.Clone`.

***

### close

> **close**: `string`

Closing something, e.g. the close button in the title bar of a dialog, or of a details pane.

***

### collapse

> **collapse**: `string`

What collapses an expanded section, e.g. a category of a property grid.

***

### columnPicker

> **columnPicker**: `string`

Opening the column picker of a grid, see `CommonActionKeys.ColumnPicker`.

***

### copy

> **copy**: `string`

Copying something, e.g. a text to the clipboard.

***

### delete

> **delete**: `string`

Deleting a record or item, e.g. the delete button of a dialog, see `CommonActionKeys.Delete`.

***

### download

> **download**: `string`

Downloading or exporting, e.g. a link that downloads a file.

***

### dragHandle

> **dragHandle**: `string`

The handle an item is dragged by, e.g. a column in the column picker.

***

### edit

> **edit**: `string`

Editing a record or item, e.g. the edit button of a row.

***

### editFilter

> **editFilter**: `string`

Filtering, e.g. the edit filter button of a grid, see `CommonActionKeys.EditFilter`.

***

### editMode

> **editMode**: `string`

Switching to edit mode, i.e. the edit button of a dialog in view mode, see `CommonActionKeys.Edit`.

***

### expand

> **expand**: `string`

What expands a collapsed section, e.g. a category of a property grid.

***

### externalLink

> **externalLink**: `string`

A link that opens somewhere else, e.g. the record of an entry.

***

### includeDeleted

> **includeDeleted**: `string`

The toggle of a grid that shows the deleted records, see `CommonActionKeys.IncludeDeleted`.

***

### info

> **info**: `string`

A note that informs.

***

### localization

> **localization**: `string`

Translating, e.g. the translations of a localizable field.

***

### maximize

> **maximize**: `string`

The maximize button in the title bar of a dialog.

***

### moreActions

> **moreActions**: `string`

The button of the actions menu of a toolbar, which has the buttons that are `inActionsMenu`.

***

### next

> **next**: `string`

Going to the next page or step.

***

### previous

> **previous**: `string`

Going to the previous page or step, or back.

***

### print

> **print**: `string`

Printing, or running a report.

***

### refresh

> **refresh**: `string`

Loading again, e.g. the refresh button of a grid, see `CommonActionKeys.Refresh`.

***

### restoreDefaults

> **restoreDefaults**: `string`

Putting something back to its defaults, e.g. the columns in the column picker.

***

### restoreWindow

> **restoreWindow**: `string`

The restore button in the title bar of a maximized dialog.

***

### rowActions

> **rowActions**: `string`

A button that opens the menu of the actions of a row, or of a record.

***

### save

> **save**: `string`

Saving, e.g. the save button of a page or of an edited row.

***

### saveAndClose

> **saveAndClose**: `string`

The save button of a dialog, see `CommonActionKeys.SaveAndClose`.

***

### search

> **search**: `string`

Searching, e.g. in a search box, or when a search finds nothing.

***

### success

> **success**: `string`

Something that succeeded or is complete.

***

### undo

> **undo**: `string`

Undoing a change.

***

### upload

> **upload**: `string`

Uploading or importing.

***

### warning

> **warning**: `string`

A warning, e.g. in a cell whose formatter could not be loaded.
