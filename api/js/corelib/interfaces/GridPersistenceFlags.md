[@serenity-is/corelib](../README.md) / GridPersistenceFlags

# Interface: GridPersistenceFlags

Defined in: [src/ui/datagrid/datagrid-persistence.ts:77](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L77)

Flags controlling which parts of grid state are persisted.
Unspecified flags fall back to defaultGridPersistenceFlags.

## Properties

### columnPinning?

> `optional` **columnPinning**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:79](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L79)

Column pinning state. Defaults to persist unless explicitly set to false.

***

### columnVisibility?

> `optional` **columnVisibility**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:83](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L83)

Column visibility. Defaults to persist unless explicitly set to false.

***

### columnWidths?

> `optional` **columnWidths**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:81](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L81)

Column widths. Defaults to persist unless explicitly set to false.

***

### filterItems?

> `optional` **filterItems**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:87](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L87)

Filter items. Defaults to persist unless explicitly set to false.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:95](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L95)

Include deleted toggle state. Defaults to persist unless explicitly set to false.

***

### quickFilters?

> `optional` **quickFilters**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:89](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L89)

Quick filter values. Defaults to persist unless explicitly set to false.

***

### quickFilterText?

> `optional` **quickFilterText**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:91](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L91)

Quick filter display text. Only persists when explicitly set to true.

***

### quickSearch?

> `optional` **quickSearch**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:93](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L93)

Quick search input text. Only persists when explicitly set to true.

***

### restoreOptions?

> `optional` **restoreOptions**: `object`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:97](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L97)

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

Defined in: [src/ui/datagrid/datagrid-persistence.ts:85](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L85)

Sort columns. Defaults to persist unless explicitly set to false.
