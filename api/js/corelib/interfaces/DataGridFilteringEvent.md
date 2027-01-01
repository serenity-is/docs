[@serenity-is/corelib](../README.md) / DataGridFilteringEvent

# Interface: DataGridFilteringEvent\<TItem\>

Defined in: [src/ui/datagrid/datagrid.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx)

Event raised while filtering items in the view.

## Extends

- [`DataGridEvent`](DataGridEvent.md)

## Type Parameters

### TItem

`TItem` = `any`

Row type displayed in the grid.

## Properties

### dataGrid

> **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`\>

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)

***

### ignoreCollapsed?

> `optional` **ignoreCollapsed**: `boolean`

Whether an item that is only hidden under a collapsed row, e.g. of a tree, is a match.

***

### isMatch

> **isMatch**: `boolean`

Whether the item matches the filter; subscribers may change this.

***

### item

> **item**: `TItem`

The item being filtered.
