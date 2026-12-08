[@serenity-is/corelib](../README.md) / PersistedGridSettings

# Interface: PersistedGridSettings

Defined in: [src/ui/datagrid/datagrid-persistence.ts:59](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L59)

Snapshot of grid state that can be persisted and later restored.

## Properties

### columns?

> `optional` **columns**: [`PersistedGridColumn`](PersistedGridColumn.md)[]

Defined in: [src/ui/datagrid/datagrid-persistence.ts:65](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L65)

Column state (order, width, visibility, pinning, sort).

***

### columnsRevision?

> `optional` **columnsRevision**: `number`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L63)

Columns revision at the time the snapshot was saved (0 or undefined means no revision).

***

### filterItems?

> `optional` **filterItems**: [`FilterLine`](FilterLine.md)[]

Defined in: [src/ui/datagrid/datagrid-persistence.ts:67](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L67)

Advanced filter panel items.

***

### fitColumns?

> `optional` **fitColumns**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:83](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L83)

Whether the columns are fit to the width of the grid (`forceFitColumns`), e.g. from the Fit Columns to View toggle
of the header menu. Only stored for a grid with `forceFitLimits`, as turning the classic fitting off does not give
the columns their widths back.

***

### flags?

> `optional` **flags**: `Omit`\<[`GridPersistenceFlags`](GridPersistenceFlags.md), `"restoreOptions"`\>

Defined in: [src/ui/datagrid/datagrid-persistence.ts:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L61)

Flags that indicate which parts of the settings were persisted.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:77](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L77)

Whether the include-deleted toggle was pressed.

***

### quickFilters?

> `optional` **quickFilters**: `object`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:69](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L69)

Quick filter widget states keyed by field name.

#### Index Signature

\[`key`: `string`\]: `any`

***

### quickFilterText?

> `optional` **quickFilterText**: `string`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L71)

Concatenated display text for active quick filters.

***

### quickSearchField?

> `optional` **quickSearchField**: [`QuickSearchField`](QuickSearchField.md)

Defined in: [src/ui/datagrid/datagrid-persistence.ts:73](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L73)

Field selected in the quick search input.

***

### quickSearchText?

> `optional` **quickSearchText**: `string`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L75)

Text entered in the quick search input.
