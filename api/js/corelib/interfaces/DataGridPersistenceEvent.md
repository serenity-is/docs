[@serenity-is/corelib](../README.md) / DataGridPersistenceEvent

# Interface: DataGridPersistenceEvent

Defined in: [src/ui/datagrid/datagrid-persistence.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts)

Event arguments for grid persistence hooks (before/after persist and restore).

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Properties

### after

> **after**: `boolean`

Whether this is the after phase of the operation.

***

### automaticRestore?

> `readonly` `optional` **automaticRestore**: `boolean`

True when restoring the user's personal settings from storage, e.g. on startup, where unset restore options get their defaults after the event.

***

### columnLayoutReset?

> `optional` **columnLayoutReset**: `boolean`

True after restoring when a revision mismatch discarded the saved column layout.

***

### columnResized?

> `readonly` `optional` **columnResized**: `boolean`

True when persistence was triggered by a column resize.

***

### columnWidthsRestored?

> `optional` **columnWidthsRestored**: `boolean`

True after restoring when at least one saved column width was applied.

***

### dataGrid

> **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`\>

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)

***

### flagsArgument

> **flagsArgument**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Flags passed by the caller.

***

### flagsDefault

> **flagsDefault**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Default flags for the grid type.

***

### flagsToUse

> **flagsToUse**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Effective flags after merging argument and defaults.

***

### persisting

> `readonly` **persisting**: `boolean`

True while the grid is persisting settings.

***

### restoring

> `readonly` **restoring**: `boolean`

True while the grid is restoring settings.

***

### settings

> **settings**: [`PersistedGridSettings`](PersistedGridSettings.md)

Settings being persisted or restored.
