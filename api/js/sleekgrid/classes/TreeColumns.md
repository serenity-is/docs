[@serenity-is/sleekgrid](../README.md) / TreeColumns

# Class: TreeColumns\<TItem\>

Defined in: [src/grid/tree-columns.ts:65](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L65)

Columns that are defined as a tree, i.e. grouped under headers of their own. A grid has a flat list of columns, so pass
[TreeColumns.extractColumns](#extractcolumns) to it, whose columns know the groups over them by `headerGroups`:

## Example

```ts
new SleekGrid(container, data, new TreeColumns([
    { field: "Name" },
    { id: "y2026", name: "2026", columns: [{ field: "Q1" }, { field: "Q2" }] }
]).extractColumns(), options);
```

## Type Parameters

### TItem

`TItem` = `any`

The type of the rows.

## Constructors

### Constructor

> **new TreeColumns**\<`TItem`\>(`treeColumns`): `TreeColumns`\<`TItem`\>

Defined in: [src/grid/tree-columns.ts:75](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L75)

#### Parameters

##### treeColumns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

The columns and the groups, which may be nested.

#### Returns

`TreeColumns`\<`TItem`\>

## Properties

### columnsById

> **columnsById**: `object` = `{}`

Defined in: [src/grid/tree-columns.ts:70](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L70)

Index of the columns and the groups by their `id`, populated during [TreeColumns.init](#init).

#### Index Signature

\[`key`: `string`\]: [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>

## Methods

### extractColumns()

> **extractColumns**(): [`Column`](../interfaces/Column.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:119](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L119)

Returns the columns of the tree without the groups, in their order, for a grid.

#### Returns

[`Column`](../interfaces/Column.md)\<`TItem`\>[]

***

### filter()

> **filter**(`condition`): [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:161](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L161)

Returns the tree with the nodes that meet a condition, without the groups that have no columns left. The groups are
copies, so this tree is not changed, while the columns are the same objects.

#### Parameters

##### condition

(`node`) => `boolean`

Tells whether to keep a column or a group. The columns of a group that is left out are left out too.

#### Returns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

***

### getById()

> **getById**(`id`): [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>

Defined in: [src/grid/tree-columns.ts:191](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L191)

Returns a column, or a group, by its id.

#### Parameters

##### id

`string`

The id to find.

#### Returns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>

***

### getColumnsInDepth()

> **getColumnsInDepth**(`depth`): [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:134](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L134)

Returns the columns and the groups at a level of the tree.

#### Parameters

##### depth

`number`

The level, 0 for the top one.

#### Returns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

***

### getColumnsInGroup()

> **getColumnsInGroup**(`groups`): [`Column`](../interfaces/Column.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:145](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L145)

Returns the columns under groups, at any level.

#### Parameters

##### groups

The group, or the groups.

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\> | [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

#### Returns

[`Column`](../interfaces/Column.md)\<`TItem`\>[]

***

### getDepth()

> **getDepth**(): `number`

Defined in: [src/grid/tree-columns.ts:126](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L126)

Returns the number of the levels of the tree, 1 when there are no groups.

#### Returns

`number`

***

### getInIds()

> **getInIds**(`ids`): [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:199](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L199)

Returns the columns, or the groups, with the ids.

#### Parameters

##### ids

`string`[]

The ids in the order to return, `undefined` for the ones that are not in the tree.

#### Returns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

***

### getTreeColumns()

> **getTreeColumns**(): [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:112](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L112)

Returns the tree passed to the constructor.

#### Returns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

***

### hasDepth()

> **hasDepth**(): `boolean`

Defined in: [src/grid/tree-columns.ts:105](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L105)

Returns whether any of the columns is in a group.

#### Returns

`boolean`

***

### init()

> **init**(): `void`

Defined in: [src/grid/tree-columns.ts:83](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L83)

Indexes the tree, and sets the `headerGroups` of its columns. Call it again after changing the tree.

#### Returns

`void`

***

### reOrder()

> **reOrder**(`grid`): `void`

Defined in: [src/grid/tree-columns.ts:169](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L169)

Reorders the tree as the columns of a grid are, e.g. after they are dragged. A group is where its first column is.

#### Parameters

##### grid

[`TreeColumnsGrid`](../interfaces/TreeColumnsGrid.md)

The grid, or anything that knows the indexes of the columns. The ones it doesn't have come first.

#### Returns

`void`

***

### visibleColumns()

> **visibleColumns**(): [`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]

Defined in: [src/grid/tree-columns.ts:152](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/tree-columns.ts#L152)

Returns the tree without the columns and the groups whose `visible` is `false`.

#### Returns

[`TreeColumn`](../type-aliases/TreeColumn.md)\<`TItem`\>[]
