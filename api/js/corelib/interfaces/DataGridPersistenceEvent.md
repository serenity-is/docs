[@serenity-is/corelib](../README.md) / DataGridPersistenceEvent

# Interface: DataGridPersistenceEvent

Defined in: [src/ui/datagrid/datagrid-persistence.ts:524](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L524)

Event arguments for grid persistence hooks (before/after persist and restore).

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Properties

### after

> **after**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:526](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L526)

Whether this is the after phase of the operation.

***

### automaticRestore?

> `readonly` `optional` **automaticRestore**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:542](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L542)

True when restoring the user's personal settings from storage, e.g. on startup, where unset restore options get their defaults after the event.

***

### columnLayoutReset?

> `optional` **columnLayoutReset**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:544](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L544)

True after restoring when a revision mismatch discarded the saved column layout.

***

### columnResized?

> `readonly` `optional` **columnResized**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:540](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L540)

True when persistence was triggered by a column resize.

***

### columnWidthsRestored?

> `optional` **columnWidthsRestored**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:546](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L546)

True after restoring when at least one saved column width was applied.

***

### dataGrid

> **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2428](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2428)

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)

***

### flagsArgument

> **flagsArgument**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:528](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L528)

Flags passed by the caller.

***

### flagsDefault

> **flagsDefault**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L530)

Default flags for the grid type.

***

### flagsToUse

> **flagsToUse**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:532](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L532)

Effective flags after merging argument and defaults.

***

### persisting

> `readonly` **persisting**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:538](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L538)

True while the grid is persisting settings.

***

### restoring

> `readonly` **restoring**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:536](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L536)

True while the grid is restoring settings.

***

### settings

> **settings**: [`PersistedGridSettings`](PersistedGridSettings.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:534](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L534)

Settings being persisted or restored.
