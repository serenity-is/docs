[@serenity-is/corelib](../README.md) / DataGridProcessEvent

# Interface: DataGridProcessEvent\<TItem\>

Defined in: [src/ui/datagrid/datagrid.tsx:2287](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2287)

Event raised when the view processes a list response.

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Type Parameters

### TItem

`TItem`

Row type displayed in the grid.

## Properties

### dataGrid

> **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2255](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2255)

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)

***

### response

> **response**: [`ListResponse`](ListResponse.md)\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2289](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2289)

The list response being processed.
