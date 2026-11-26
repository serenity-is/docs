[@serenity-is/sleekgrid](../README.md) / IGroupTotals

# Interface: IGroupTotals\<TEntity\>

Defined in: [src/core/group.ts:101](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L101)

Minimal totals information attached to a [Group](../classes/Group.md). Aggregators populate
`sum`/`avg`/`min`/`max` and arbitrary data on this object.

## Type Parameters

### TEntity

`TEntity` = `any`

Row item type.

## Properties

### \_\_groupTotals?

> `optional` **\_\_groupTotals**: `boolean`

Defined in: [src/core/group.ts:105](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L105)

Marker identifying the row as a group-totals row.

***

### \_\_nonDataRow?

> `optional` **\_\_nonDataRow**: `boolean`

Defined in: [src/core/group.ts:103](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L103)

Whether the row is a non-data row (inherited from [NonDataRow](../classes/NonDataRow.md)).

***

### avg?

> `optional` **avg**: `Record`\<`string`, `any`\>

Defined in: [src/core/group.ts:113](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L113)

Per-field average values.

***

### group?

> `optional` **group**: [`Group`](../classes/Group.md)\<`TEntity`\>

Defined in: [src/core/group.ts:107](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L107)

Parent group this totals row belongs to.

***

### initialized?

> `optional` **initialized**: `boolean`

Defined in: [src/core/group.ts:109](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L109)

Whether totals have been fully calculated; `false` for lazy totals.

***

### max?

> `optional` **max**: `Record`\<`string`, `any`\>

Defined in: [src/core/group.ts:117](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L117)

Per-field maximum values.

***

### min?

> `optional` **min**: `Record`\<`string`, `any`\>

Defined in: [src/core/group.ts:115](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L115)

Per-field minimum values.

***

### sum?

> `optional` **sum**: `Record`\<`string`, `any`\>

Defined in: [src/core/group.ts:111](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L111)

Per-field sum values.
