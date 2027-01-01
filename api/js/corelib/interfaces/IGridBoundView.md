[@serenity-is/corelib](../README.md) / IGridBoundView

# Interface: IGridBoundView\<TItem\>

Defined in: [src/slick/iremoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts)

A view that loads its rows as the grid it is bound to is scrolled, so it needs to know the grid, e.g.
to load the next rows when its viewport gets near the last one.

## Extends

- [`IRemoteView`](IRemoteView.md)\<`TItem`\>

## Type Parameters

### TItem

`TItem` = `any`

## Properties

### onAjaxCall

> **onAjaxCall**: [`RemoteViewAjaxCallback`](../type-aliases/RemoteViewAjaxCallback.md)\<`TItem`\>

Callback invoked before making AJAX calls

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onAjaxCall`](IRemoteView.md#onajaxcall)

***

### onDataChanged

> `readonly` **onDataChanged**: `EventEmitter`\<[`ArgsRemoteView`](ArgsRemoteView.md)\>

Event fired when the underlying data changes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onDataChanged`](IRemoteView.md#ondatachanged)

***

### onDataLoaded

> `readonly` **onDataLoaded**: `EventEmitter`\<[`ArgsRemoteView`](ArgsRemoteView.md)\>

Event fired when data loading completes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onDataLoaded`](IRemoteView.md#ondataloaded)

***

### onDataLoading

> `readonly` **onDataLoading**: `EventEmitter`\<[`ArgsRemoteView`](ArgsRemoteView.md)\>

Event fired when data loading begins

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onDataLoading`](IRemoteView.md#ondataloading)

***

### onGroupCollapsed?

> `readonly` `optional` **onGroupCollapsed**: `EventEmitter`\<[`ArgsGroupToggle`](ArgsGroupToggle.md)\>

Event fired when a group is collapsed

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onGroupCollapsed`](IRemoteView.md#ongroupcollapsed)

***

### onGroupExpanded?

> `readonly` `optional` **onGroupExpanded**: `EventEmitter`\<[`ArgsGroupToggle`](ArgsGroupToggle.md)\>

Event fired when a group is expanded

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onGroupExpanded`](IRemoteView.md#ongroupexpanded)

***

### onPagingInfoChanged

> `readonly` **onPagingInfoChanged**: `EventEmitter`\<[`ArgsPagingInfo`](ArgsPagingInfo.md)\>

Event fired when paging information changes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onPagingInfoChanged`](IRemoteView.md#onpaginginfochanged)

***

### onProcessData

> **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Callback invoked to process data received from the server

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onProcessData`](IRemoteView.md#onprocessdata)

***

### onRecalcRows

> `readonly` **onRecalcRows**: `EventEmitter`\<[`ArgsRecalcRows`](ArgsRecalcRows.md)\>

Event fired when rows need to be recalculated

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRecalcRows`](IRemoteView.md#onrecalcrows)

***

### onRowCountChanged

> `readonly` **onRowCountChanged**: `EventEmitter`\<[`ArgsRowCountChanged`](ArgsRowCountChanged.md)\>

Event fired when the row count changes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRowCountChanged`](IRemoteView.md#onrowcountchanged)

***

### onRowsChanged?

> `readonly` `optional` **onRowsChanged**: `EventEmitter`\<\{ `rows`: `number`[]; \}\>

Event fired when specific view rows change (values or metadata).
Payload is `{ rows }` with the list of affected view indices.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRowsChanged`](IRemoteView.md#onrowschanged)

***

### onRowsOrCountChanged?

> `readonly` `optional` **onRowsOrCountChanged**: `EventEmitter`\<[`ArgsRowsOrCountChanged`](ArgsRowsOrCountChanged.md)\>

Event fired when rows or count change

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRowsOrCountChanged`](IRemoteView.md#onrowsorcountchanged)

***

### onSubmit

> **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Callback invoked before submitting a request, can cancel the operation

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onSubmit`](IRemoteView.md#onsubmit)

***

### params

> **params**: `Record`\<`string`, `any`\>

Additional parameters to send with service requests

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`params`](IRemoteView.md#params)

***

### seekToPage

> **seekToPage**: `number`

The page number to seek to when loading data

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`seekToPage`](IRemoteView.md#seektopage)

***

### sortBy

> **sortBy**: `string`[]

Sort expressions for the data

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`sortBy`](IRemoteView.md#sortby)

***

### url

> **url**: `string`

The URL to fetch data from

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`url`](IRemoteView.md#url)

## Methods

### addData()?

> `optional` **addData**(`data`): `boolean`

Adds data received from the server to the view.

#### Parameters

##### data

`any`

The response data from the server

#### Returns

`boolean`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`addData`](IRemoteView.md#adddata)

***

### addItem()?

> `optional` **addItem**(`item`): `void`

Adds an item to the end of the items array.

#### Parameters

##### item

`any`

The item to add

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`addItem`](IRemoteView.md#additem)

***

### beginUpdate()

> **beginUpdate**(): `void`

Begins a batch update operation. Multiple changes can be made without triggering refreshes.
Call endUpdate() to complete the batch and refresh the view.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`beginUpdate`](IRemoteView.md#beginupdate)

***

### bindToGrid()

> **bindToGrid**(`grid`): `void`

Binds the view to a grid, so it loads its rows as the grid is scrolled.

#### Parameters

##### grid

`ISleekGrid`

The grid that shows the rows of the view.

#### Returns

`void`

***

### collapseAllGroups()?

> `optional` **collapseAllGroups**(`level?`): `void`

Collapses all groups at the specified level, or all levels if not specified.

#### Parameters

##### level?

`number`

Optional level to collapse. If not specified, applies to all levels.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`collapseAllGroups`](IRemoteView.md#collapseallgroups)

***

### collapseGroup()?

> `optional` **collapseGroup**(`varArgs`): `void`

Collapses a specific group.

#### Parameters

##### varArgs

`any`[]

Either a Slick.Group's "groupingKey" property, or a
variable argument list of grouping values denoting a unique path to the row.
For example, calling collapseGroup('high', '10%') will collapse the '10%' subgroup of the 'high' group.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`collapseGroup`](IRemoteView.md#collapsegroup)

***

### deleteItem()?

> `optional` **deleteItem**(`id`): `void`

Deletes an item by its ID.

#### Parameters

##### id

`any`

The ID of the item to delete

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`deleteItem`](IRemoteView.md#deleteitem)

***

### destroy()?

> `optional` **destroy**(): `void`

Stops the view when it is no longer used, e.g. with the grid of it, so the rows it asked for before are ignored.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`destroy`](IRemoteView.md#destroy)

***

### endUpdate()

> **endUpdate**(): `void`

Ends a batch update operation. If this is the outermost endUpdate call,
refreshes the view to reflect all changes made during the batch.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`endUpdate`](IRemoteView.md#endupdate)

***

### expandAllGroups()?

> `optional` **expandAllGroups**(`level?`): `void`

Expands all groups at the specified level, or all levels if not specified.

#### Parameters

##### level?

`number`

Optional level to expand. If not specified, applies to all levels.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`expandAllGroups`](IRemoteView.md#expandallgroups)

***

### expandGroup()?

> `optional` **expandGroup**(`varArgs`): `void`

Expands a specific group.

#### Parameters

##### varArgs

`any`[]

Either a Slick.Group's "groupingKey" property, or a
variable argument list of grouping values denoting a unique path to the row.
For example, calling expandGroup('high', '10%') will expand the '10%' subgroup of the 'high' group.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`expandGroup`](IRemoteView.md#expandgroup)

***

### getFilter()?

> `optional` **getFilter**(): [`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

Gets the current filter function.

#### Returns

[`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

The current filter function

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getFilter`](IRemoteView.md#getfilter)

***

### getFilteredItems()

> **getFilteredItems**(): `any`[]

Gets the filtered items (after applying the current filter).

#### Returns

`any`[]

Array of filtered items

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getFilteredItems`](IRemoteView.md#getfiltereditems)

***

### getGrandTotals()

> **getGrandTotals**(): `IGroupTotals`

Gets grand totals aggregated over the entire data set.

#### Returns

`IGroupTotals`

Grand totals object containing `sum`/`avg`/`min`/`max`, if any.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGrandTotals`](IRemoteView.md#getgrandtotals)

***

### getGrouping()?

> `optional` **getGrouping**(): [`GroupInfo`](GroupInfo.md)\<`TItem`\>[]

Gets the current grouping configuration.

#### Returns

[`GroupInfo`](GroupInfo.md)\<`TItem`\>[]

Array of grouping information

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGrouping`](IRemoteView.md#getgrouping)

***

### getGroupItemMetadataProvider()?

> `optional` **getGroupItemMetadataProvider**(): `GroupItemMetadataProvider`

Gets the group item metadata provider.

#### Returns

`GroupItemMetadataProvider`

The metadata provider

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGroupItemMetadataProvider`](IRemoteView.md#getgroupitemmetadataprovider)

***

### getGroups()?

> `optional` **getGroups**(): `Group`\<`TItem`\>[]

Gets the current groups.

#### Returns

`Group`\<`TItem`\>[]

Array of groups

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGroups`](IRemoteView.md#getgroups)

***

### getIdPropertyName()

> **getIdPropertyName**(): `string`

Gets the name of the property used as the unique identifier for items.

#### Returns

`string`

The ID property name

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getIdPropertyName`](IRemoteView.md#getidpropertyname)

***

### getIdxById()

> **getIdxById**(`id`): `number`

Gets the index of an item by its ID.

#### Parameters

##### id

`any`

The ID of the item

#### Returns

`number`

The index of the item, or undefined if not found

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getIdxById`](IRemoteView.md#getidxbyid)

***

### getItem()

> **getItem**(`row`): `IGroupTotals`\<`any`\> \| `TItem` \| `Group`\<`TItem`\>

Gets the item at the specified view row.

#### Parameters

##### row

`number`

Zero-based view index.

#### Returns

`IGroupTotals`\<`any`\> \| `TItem` \| `Group`\<`TItem`\>

Data item, `Group` header, or `IGroupTotals` row.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItem`](IRemoteView.md#getitem)

***

### getItemById()

> **getItemById**(`id`): `TItem`

Gets an item by its ID.

#### Parameters

##### id

`any`

The ID of the item

#### Returns

`TItem`

The item with the specified ID

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItemById`](IRemoteView.md#getitembyid)

***

### getItemByIdx()

> **getItemByIdx**(`i`): `any`

Gets an item by its index in the items array.

#### Parameters

##### i

`number`

The index of the item

#### Returns

`any`

The item at the specified index

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItemByIdx`](IRemoteView.md#getitembyidx)

***

### getItemMetadata()?

> `optional` **getItemMetadata**(`row`): `ItemMetadata`\<`TItem`\>

Gets row metadata (CSS classes, per-column overrides) for the specified view row.

#### Parameters

##### row

`number`

Zero-based view index.

#### Returns

`ItemMetadata`\<`TItem`\>

Metadata object or `undefined` when none applies.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItemMetadata`](IRemoteView.md#getitemmetadata)

***

### getItemMetadataCallback()

> **getItemMetadataCallback**(): (`item`, `row`) => `ItemMetadata`\<`TItem`\>

Gets a callback function to retrieve item metadata. This can be used to dynamically assign CSS classes or other properties to items.

#### Returns

> (`item`, `row`): `ItemMetadata`\<`TItem`\>

##### Parameters

###### item

`TItem`

###### row

`number`

##### Returns

`ItemMetadata`\<`TItem`\>

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItemMetadataCallback`](IRemoteView.md#getitemmetadatacallback)

***

### getItems()

> **getItems**(): `TItem`[]

Gets all items in the view.

#### Returns

`TItem`[]

Array of all items

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItems`](IRemoteView.md#getitems)

***

### getLength()

> **getLength**(): `number`

Gets the total number of rows currently in the view (including group headers/totals).

#### Returns

`number`

Row count.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getLength`](IRemoteView.md#getlength)

***

### getLocalSort()?

> `optional` **getLocalSort**(): `boolean`

Gets whether local sorting is enabled.

#### Returns

`boolean`

true if local sorting is enabled

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getLocalSort`](IRemoteView.md#getlocalsort)

***

### getPagingInfo()

> **getPagingInfo**(): [`PagingInfo`](PagingInfo.md)

Gets the current paging information.

#### Returns

[`PagingInfo`](PagingInfo.md)

Object containing paging state information

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getPagingInfo`](IRemoteView.md#getpaginginfo)

***

### getPagingInfoText()?

> `optional` **getPagingInfoText**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Gets the content a pager can show before its controls, e.g. the totals of the page and of all the
rows. The pager calls it on every update, and shows nothing when it returns nothing, so a view
without aggregates does not have to implement it. A string is shown as text, so anything with
markup is returned as an element or a fragment instead.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The content to show, or nothing.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getPagingInfoText`](IRemoteView.md#getpaginginfotext)

***

### getRowById()?

> `optional` **getRowById**(`id`): `number`

Gets the row index for an item by its ID.

#### Parameters

##### id

`any`

The ID of the item

#### Returns

`number`

The row index of the item

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getRowById`](IRemoteView.md#getrowbyid)

***

### getRowByItem()?

> `optional` **getRowByItem**(`item`): `number`

Gets the row index for an item.

#### Parameters

##### item

`any`

The item to find

#### Returns

`number`

The row index of the item

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getRowByItem`](IRemoteView.md#getrowbyitem)

***

### getRows()

> **getRows**(): (`Group`\<`any`\> \| `GroupTotals`\<`any`\> \| `TItem`)[]

Gets all rows in the view (including group rows and totals rows).

#### Returns

(`Group`\<`any`\> \| `GroupTotals`\<`any`\> \| `TItem`)[]

Array of all rows

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getRows`](IRemoteView.md#getrows)

***

### getRowStripe()?

> `optional` **getRowStripe**(`row`): `"odd"` \| `"even"`

Gets the stripe (odd / even row style) of the specified view row. When not implemented,
rows are striped by their index. Grouping views use it to start each group with an odd
row like the first row of the grid, and to leave group header and totals rows unstriped.

#### Parameters

##### row

`number`

Zero-based view index.

#### Returns

`"odd"` \| `"even"`

`"odd"`, `"even"`, or `null` for a row that has neither class.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getRowStripe`](IRemoteView.md#getrowstripe)

***

### insertItem()?

> `optional` **insertItem**(`insertBefore`, `item`): `void`

Inserts an item at the specified position.

#### Parameters

##### insertBefore

`number`

The index to insert before

##### item

`any`

The item to insert

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`insertItem`](IRemoteView.md#insertitem)

***

### populate()

> **populate**(): `boolean`

Loads data from the server using the configured URL and parameters.

#### Returns

`boolean`

false if the operation was cancelled or no URL is configured

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`populate`](IRemoteView.md#populate)

***

### populateLock()

> **populateLock**(): `void`

Locks population to prevent automatic data loading.
Use this when you want to make multiple changes without triggering loads.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`populateLock`](IRemoteView.md#populatelock)

***

### populateUnlock()

> **populateUnlock**(`skipPending?`): `void`

Unlocks population. If there were pending populate calls while locked, executes them.

#### Parameters

##### skipPending?

`boolean`

Whether the pending calls are dropped, e.g. as the caller populates the view itself later.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`populateUnlock`](IRemoteView.md#populateunlock)

***

### refresh()

> **refresh**(): `void`

Refresh the view by recalculating the rows and notifying changes.
Note that this does not re-fetch the data from the server, use populate
method for that purpose.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`refresh`](IRemoteView.md#refresh)

***

### reSort()

> **reSort**(): `void`

Re-sorts the items using the current sort settings.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`reSort`](IRemoteView.md#resort)

***

### setFilter()

> **setFilter**(`filterFn`): `void`

Sets the filter function to apply to items.

#### Parameters

##### filterFn

[`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

The filter function to apply

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setFilter`](IRemoteView.md#setfilter)

***

### setGrouping()?

> `optional` **setGrouping**(`groupingInfo`): `void`

Sets the grouping configuration for the view.

#### Parameters

##### groupingInfo

Grouping information or array of grouping information

[`GroupInfo`](GroupInfo.md)\<`TItem`\> | [`GroupInfo`](GroupInfo.md)\<`TItem`\>[]

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setGrouping`](IRemoteView.md#setgrouping)

***

### setGroupItemMetadataProvider()?

> `optional` **setGroupItemMetadataProvider**(`value`): `void`

Sets the group item metadata provider.

#### Parameters

##### value

`GroupItemMetadataProvider`

The metadata provider to set

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setGroupItemMetadataProvider`](IRemoteView.md#setgroupitemmetadataprovider)

***

### setItemMetadataCallback()

> **setItemMetadataCallback**(`value`): `void`

Sets a callback function to retrieve item metadata. This can be used to dynamically assign CSS classes or other properties to items.

#### Parameters

##### value

(`item`, `row`) => `ItemMetadata`\<`TItem`\>

The item metadata callback.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setItemMetadataCallback`](IRemoteView.md#setitemmetadatacallback)

***

### setItems()

> **setItems**(`data`, `newIdProperty?`): `void`

Sets the items in the view and optionally changes the ID property.

#### Parameters

##### data

`any`[]

Array of items to set

##### newIdProperty?

Optional new ID property name, or boolean to reset

`string` | `boolean`

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setItems`](IRemoteView.md#setitems)

***

### setLocalSort()?

> `optional` **setLocalSort**(`value`): `void`

Sets whether to use local sorting. When enabled, sorting is done client-side.

#### Parameters

##### value

`boolean`

Whether to enable local sorting

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setLocalSort`](IRemoteView.md#setlocalsort)

***

### setPagingOptions()

> **setPagingOptions**(`args`): `void`

Sets paging options and triggers a data reload if options changed.

#### Parameters

##### args

[`PagingOptions`](PagingOptions.md)

The paging options to set

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setPagingOptions`](IRemoteView.md#setpagingoptions)

***

### setSummaryOptions()?

> `optional` **setSummaryOptions**(`summary`): `void`

Sets summary/aggregation options for the view.

#### Parameters

##### summary

[`SummaryOptions`](SummaryOptions.md)

Object containing aggregators and other summary options

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`setSummaryOptions`](IRemoteView.md#setsummaryoptions)

***

### sort()?

> `optional` **sort**(`comparer?`, `ascending?`): `void`

Sorts the items using the specified comparer function.

#### Parameters

##### comparer?

(`a`, `b`) => `number`

Optional custom comparer function

##### ascending?

`boolean`

Whether to sort in ascending order (default true)

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`sort`](IRemoteView.md#sort)

***

### sortedAddItem()?

> `optional` **sortedAddItem**(`item`): `void`

Adds an item in sorted order.

#### Parameters

##### item

`any`

The item to add

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`sortedAddItem`](IRemoteView.md#sortedadditem)

***

### sortedUpdateItem()?

> `optional` **sortedUpdateItem**(`id`, `item`): `void`

Updates an item while maintaining sorted order.

#### Parameters

##### id

`any`

The ID of the item to update

##### item

`any`

The new item data

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`sortedUpdateItem`](IRemoteView.md#sortedupdateitem)

***

### syncGridCellCssStyles()?

> `optional` **syncGridCellCssStyles**(`grid`, `key`): `void`

Syncs cell CSS styles between the grid and the data view.

#### Parameters

##### grid

`ISleekGrid`

The grid to sync with.

##### key

`string`

The CSS style key.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`syncGridCellCssStyles`](IRemoteView.md#syncgridcellcssstyles)

***

### syncGridSelection()?

> `optional` **syncGridSelection**(`grid`, `preserveHidden?`, `preserveHiddenOnSelectionChange?`): `EventEmitter`\<`any`, \{ \}\>

Wires the grid and the DataView together to keep row selection tied to item ids.

#### Parameters

##### grid

`ISleekGrid`

The grid to sync selection with.

##### preserveHidden?

`boolean`

Whether to keep selected items that go out of view due to filtering.

##### preserveHiddenOnSelectionChange?

`boolean`

Whether to keep hidden items selected when selection changes.

#### Returns

`EventEmitter`\<`any`, \{ \}\>

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`syncGridSelection`](IRemoteView.md#syncgridselection)

***

### updateItem()

> **updateItem**(`id`, `item`): `void`

Updates an existing item in the view.

#### Parameters

##### id

`any`

The ID of the item to update

##### item

`any`

The new item data

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`updateItem`](IRemoteView.md#updateitem)
