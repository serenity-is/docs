[@serenity-is/corelib](../README.md) / CommonIcons

# Interface: CommonIcons

Defined in: [src/base/icons.ts:277](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L277)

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

Defined in: [src/base/icons.ts:279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L279)

Adding a record or item, e.g. the new record button of a grid, see `CommonActionKeys.Add`.

***

### applyChanges

> **applyChanges**: `string`

Defined in: [src/base/icons.ts:281](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L281)

The apply changes button of a dialog, see `CommonActionKeys.ApplyChanges`.

***

### cardActions

> **cardActions**: `string`

Defined in: [src/base/icons.ts:285](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L285)

A button that opens the menu of the actions of a card, or of something else that is not a row, e.g. a dialog.

***

### clear

> **clear**: `string`

Defined in: [src/base/icons.ts:283](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L283)

Clearing a value or filters, e.g. a clear filters button.

***

### clone

> **clone**: `string`

Defined in: [src/base/icons.ts:287](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L287)

The clone button of a dialog, see `CommonActionKeys.Clone`.

***

### close

> **close**: `string`

Defined in: [src/base/icons.ts:289](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L289)

Closing something, e.g. the close button in the title bar of a dialog, or of a details pane.

***

### collapse

> **collapse**: `string`

Defined in: [src/base/icons.ts:291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L291)

What collapses an expanded section, e.g. a category of a property grid.

***

### columnPicker

> **columnPicker**: `string`

Defined in: [src/base/icons.ts:293](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L293)

Opening the column picker of a grid, see `CommonActionKeys.ColumnPicker`.

***

### copy

> **copy**: `string`

Defined in: [src/base/icons.ts:295](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L295)

Copying something, e.g. a text to the clipboard.

***

### delete

> **delete**: `string`

Defined in: [src/base/icons.ts:297](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L297)

Deleting a record or item, e.g. the delete button of a dialog, see `CommonActionKeys.Delete`.

***

### download

> **download**: `string`

Defined in: [src/base/icons.ts:299](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L299)

Downloading or exporting, e.g. a link that downloads a file.

***

### dragHandle

> **dragHandle**: `string`

Defined in: [src/base/icons.ts:301](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L301)

The handle an item is dragged by, e.g. a column in the column picker.

***

### edit

> **edit**: `string`

Defined in: [src/base/icons.ts:303](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L303)

Editing a record or item, e.g. the edit button of a row.

***

### editFilter

> **editFilter**: `string`

Defined in: [src/base/icons.ts:307](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L307)

Filtering, e.g. the edit filter button of a grid, see `CommonActionKeys.EditFilter`.

***

### editMode

> **editMode**: `string`

Defined in: [src/base/icons.ts:305](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L305)

Switching to edit mode, i.e. the edit button of a dialog in view mode, see `CommonActionKeys.Edit`.

***

### expand

> **expand**: `string`

Defined in: [src/base/icons.ts:309](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L309)

What expands a collapsed section, e.g. a category of a property grid.

***

### externalLink

> **externalLink**: `string`

Defined in: [src/base/icons.ts:311](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L311)

A link that opens somewhere else, e.g. the record of an entry.

***

### includeDeleted

> **includeDeleted**: `string`

Defined in: [src/base/icons.ts:313](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L313)

The toggle of a grid that shows the deleted records, see `CommonActionKeys.IncludeDeleted`.

***

### info

> **info**: `string`

Defined in: [src/base/icons.ts:315](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L315)

A note that informs.

***

### localization

> **localization**: `string`

Defined in: [src/base/icons.ts:317](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L317)

Translating, e.g. the translations of a localizable field.

***

### maximize

> **maximize**: `string`

Defined in: [src/base/icons.ts:319](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L319)

The maximize button in the title bar of a dialog.

***

### moreActions

> **moreActions**: `string`

Defined in: [src/base/icons.ts:321](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L321)

The button of the actions menu of a toolbar, which has the buttons that are `inActionsMenu`.

***

### next

> **next**: `string`

Defined in: [src/base/icons.ts:323](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L323)

Going to the next page or step.

***

### previous

> **previous**: `string`

Defined in: [src/base/icons.ts:325](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L325)

Going to the previous page or step, or back.

***

### print

> **print**: `string`

Defined in: [src/base/icons.ts:327](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L327)

Printing, or running a report.

***

### refresh

> **refresh**: `string`

Defined in: [src/base/icons.ts:329](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L329)

Loading again, e.g. the refresh button of a grid, see `CommonActionKeys.Refresh`.

***

### restoreDefaults

> **restoreDefaults**: `string`

Defined in: [src/base/icons.ts:333](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L333)

Putting something back to its defaults, e.g. the columns in the column picker.

***

### restoreWindow

> **restoreWindow**: `string`

Defined in: [src/base/icons.ts:335](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L335)

The restore button in the title bar of a maximized dialog.

***

### rowActions

> **rowActions**: `string`

Defined in: [src/base/icons.ts:331](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L331)

A button that opens the menu of the actions of a row, or of a record.

***

### save

> **save**: `string`

Defined in: [src/base/icons.ts:337](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L337)

Saving, e.g. the save button of a page or of an edited row.

***

### saveAndClose

> **saveAndClose**: `string`

Defined in: [src/base/icons.ts:339](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L339)

The save button of a dialog, see `CommonActionKeys.SaveAndClose`.

***

### search

> **search**: `string`

Defined in: [src/base/icons.ts:341](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L341)

Searching, e.g. in a search box, or when a search finds nothing.

***

### success

> **success**: `string`

Defined in: [src/base/icons.ts:343](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L343)

Something that succeeded or is complete.

***

### undo

> **undo**: `string`

Defined in: [src/base/icons.ts:345](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L345)

Undoing a change.

***

### upload

> **upload**: `string`

Defined in: [src/base/icons.ts:347](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L347)

Uploading or importing.

***

### warning

> **warning**: `string`

Defined in: [src/base/icons.ts:349](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L349)

A warning, e.g. in a cell whose formatter could not be loaded.
