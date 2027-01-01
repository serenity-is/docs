[@serenity-is/corelib](../README.md) / DataGridProcessEvent

# Interface: DataGridProcessEvent\<TItem\>

Defined in: [src/ui/datagrid/datagrid.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx)

Event raised when the view processes a list response.

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Type Parameters

### TItem

`TItem`

Row type displayed in the grid.

## Properties

### response

> **response**: [`ListResponse`](ListResponse.md)\<`TItem`\>

The list response being processed.

## Inherited Members

From [`DataGridEvent`](DataGridEvent.md): [`dataGrid`](DataGridEvent.md#datagrid)
