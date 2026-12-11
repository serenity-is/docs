[@serenity-is/corelib](../README.md) / DataGridOptions

# Interface: DataGridOptions

Defined in: [src/ui/datagrid/datagridoptions.ts:7](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagridoptions.ts#L7)

Options of a [DataGrid](../classes/DataGrid.md) that place its title and toolbar buttons outside the grid, e.g. in the header of
its page. Without them the grid renders its title and all of its buttons inside its own element.

## Properties

### buttonElement()?

> `optional` **buttonElement**: (`button`, `tb`) => `void`

Defined in: [src/ui/datagrid/datagridoptions.ts:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagridoptions.ts#L19)

Called with each toolbar button of the grid, before it is added to the toolbar, so it can be placed somewhere
else, e.g. the add button in the header of the page. A button the callback leaves detached goes into the
toolbar. See ToolbarOptions.buttonElement.

#### Parameters

##### button

`HTMLElement`

##### tb

[`ToolButton`](ToolButton.md)

#### Returns

`void`

***

### hideRefreshWithPager?

> `optional` **hideRefreshWithPager**: `boolean`

Defined in: [src/ui/datagrid/datagridoptions.ts:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagridoptions.ts#L24)

Whether the grid hides the refresh button of its toolbar when it has a pager, as the pager has a reload button
that does the same. The default is `DataGrid.defaultOptions.hideRefreshWithPager`.

***

### titleElement?

> `optional` **titleElement**: `string` \| `HTMLElement` \| (`title`) => `void`

Defined in: [src/ui/datagrid/datagridoptions.ts:13](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagridoptions.ts#L13)

Where the title of the grid goes: an element or a selector it is appended to, or a callback that receives
the title element (`div.grid-title`) to place it. A title the callback leaves detached is not shown, while
getTitle and setTitle still work. The grid removes a title placed outside it when it is destroyed.
