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

### visible?

> `optional` **visible**: `boolean`

Whether the columns of the group are included in [TreeColumns.visibleColumns](../classes/TreeColumns.md#visiblecolumns), `true` by default.

## Inherited Members

From [`ColumnGroup`](ColumnGroup.md): [`headerCssClass`](ColumnGroup.md#headercssclass), [`id`](ColumnGroup.md#id), [`name`](ColumnGroup.md#name), [`toolTip`](ColumnGroup.md#tooltip)
