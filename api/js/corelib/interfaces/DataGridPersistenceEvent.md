[@serenity-is/corelib](../README.md) / DataGridPersistenceEvent

# Interface: DataGridPersistenceEvent

Defined in: [src/ui/datagrid/datagrid-persistence.ts:499](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L499)

Event arguments for grid persistence hooks (before/after persist and restore).

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Properties

### after

> **after**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:501](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L501)

Whether this is the after phase of the operation.

***

### automaticRestore?

> `readonly` `optional` **automaticRestore**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:517](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L517)

True when restoring the user's personal settings from storage, e.g. on startup, where unset restore options get their defaults after the event.

***

### columnLayoutReset?

> `optional` **columnLayoutReset**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:519](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L519)

True after restoring when a revision mismatch discarded the saved column layout.

***

### columnResized?

> `readonly` `optional` **columnResized**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:515](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L515)

True when persistence was triggered by a column resize.

***

### columnWidthsRestored?

> `optional` **columnWidthsRestored**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:521](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L521)

True after restoring when at least one saved column width was applied.

***

### dataGrid

> **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2232](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2232)

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)

***

### flagsArgument

> **flagsArgument**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L503)

Flags passed by the caller.

***

### flagsDefault

> **flagsDefault**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:505](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L505)

Default flags for the grid type.

***

### flagsToUse

> **flagsToUse**: [`GridPersistenceFlags`](GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:507](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L507)

Effective flags after merging argument and defaults.

***

### persisting

> `readonly` **persisting**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:513](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L513)

True while the grid is persisting settings.

***

### restoring

> `readonly` **restoring**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:511](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L511)

True while the grid is restoring settings.

***

### settings

> **settings**: [`PersistedGridSettings`](PersistedGridSettings.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:509](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L509)

Settings being persisted or restored.
