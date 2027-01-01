[@serenity-is/corelib](../README.md) / PersistedGridColumn

# Interface: PersistedGridColumn

Defined in: [src/ui/datagrid/datagrid-persistence.ts:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L43)

Persisted state for a single grid column.

## Properties

### fixed?

> `optional` **fixed**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:49](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L49)

Whether the user resized the column while the columns were fit to the width of the grid, which keeps its width.

***

### id

> **id**: `string`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L45)

Column identifier (matches Column.id).

***

### pin?

> `optional` **pin**: `false` \| `"start"` \| `"end"`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:55](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L55)

Frozen / pinned state of the column.

***

### sort?

> `optional` **sort**: `number`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L51)

Sort order and direction; positive for ascending, negative for descending.

***

### visible?

> `optional` **visible**: `boolean`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:53](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L53)

Whether the column is visible.

***

### width?

> `optional` **width**: `number`

Defined in: [src/ui/datagrid/datagrid-persistence.ts:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L47)

Persisted width in pixels.
