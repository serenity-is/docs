[@serenity-is/sleekgrid](../README.md) / IGroupTotals

# Interface: IGroupTotals\<TEntity\>

Defined in: [src/core/group.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts)

Minimal totals information attached to a [Group](../classes/Group.md). Aggregators populate
`sum`/`avg`/`min`/`max` and arbitrary data on this object.

## Type Parameters

### TEntity

`TEntity` = `any`

Row item type.

## Properties

### \_\_groupTotals?

> `optional` **\_\_groupTotals**: `boolean`

Marker identifying the row as a group-totals row.

***

### \_\_nonDataRow?

> `optional` **\_\_nonDataRow**: `boolean`

Whether the row is a non-data row (inherited from [NonDataRow](../classes/NonDataRow.md)).

***

### avg?

> `optional` **avg**: `Record`\<`string`, `any`\>

Per-field average values.

***

### group?

> `optional` **group**: [`Group`](../classes/Group.md)\<`TEntity`\>

Parent group this totals row belongs to.

***

### initialized?

> `optional` **initialized**: `boolean`

Whether totals have been fully calculated; `false` for lazy totals.

***

### max?

> `optional` **max**: `Record`\<`string`, `any`\>

Per-field maximum values.

***

### min?

> `optional` **min**: `Record`\<`string`, `any`\>

Per-field minimum values.

***

### sum?

> `optional` **sum**: `Record`\<`string`, `any`\>

Per-field sum values.
