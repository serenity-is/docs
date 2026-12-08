[@serenity-is/corelib](../README.md) / DataGridFilteringEvent

# Interface: DataGridFilteringEvent\<TItem\>

Defined in: [src/ui/datagrid/datagrid.tsx:2276](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2276)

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

Defined in: [src/ui/datagrid/datagrid.tsx:2255](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2255)

The data grid that raised the event.

#### Inherited from

[`DataGridEvent`](DataGridEvent.md).[`dataGrid`](DataGridEvent.md#datagrid)

***

### isMatch

> **isMatch**: `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:2280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2280)

Whether the item matches the filter; subscribers may change this.

***

### item

> **item**: `TItem`

Defined in: [src/ui/datagrid/datagrid.tsx:2278](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2278)

The item being filtered.
