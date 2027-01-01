[@serenity-is/corelib](../README.md) / GridPersistenceFlags

# Interface: GridPersistenceFlags

Defined in: [src/ui/datagrid/datagrid-persistence.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts)

Flags controlling which parts of grid state are persisted.
Unspecified flags fall back to defaultGridPersistenceFlags.

## Properties

### columnPinning?

> `optional` **columnPinning**: `boolean`

Column pinning state. Defaults to persist unless explicitly set to false.

***

### columnVisibility?

> `optional` **columnVisibility**: `boolean`

Column visibility. Defaults to persist unless explicitly set to false.

***

### columnWidths?

> `optional` **columnWidths**: `boolean`

Column widths. Defaults to persist unless explicitly set to false.

***

### filterItems?

> `optional` **filterItems**: `boolean`

Filter items. Defaults to persist unless explicitly set to false.

***

### fitColumns?

> `optional` **fitColumns**: `boolean`

Whether the columns are fit to the width of a grid with `forceFitLimits`. Defaults to persist unless explicitly set to false.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Include deleted toggle state. Defaults to persist unless explicitly set to false.

***

### quickFilters?

> `optional` **quickFilters**: `boolean`

Quick filter values. Defaults to persist unless explicitly set to false.

***

### quickFilterText?

> `optional` **quickFilterText**: `boolean`

Quick filter display text. Only persists when explicitly set to true.

***

### quickSearch?

> `optional` **quickSearch**: `boolean`

Quick search input text. Only persists when explicitly set to true.

***

### restoreOptions?

> `optional` **restoreOptions**: `object`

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

Sort columns. Defaults to persist unless explicitly set to false.
