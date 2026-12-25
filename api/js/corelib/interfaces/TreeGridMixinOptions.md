[@serenity-is/corelib](../README.md) / TreeGridMixinOptions

# Interface: TreeGridMixinOptions\<TItem\>

Defined in: [src/ui/datagrid/treegridmixin.ts:185](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/treegridmixin.ts#L185)

Options for [TreeGridMixin](../classes/TreeGridMixin.md).

## Type Parameters

### TItem

`TItem`

Row type displayed in the grid.

## Properties

### getParentId()

> **getParentId**: (`item`) => `any`

Defined in: [src/ui/datagrid/treegridmixin.ts:189](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/treegridmixin.ts#L189)

Callback that returns the parent identifier for a row.

#### Parameters

##### item

`TItem`

#### Returns

`any`

***

### grid

> **grid**: [`DataGrid`](../classes/DataGrid.md)\<`TItem`, `any`\>

Defined in: [src/ui/datagrid/treegridmixin.ts:187](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/treegridmixin.ts#L187)

Target data grid to enhance with tree behaviour.

***

### initialCollapse()?

> `optional` **initialCollapse**: () => `boolean`

Defined in: [src/ui/datagrid/treegridmixin.ts:193](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/treegridmixin.ts#L193)

Optional callback that controls whether rows start collapsed.

#### Returns

`boolean`

***

### toggleField

> **toggleField**: `string`

Defined in: [src/ui/datagrid/treegridmixin.ts:191](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/treegridmixin.ts#L191)

Field / column id where the expand/collapse toggle is rendered.
