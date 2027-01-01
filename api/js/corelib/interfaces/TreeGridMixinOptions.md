[@serenity-is/corelib](../README.md) / TreeGridMixinOptions

# Interface: TreeGridMixinOptions\<TItem\>

Defined in: [src/ui/datagrid/treegridmixin.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/treegridmixin.ts)

Options for [TreeGridMixin](../classes/TreeGridMixin.md).

## Type Parameters

### TItem

`TItem`

Row type displayed in the grid.

## Properties

### getParentId()

> **getParentId**: (`item`) => `any`

Callback that returns the parent identifier for a row.

#### Parameters

##### item

`TItem`

#### Returns

`any`

***

### grid

> **grid**: [`DataGrid`](../classes/DataGrid.md)\<`TItem`, `any`\>

Target data grid to enhance with tree behaviour.

***

### initialCollapse()?

> `optional` **initialCollapse**: () => `boolean`

Optional callback that controls whether rows start collapsed.

#### Returns

`boolean`

***

### toggleField

> **toggleField**: `string`

Field / column id where the expand/collapse toggle is rendered.
