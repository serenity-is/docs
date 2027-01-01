[@serenity-is/sleekgrid](../README.md) / ColumnGroup

# Interface: ColumnGroup

Defined in: [src/core/column.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts)

A group of columns, which has a header of its own over the headers of its columns.

## Extended by

- [`TreeColumnGroup`](TreeColumnGroup.md)

## Properties

### headerCssClass?

> `optional` **headerCssClass**: `string`

CSS class(es) applied to the header cell of the group.

***

### id?

> `optional` **id**: `string`

Identifies the group, its `name` by default. Adjacent columns are under the same header when their groups have the same id.

***

### name?

> `optional` **name**: `string`

The title of the group.

***

### toolTip?

> `optional` **toolTip**: `string`

Tooltip of the header cell of the group.
