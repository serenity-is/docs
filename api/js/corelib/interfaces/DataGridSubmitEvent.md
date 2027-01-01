[@serenity-is/corelib](../README.md) / DataGridSubmitEvent

# Interface: DataGridSubmitEvent

Defined in: [src/ui/datagrid/datagrid.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx)

Event raised to determine whether the grid view submit should proceed.

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Properties

### cancel?

> `optional` **cancel**: `boolean`

When true, the submit is cancelled.

***

### dataGrid

> **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`\>

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)
