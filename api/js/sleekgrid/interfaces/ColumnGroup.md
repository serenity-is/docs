[@serenity-is/sleekgrid](../README.md) / ColumnGroup

# Interface: ColumnGroup

Defined in: [src/core/column.ts:9](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L9)

A group of columns, which has a header of its own over the headers of its columns.

## Extended by

- [`TreeColumnGroup`](TreeColumnGroup.md)

## Properties

### headerCssClass?

> `optional` **headerCssClass**: `string`

Defined in: [src/core/column.ts:15](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L15)

CSS class(es) applied to the header cell of the group.

***

### id?

> `optional` **id**: `string`

Defined in: [src/core/column.ts:11](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L11)

Identifies the group, its `name` by default. Adjacent columns are under the same header when their groups have the same id.

***

### name?

> `optional` **name**: `string`

Defined in: [src/core/column.ts:13](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L13)

The title of the group.

***

### toolTip?

> `optional` **toolTip**: `string`

Defined in: [src/core/column.ts:17](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L17)

Tooltip of the header cell of the group.
