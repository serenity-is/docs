[@serenity-is/corelib](../README.md) / PersistedGridSettings

# Interface: PersistedGridSettings

Defined in: [src/ui/datagrid/datagrid-persistence.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts)

Snapshot of grid state that can be persisted and later restored.

## Properties

### columns?

> `optional` **columns**: [`PersistedGridColumn`](PersistedGridColumn.md)[]

Column state (order, width, visibility, pinning, sort).

***

### columnsRevision?

> `optional` **columnsRevision**: `number`

Columns revision at the time the snapshot was saved (0 or undefined means no revision).

***

### filterItems?

> `optional` **filterItems**: [`FilterLine`](FilterLine.md)[]

Advanced filter panel items.

***

### fitColumns?

> `optional` **fitColumns**: `boolean`

Whether the columns are fit to the width of the grid (`forceFitColumns`), e.g. from the Fit Columns to View toggle
of the header menu. Only stored for a grid with `forceFitLimits`, as turning the classic fitting off does not give
the columns their widths back.

***

### flags?

> `optional` **flags**: `Omit`\<[`GridPersistenceFlags`](GridPersistenceFlags.md), `"restoreOptions"`\>

Flags that indicate which parts of the settings were persisted.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Whether the include-deleted toggle was pressed.

***

### quickFilters?

> `optional` **quickFilters**: `object`

Quick filter widget states keyed by field name.

#### Index Signature

\[`key`: `string`\]: `any`

***

### quickFilterText?

> `optional` **quickFilterText**: `string`

Concatenated display text for active quick filters.

***

### quickSearchField?

> `optional` **quickSearchField**: [`QuickSearchField`](QuickSearchField.md)

Field selected in the quick search input.

***

### quickSearchText?

> `optional` **quickSearchText**: `string`

Text entered in the quick search input.
