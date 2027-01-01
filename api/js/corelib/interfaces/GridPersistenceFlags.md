[@serenity-is/corelib](../README.md) / GridPersistenceFlags

# Interface: GridPersistenceFlags

Defined in: [src/ui/datagrid/datagrid-persistence.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L92)

Flags controlling which parts of grid state are persisted.
Unspecified flags fall back to defaultGridPersistenceFlags.

## Properties

### columnPinning?

> `optional` **columnPinning**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L94)

Column pinning state. Defaults to persist unless explicitly set to false.

***

### columnVisibility?

> `optional` **columnVisibility**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L98)

Column visibility. Defaults to persist unless explicitly set to false.

***

### columnWidths?

> `optional` **columnWidths**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L96)

Column widths. Defaults to persist unless explicitly set to false.

***

### filterItems?

> `optional` **filterItems**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L102)

Filter items. Defaults to persist unless explicitly set to false.

***

### fitColumns?

> `optional` **fitColumns**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:112](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L112)

Whether the columns are fit to the width of a grid with `forceFitLimits`. Defaults to persist unless explicitly set to false.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L110)

Include deleted toggle state. Defaults to persist unless explicitly set to false.

***

### quickFilters?

> `optional` **quickFilters**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L104)

Quick filter values. Defaults to persist unless explicitly set to false.

***

### quickFilterText?

> `optional` **quickFilterText**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L106)

Quick filter display text. Only persists when explicitly set to true.

***

### quickSearch?

> `optional` **quickSearch**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L108)

Quick search input text. Only persists when explicitly set to true.

***

### restoreOptions?

> `optional` **restoreOptions**: `object`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:114](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L114)

Restore-only options; not stored in snapshots. Null values inherit defaults.

#### newVisibleColumns?

> `optional` **newVisibleColumns**: `boolean`

Show default-visible columns absent from a complete snapshot. Defaults to true for personal settings restored from storage, false otherwise.

#### onRevisionMismatch?

> `optional` **onRevisionMismatch**: `"reset"` \| `"merge"`

Reset the column layout to the initial one, or keep (merge) the saved one when the columns revision differs. Defaults to "reset" for personal settings restored from storage, "merge" otherwise.

***

### sortColumns?

> `optional` **sortColumns**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L100)

Sort columns. Defaults to persist unless explicitly set to false.
