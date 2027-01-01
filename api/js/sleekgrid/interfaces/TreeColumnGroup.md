[@serenity-is/sleekgrid](../README.md) / TreeColumnGroup

# Interface: TreeColumnGroup\<TItem\>

Defined in: [src/grid/tree-columns.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts)

A group of columns in a tree of columns, which is displayed over them with a header of its own.

## Extends

- [`ColumnGroup`](ColumnGroup.md)

## Type Parameters

### TItem

`TItem` = `any`

## Properties

### columns

> **columns**: [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

The columns, and the groups, under this group.

***

### headerCssClass?

> `optional` **headerCssClass**: `string`

CSS class(es) applied to the header cell of the group.

#### Inherited from

[`ColumnGroup`](ColumnGroup.md).[`headerCssClass`](ColumnGroup.md#headercssclass)

***

### id?

> `optional` **id**: `string`

Identifies the group, its `name` by default. Adjacent columns are under the same header when their groups have the same id.

#### Inherited from

[`ColumnGroup`](ColumnGroup.md).[`id`](ColumnGroup.md#id)

***

### name?

> `optional` **name**: `string`

The title of the group.

#### Inherited from

[`ColumnGroup`](ColumnGroup.md).[`name`](ColumnGroup.md#name)

***

### toolTip?

> `optional` **toolTip**: `string`

Tooltip of the header cell of the group.

#### Inherited from

[`ColumnGroup`](ColumnGroup.md).[`toolTip`](ColumnGroup.md#tooltip)

***

### visible?

> `optional` **visible**: `boolean`

Whether the columns of the group are included in [TreeColumns.visibleColumns](../classes/TreeColumns.md#visiblecolumns), `true` by default.
