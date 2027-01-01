[@serenity-is/corelib](../README.md) / PersistedGridColumn

# Interface: PersistedGridColumn

Defined in: [src/ui/datagrid/datagrid-persistence.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts)

Persisted state for a single grid column.

## Properties

### fixed?

> `optional` **fixed**: `boolean`

Whether the user resized the column while the columns were fit to the width of the grid, which keeps its width.

***

### id

> **id**: `string`

Column identifier (matches Column.id).

***

### pin?

> `optional` **pin**: `"start"` \| `"end"` \| `false`

Frozen / pinned state of the column.

***

### sort?

> `optional` **sort**: `number`

Sort order and direction; positive for ascending, negative for descending.

***

### visible?

> `optional` **visible**: `boolean`

Whether the column is visible.

***

### width?

> `optional` **width**: `number`

Persisted width in pixels.
