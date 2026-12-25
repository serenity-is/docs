[@serenity-is/corelib](../README.md) / RemoteView

# Class: RemoteView\<TItem\>

Defined in: [src/slick/remoteview.ts:149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L149)

A data view that supports remote data loading, sorting, filtering, grouping, and paging.
Extends the functionality of SleekGrid's DataView with server-side data operations.

## Type Parameters

### TItem

`TItem` = `any`

## Implements

- [`IRemoteView`](../interfaces/IRemoteView.md)\<`TItem`\>

## Constructors

### Constructor

> **new RemoteView**\<`TItem`\>(`options`): `RemoteView`\<`TItem`\>

Defined in: [src/slick/remoteview.ts:269](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L269)

Creates a new RemoteView.

#### Parameters

##### options

[`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)\<`TItem`\>

Configuration options for the view.

#### Returns

`RemoteView`\<`TItem`\>

## Properties

### indeterminatePaging

> **indeterminatePaging**: `boolean`

Defined in: [src/slick/remoteview.ts:226](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L226)

Whether the view pages without knowing the total number of the rows, which is slow to count for large tables. It asks the
server whether there are more rows after the page, instead of their count, so the pager can only go to the next page
while there are more. The total count of its paging info is then only the number of the rows known so far, see
[PagingInfo.indeterminate](../interfaces/PagingInfo.md#indeterminate).

***

### more

> `protected` **more**: `boolean` = `false`

Defined in: [src/slick/remoteview.ts:228](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L228)

Whether there are more rows after the ones of the view, which is only known when paging is indeterminate.

***

### onAjaxCall

> **onAjaxCall**: [`RemoteViewAjaxCallback`](../type-aliases/RemoteViewAjaxCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:239](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L239)

Callback invoked before AJAX calls are made.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onAjaxCall`](../interfaces/IRemoteView.md#onajaxcall)

***

### onDataChanged

> `readonly` **onDataChanged**: `EventEmitter`\<[`ArgsRemoteView`](../interfaces/ArgsRemoteView.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:245](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L245)

Event fired when the underlying data changes.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onDataChanged`](../interfaces/IRemoteView.md#ondatachanged)

***

### onDataLoaded

> `readonly` **onDataLoaded**: `EventEmitter`\<[`ArgsRemoteView`](../interfaces/ArgsRemoteView.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:247](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L247)

Event fired when data loading completes.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onDataLoaded`](../interfaces/IRemoteView.md#ondataloaded)

***

### onDataLoading

> `readonly` **onDataLoading**: `EventEmitter`\<[`ArgsRemoteView`](../interfaces/ArgsRemoteView.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:249](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L249)

Event fired when data loading begins.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onDataLoading`](../interfaces/IRemoteView.md#ondataloading)

***

### onGroupCollapsed

> `readonly` **onGroupCollapsed**: `EventEmitter`\<[`ArgsGroupToggle`](../interfaces/ArgsGroupToggle.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:251](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L251)

Event fired when a group is collapsed.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onGroupCollapsed`](../interfaces/IRemoteView.md#ongroupcollapsed)

***

### onGroupExpanded

> `readonly` **onGroupExpanded**: `EventEmitter`\<[`ArgsGroupToggle`](../interfaces/ArgsGroupToggle.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:253](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L253)

Event fired when a group is expanded.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onGroupExpanded`](../interfaces/IRemoteView.md#ongroupexpanded)

***

### onPagingInfoChanged

> `readonly` **onPagingInfoChanged**: `EventEmitter`\<[`ArgsPagingInfo`](../interfaces/ArgsPagingInfo.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:255](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L255)

Event fired when paging information changes.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onPagingInfoChanged`](../interfaces/IRemoteView.md#onpaginginfochanged)

***

### onProcessData

> **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:241](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L241)

Callback invoked to process data received from the server.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onProcessData`](../interfaces/IRemoteView.md#onprocessdata)

***

### onRecalcRows

> `readonly` **onRecalcRows**: `EventEmitter`\<[`ArgsRecalcRows`](../interfaces/ArgsRecalcRows.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L257)

Event fired when rows need to be recalculated.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onRecalcRows`](../interfaces/IRemoteView.md#onrecalcrows)

***

### onRowCountChanged

> `readonly` **onRowCountChanged**: `EventEmitter`\<[`ArgsRowCountChanged`](../interfaces/ArgsRowCountChanged.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:259](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L259)

Event fired when the row count changes.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onRowCountChanged`](../interfaces/IRemoteView.md#onrowcountchanged)

***

### onRowsChanged

> `readonly` **onRowsChanged**: `EventEmitter`\<[`ArgsRowsChanged`](../interfaces/ArgsRowsChanged.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:261](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L261)

Event fired when row indices change.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onRowsChanged`](../interfaces/IRemoteView.md#onrowschanged)

***

### onRowsOrCountChanged

> `readonly` **onRowsOrCountChanged**: `EventEmitter`\<[`ArgsRowsOrCountChanged`](../interfaces/ArgsRowsOrCountChanged.md), \{ \}\>

Defined in: [src/slick/remoteview.ts:263](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L263)

Event fired when rows or row count change.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onRowsOrCountChanged`](../interfaces/IRemoteView.md#onrowsorcountchanged)

***

### onSubmit

> **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:243](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L243)

Callback invoked before submitting a request; return false to cancel.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`onSubmit`](../interfaces/IRemoteView.md#onsubmit)

***

### page

> `protected` **page**: `number` = `1`

Defined in: [src/slick/remoteview.ts:190](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L190)

The page of the rows of the view, which a view that doesn't page by them, e.g. one appending the rows, keeps as 1.

***

### params

> **params**: `Record`\<`string`, `any`\>

Defined in: [src/slick/remoteview.ts:212](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L212)

Additional parameters to send with service requests.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`params`](../interfaces/IRemoteView.md#params)

***

### seekToPage

> **seekToPage**: `number`

Defined in: [src/slick/remoteview.ts:232](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L232)

The page number to seek to when loading data.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`seekToPage`](../interfaces/IRemoteView.md#seektopage)

***

### serverAggregates

> **serverAggregates**: `boolean`

Defined in: [src/slick/remoteview.ts:219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L219)

Whether to ask the server to calculate the aggregates of the summary options, e.g. the totals of the grid footer, from all
the rows the request matches, instead of calculating them from the rows of the current page. A server that doesn't
support it doesn't return them, in which case the view calculates them from its rows as usual. The
aggregators that the server can't calculate, like the weighted average, are also calculated from the rows.

***

### sortBy

> **sortBy**: `string`[]

Defined in: [src/slick/remoteview.ts:234](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L234)

Sort expressions for the data (e.g. "Name" or "Name desc").

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`sortBy`](../interfaces/IRemoteView.md#sortby)

***

### totalCount

> `protected` **totalCount**: `number` = `null`

Defined in: [src/slick/remoteview.ts:207](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L207)

The total number of the rows, or the number of the ones known so far when paging is indeterminate.

***

### url

> **url**: `string`

Defined in: [src/slick/remoteview.ts:236](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L236)

The URL of the service endpoint for data requests.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`url`](../interfaces/IRemoteView.md#url)

***

### groupingDelimiter

> `readonly` `static` **groupingDelimiter**: `string`

Defined in: [src/slick/remoteview.ts:652](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L652)

The text that separates the values of the groups in the grouping key of a group, from the outermost one.

***

### groupingInfoDefaults

> `readonly` `static` **groupingInfoDefaults**: [`GroupInfo`](../interfaces/GroupInfo.md)\<`any`\>

Defined in: [src/slick/remoteview.ts:299](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L299)

Default configuration for grouping information

## Accessors

### idField

#### Get Signature

> **get** **idField**(): `string`

Defined in: [src/slick/remoteview.ts:2044](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2044)

##### Deprecated

Gets the ID property name, for compatibility.

##### Returns

`string`

The ID property name.

## Methods

### addData()

> **addData**(`data`): `boolean`

Defined in: [src/slick/remoteview.ts:1753](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1753)

Adds data received from the server to the view.

#### Parameters

##### data

`any`

The response data from the server.

#### Returns

`boolean`

False if the data could not be added.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`addData`](../interfaces/IRemoteView.md#adddata)

***

### addItem()

> **addItem**(`item`): `void`

Defined in: [src/slick/remoteview.ts:1029](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1029)

Adds an item to the end of the items array.

#### Parameters

##### item

`any`

The item to add.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`addItem`](../interfaces/IRemoteView.md#additem)

***

### applyResponse()

> `protected` **applyResponse**(`data`): `boolean` \| `void`

Defined in: [src/slick/remoteview.ts:1795](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1795)

Sets the paging state and the items of the view from a response, which replace the ones it has. A view that loads its
rows in another way, e.g. by appending them, can override it.

#### Parameters

##### data

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The response, whose TotalCount and Entities are never null.

#### Returns

`boolean` \| `void`

False if the rows of the response are not used, e.g. when another request is made instead.

***

### beginUpdate()

> **beginUpdate**(): `void`

Defined in: [src/slick/remoteview.ts:311](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L311)

Begins a batch update; suspends refresh until endUpdate is called.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`beginUpdate`](../interfaces/IRemoteView.md#beginupdate)

***

### collapseAllGroups()

> **collapseAllGroups**(`level?`): `void`

Defined in: [src/slick/remoteview.ts:1217](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1217)

Collapses all groups at the specified level, or all levels if not specified.

#### Parameters

##### level?

`number`

Optional level to collapse.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`collapseAllGroups`](../interfaces/IRemoteView.md#collapseallgroups)

***

### collapseGroup()

> **collapseGroup**(`constArgs`): `void`

Defined in: [src/slick/remoteview.ts:1262](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1262)

Collapses a specific group.

#### Parameters

##### constArgs

`any`[]

Grouping key or values denoting the group path.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`collapseGroup`](../interfaces/IRemoteView.md#collapsegroup)

***

### createGroupItemMetadataProvider()

> `protected` **createGroupItemMetadataProvider**(): `GroupItemMetadataProvider`

Defined in: [src/slick/remoteview.ts:824](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L824)

Returns the group item metadata provider the view creates when it doesn't have one, with
the options of the view applied. Options that are not set are not passed, so the defaults
of the provider, which can be changed via `GroupItemMetadataProvider.defaults`, still apply.

#### Returns

`GroupItemMetadataProvider`

A new group item metadata provider.

***

### deleteItem()

> **deleteItem**(`id`): `void`

Defined in: [src/slick/remoteview.ts:1039](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1039)

Deletes an item by its ID.

#### Parameters

##### id

`any`

The ID of the item to delete.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`deleteItem`](../interfaces/IRemoteView.md#deleteitem)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/slick/remoteview.ts:1986](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1986)

Stops the view, which is what a grid does when it is destroyed: the rows it asked for that arrive after that are
ignored, and it notifies nothing, as what it notified may not be there anymore.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`destroy`](../interfaces/IRemoteView.md#destroy)

***

### endUpdate()

> **endUpdate**(): `void`

Defined in: [src/slick/remoteview.ts:316](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L316)

Ends a batch update and refreshes the view if outermost.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`endUpdate`](../interfaces/IRemoteView.md#endupdate)

***

### expandAllGroups()

> **expandAllGroups**(`level?`): `void`

Defined in: [src/slick/remoteview.ts:1225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1225)

Expands all groups at the specified level, or all levels if not specified.

#### Parameters

##### level?

`number`

Optional level to expand.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`expandAllGroups`](../interfaces/IRemoteView.md#expandallgroups)

***

### expandGroup()

> **expandGroup**(`constArgs`): `void`

Defined in: [src/slick/remoteview.ts:1271](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1271)

Expands a specific group.

#### Parameters

##### constArgs

`any`[]

Grouping key or values denoting the group path.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`expandGroup`](../interfaces/IRemoteView.md#expandgroup)

***

### getFilter()

> **getFilter**(): [`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:546](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L546)

Gets the current filter function.

#### Returns

[`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

The current filter function.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getFilter`](../interfaces/IRemoteView.md#getfilter)

***

### getFilteredItems()

> **getFilteredItems**(): `TItem`[]

Defined in: [src/slick/remoteview.ts:538](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L538)

Gets the filtered items (after applying the current filter).

#### Returns

`TItem`[]

Array of filtered items.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getFilteredItems`](../interfaces/IRemoteView.md#getfiltereditems)

***

### getGrandTotals()

> **getGrandTotals**(): `IGroupTotals`

Defined in: [src/slick/remoteview.ts:605](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L605)

Gets the grand totals for the view.

#### Returns

`IGroupTotals`

The grand totals object.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getGrandTotals`](../interfaces/IRemoteView.md#getgrandtotals)

***

### getGrouping()

> **getGrouping**(): [`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

Defined in: [src/slick/remoteview.ts:563](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L563)

Gets the current grouping configuration.

#### Returns

[`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

Array of grouping information.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getGrouping`](../interfaces/IRemoteView.md#getgrouping)

***

### getGroupItemMetadataProvider()

> **getGroupItemMetadataProvider**(): `GroupItemMetadataProvider`

Defined in: [src/slick/remoteview.ts:2012](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2012)

Gets the group item metadata provider.

#### Returns

`GroupItemMetadataProvider`

The metadata provider.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getGroupItemMetadataProvider`](../interfaces/IRemoteView.md#getgroupitemmetadataprovider)

***

### getGroups()

> **getGroups**(): `Group`\<`TItem`\>[]

Defined in: [src/slick/remoteview.ts:1280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1280)

Gets the current groups.

#### Returns

`Group`\<`TItem`\>[]

Array of groups.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getGroups`](../interfaces/IRemoteView.md#getgroups)

***

### getIdPropertyName()

> **getIdPropertyName**(): `string`

Defined in: [src/slick/remoteview.ts:367](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L367)

Gets the name of the property used as the unique identifier for items.

#### Returns

`string`

The ID property name.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getIdPropertyName`](../interfaces/IRemoteView.md#getidpropertyname)

***

### getIdxById()

> **getIdxById**(`id`): `number`

Defined in: [src/slick/remoteview.ts:885](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L885)

Gets the index of an item by its ID.

#### Parameters

##### id

`any`

The ID of the item.

#### Returns

`number`

The index of the item, or undefined if not found.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getIdxById`](../interfaces/IRemoteView.md#getidxbyid)

***

### getItem()

> **getItem**(`i`): `any`

Defined in: [src/slick/remoteview.ts:1117](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1117)

Gets the item at the specified row index.

#### Parameters

##### i

`number`

The row index.

#### Returns

`any`

The item at the row.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getItem`](../interfaces/IRemoteView.md#getitem)

***

### getItemById()

> **getItemById**(`id`): `TItem`

Defined in: [src/slick/remoteview.ts:924](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L924)

Gets an item by its ID.

#### Parameters

##### id

`any`

The ID of the item.

#### Returns

`TItem`

The item with the specified ID.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getItemById`](../interfaces/IRemoteView.md#getitembyid)

***

### getItemByIdx()

> **getItemByIdx**(`i`): `any`

Defined in: [src/slick/remoteview.ts:876](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L876)

Gets an item by its index in the items array.

#### Parameters

##### i

`number`

The index of the item.

#### Returns

`any`

The item at the specified index.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getItemByIdx`](../interfaces/IRemoteView.md#getitembyidx)

***

### getItemMetadata()

> **getItemMetadata**(`row`): `ItemMetadata`\<`TItem`\>

Defined in: [src/slick/remoteview.ts:1156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1156)

Gets metadata for the specified row.

#### Parameters

##### row

`number`

The row index.

#### Returns

`ItemMetadata`\<`TItem`\>

The item metadata, or null.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getItemMetadata`](../interfaces/IRemoteView.md#getitemmetadata)

***

### getItemMetadataCallback()

> **getItemMetadataCallback**(): (`item`, `row`) => `ItemMetadata`\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2028](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2028)

Gets the callback for retrieving item metadata.

#### Returns

The item metadata callback.

> (`item`, `row`): `ItemMetadata`\<`TItem`\>

##### Parameters

###### item

`TItem`

###### row

`number`

##### Returns

`ItemMetadata`\<`TItem`\>

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getItemMetadataCallback`](../interfaces/IRemoteView.md#getitemmetadatacallback)

***

### getItems()

> **getItems**(): `TItem`[]

Defined in: [src/slick/remoteview.ts:359](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L359)

Gets all items in the view.

#### Returns

`TItem`[]

Array of all items.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getItems`](../interfaces/IRemoteView.md#getitems)

***

### getLength()

> **getLength**(): `number`

Defined in: [src/slick/remoteview.ts:1108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1108)

Gets the number of rows in the view.

#### Returns

`number`

The row count.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getLength`](../interfaces/IRemoteView.md#getlength)

***

### getLocalSort()

> **getLocalSort**(): `boolean`

Defined in: [src/slick/remoteview.ts:514](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L514)

Gets whether local sorting is enabled.

#### Returns

`boolean`

True if local sorting is enabled.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getLocalSort`](../interfaces/IRemoteView.md#getlocalsort)

***

### getPagingInfo()

> **getPagingInfo**(): [`PagingInfo`](../interfaces/PagingInfo.md)

Defined in: [src/slick/remoteview.ts:441](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L441)

Gets the current paging information.

#### Returns

[`PagingInfo`](../interfaces/PagingInfo.md)

Object containing paging state.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getPagingInfo`](../interfaces/IRemoteView.md#getpaginginfo)

***

### getRowById()

> **getRowById**(`id`): `number`

Defined in: [src/slick/remoteview.ts:914](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L914)

Gets the row index for an item by its ID.

#### Parameters

##### id

`any`

The ID of the item.

#### Returns

`number`

The row index of the item.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getRowById`](../interfaces/IRemoteView.md#getrowbyid)

***

### getRowByItem()

> **getRowByItem**(`item`): `number`

Defined in: [src/slick/remoteview.ts:904](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L904)

Gets the row index for an item.

#### Parameters

##### item

`any`

The item to find.

#### Returns

`number`

The row index of the item.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getRowByItem`](../interfaces/IRemoteView.md#getrowbyitem)

***

### getRows()

> **getRows**(): (`TItem` \| `Group`\<`any`\> \| `GroupTotals`\<`any`\>)[]

Defined in: [src/slick/remoteview.ts:1100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1100)

Gets all rows in the view (including group rows and totals rows).

#### Returns

(`TItem` \| `Group`\<`any`\> \| `GroupTotals`\<`any`\>)[]

Array of all rows.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getRows`](../interfaces/IRemoteView.md#getrows)

***

### getRowStripe()

> **getRowStripe**(`row`): `"odd"` \| `"even"`

Defined in: [src/slick/remoteview.ts:1147](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1147)

Gets the stripe (odd / even row style) of the specified row. Without grouping, rows are
striped by their index. While grouping, the data rows of each group are counted from the
group header, so the first row of every group is odd like the first row of the grid, and
group header and totals rows have no stripe.

#### Parameters

##### row

`number`

The row index.

#### Returns

`"odd"` \| `"even"`

`"odd"`, `"even"`, or null for a group header or totals row.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`getRowStripe`](../interfaces/IRemoteView.md#getrowstripe)

***

### insertItem()

> **insertItem**(`insertBefore`, `item`): `void`

Defined in: [src/slick/remoteview.ts:1019](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1019)

Inserts an item at the specified position.

#### Parameters

##### insertBefore

`number`

The index to insert before.

##### item

`any`

The item to insert.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`insertItem`](../interfaces/IRemoteView.md#insertitem)

***

### keepServerTotals()

> `protected` **keepServerTotals**(): `boolean`

Defined in: [src/slick/remoteview.ts:1862](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1862)

Whether the request that is being made keeps the server totals of the previous one instead of asking for them again,
which is for a view whose request matches the same rows, e.g. one that loads the rows after the ones it has. It is
called after [setRequestPaging](#setrequestpaging), and only when the previous request asked for them.

#### Returns

`boolean`

***

### mapIdsToRows()

> **mapIdsToRows**(`idArray`): `any`[]

Defined in: [src/slick/remoteview.ts:950](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L950)

Maps an array of IDs to their corresponding row indices.

#### Parameters

##### idArray

`any`[]

Array of item IDs to map

#### Returns

`any`[]

Array of row indices

***

### mapItemsToRows()

> **mapItemsToRows**(`itemArray`): `number`[]

Defined in: [src/slick/remoteview.ts:933](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L933)

Maps an array of items to their corresponding row indices.

#### Parameters

##### itemArray

`any`[]

Array of items to map

#### Returns

`number`[]

Array of row indices

***

### mapRowsToIds()

> **mapRowsToIds**(`rowArray`): `any`[]

Defined in: [src/slick/remoteview.ts:967](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L967)

Maps an array of row indices to their corresponding item IDs.

#### Parameters

##### rowArray

`any`[]

Array of row indices to map

#### Returns

`any`[]

Array of item IDs

***

### populate()

> **populate**(): `boolean`

Defined in: [src/slick/remoteview.ts:1870](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1870)

Loads data from the server using the configured URL and parameters.

#### Returns

`boolean`

False if the operation was cancelled or no URL is configured.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`populate`](../interfaces/IRemoteView.md#populate)

***

### populateLock()

> **populateLock**(): `void`

Defined in: [src/slick/remoteview.ts:1993](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1993)

Locks population to prevent automatic data loading.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`populateLock`](../interfaces/IRemoteView.md#populatelock)

***

### populateUnlock()

> **populateUnlock**(`skipPending?`): `void`

Defined in: [src/slick/remoteview.ts:2000](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2000)

Unlocks population; executes pending populate calls if any.

#### Parameters

##### skipPending?

`boolean`

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`populateUnlock`](../interfaces/IRemoteView.md#populateunlock)

***

### refresh()

> **refresh**(): `void`

Defined in: [src/slick/remoteview.ts:1589](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1589)

Refreshes the view by recalculating rows and notifying changes.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`refresh`](../interfaces/IRemoteView.md#refresh)

***

### reSort()

> **reSort**(): `void`

Defined in: [src/slick/remoteview.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L530)

Re-sorts the items using the current sort settings.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`reSort`](../interfaces/IRemoteView.md#resort)

***

### setFilter()

> **setFilter**(`filterFn`): `void`

Defined in: [src/slick/remoteview.ts:554](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L554)

Sets the filter function to apply to items.

#### Parameters

##### filterFn

[`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

The filter function to apply.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setFilter`](../interfaces/IRemoteView.md#setfilter)

***

### setGrouping()

> **setGrouping**(`groupingInfo`): `void`

Defined in: [src/slick/remoteview.ts:834](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L834)

Sets the grouping configuration for the view.

#### Parameters

##### groupingInfo

Grouping information or array of grouping information.

[`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\> | [`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setGrouping`](../interfaces/IRemoteView.md#setgrouping)

***

### setGroupItemMetadataProvider()

> **setGroupItemMetadataProvider**(`value`): `void`

Defined in: [src/slick/remoteview.ts:2020](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2020)

Sets the group item metadata provider.

#### Parameters

##### value

`GroupItemMetadataProvider`

The metadata provider to set.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setGroupItemMetadataProvider`](../interfaces/IRemoteView.md#setgroupitemmetadataprovider)

***

### setItemMetadataCallback()

> **setItemMetadataCallback**(`value`): `void`

Defined in: [src/slick/remoteview.ts:2036](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2036)

Sets the callback for retrieving item metadata.

#### Parameters

##### value

(`item`, `row`) => `ItemMetadata`\<`TItem`\>

The item metadata callback.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setItemMetadataCallback`](../interfaces/IRemoteView.md#setitemmetadatacallback)

***

### setItems()

> **setItems**(`data`, `newIdProperty?`): `void`

Defined in: [src/slick/remoteview.ts:376](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L376)

Sets the items in the view and optionally changes the ID property.

#### Parameters

##### data

`any`[]

Array of items to set.

##### newIdProperty?

Optional new ID property name.

`string` | `boolean`

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setItems`](../interfaces/IRemoteView.md#setitems)

***

### setLocalSort()

> **setLocalSort**(`value`): `void`

Defined in: [src/slick/remoteview.ts:522](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L522)

Sets whether to use local sorting.

#### Parameters

##### value

`boolean`

Whether to enable local sorting.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setLocalSort`](../interfaces/IRemoteView.md#setlocalsort)

***

### setPagingOptions()

> **setPagingOptions**(`args`): `void`

Defined in: [src/slick/remoteview.ts:404](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L404)

Sets paging options and triggers a data reload if options changed.

#### Parameters

##### args

[`PagingOptions`](../interfaces/PagingOptions.md)

The paging options to set.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setPagingOptions`](../interfaces/IRemoteView.md#setpagingoptions)

***

### setRefreshHints()

> **setRefreshHints**(`hints`): `void`

Defined in: [src/slick/remoteview.ts:326](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L326)

Sets hints for the next refresh operation to optimize performance.

#### Parameters

##### hints

`any`

Object containing refresh hints like isFilterNarrowing, isFilterExpanding, etc.

#### Returns

`void`

***

### setRequestPaging()

> `protected` **setRequestPaging**(`request`): `void`

Defined in: [src/slick/remoteview.ts:1848](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1848)

Sets the rows to skip and take of a request, which are the ones of the page to seek to. It is called after
onSubmit, so the params are the ones of the request. A view that loads its rows in another way can override it.

#### Parameters

##### request

[`ListRequest`](../interfaces/ListRequest.md)

The request to set the Skip and Take of.

#### Returns

`void`

***

### setSummaryOptions()

> **setSummaryOptions**(`summary`): `void`

Defined in: [src/slick/remoteview.ts:571](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L571)

Sets summary/aggregation options for the view.

#### Parameters

##### summary

[`SummaryOptions`](../interfaces/SummaryOptions.md)

Object containing aggregators and other summary options.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`setSummaryOptions`](../interfaces/IRemoteView.md#setsummaryoptions)

***

### sort()

> **sort**(`comparer?`, `ascending?`): `void`

Defined in: [src/slick/remoteview.ts:493](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L493)

Sorts the items using the specified comparer.

#### Parameters

##### comparer?

(`a`, `b`) => `number`

Optional custom comparer function.

##### ascending?

`boolean`

Whether to sort in ascending order.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`sort`](../interfaces/IRemoteView.md#sort)

***

### sortedAddItem()

> **sortedAddItem**(`item`): `void`

Defined in: [src/slick/remoteview.ts:1054](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1054)

Adds an item in sorted order.

#### Parameters

##### item

`any`

The item to add.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`sortedAddItem`](../interfaces/IRemoteView.md#sortedadditem)

***

### sortedUpdateItem()

> **sortedUpdateItem**(`id`, `item`): `void`

Defined in: [src/slick/remoteview.ts:1063](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1063)

Updates an item while maintaining sorted order.

#### Parameters

##### id

`any`

The ID of the item to update.

##### item

`any`

The new item data.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`sortedUpdateItem`](../interfaces/IRemoteView.md#sortedupdateitem)

***

### syncGridCellCssStyles()

> **syncGridCellCssStyles**(`grid`, `key`): `void`

Defined in: [src/slick/remoteview.ts:1698](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1698)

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

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`syncGridCellCssStyles`](../interfaces/IRemoteView.md#syncgridcellcssstyles)

***

### syncGridSelection()

> **syncGridSelection**(`sleekGrid`, `preserveHidden?`, `preserveHiddenOnSelectionChange?`): `EventEmitter`\<`any`\>

Defined in: [src/slick/remoteview.ts:1642](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1642)

Wires the grid and the DataView together to keep row selection tied to item ids.
This is useful since, without it, the grid only knows about rows, so if the items
move around, the same rows stay selected instead of the selection moving along
with the items.

NOTE:  This doesn't work with cell selection model.

#### Parameters

##### sleekGrid

`ISleekGrid`

The grid to sync selection with.

##### preserveHidden?

`boolean`

Whether to keep selected items that go out of the
    view due to them getting filtered out.

##### preserveHiddenOnSelectionChange?

`boolean`

Whether to keep selected items
    that are currently out of the view (see preserveHidden) as selected when selection
    changes.

#### Returns

`EventEmitter`\<`any`\>

An event that notifies when an internal list of selected row ids
    changes.  This is useful since, in combination with the above two options, it allows
    access to the full list selected row ids, and not just the ones visible to the grid.

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`syncGridSelection`](../interfaces/IRemoteView.md#syncgridselection)

***

### updateItem()

> **updateItem**(`id`, `item`): `void`

Defined in: [src/slick/remoteview.ts:982](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L982)

Updates an existing item in the view.

#### Parameters

##### id

`any`

The ID of the item to update.

##### item

`any`

The new item data.

#### Returns

`void`

#### Implementation of

[`IRemoteView`](../interfaces/IRemoteView.md).[`updateItem`](../interfaces/IRemoteView.md#updateitem)

***

### copyServerValues()

> `static` **copyServerValues**(`node`): `Record`\<`string`, `Record`\<`string`, `any`\>\>

Defined in: [src/slick/remoteview.ts:659](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L659)

Copies the values of a group of the server by the aggregate key, then the field, as the aggregators store them in the totals.

#### Parameters

##### node

[`AggregateGroup`](../interfaces/AggregateGroup.md)

The group of the server, or its root for the totals of all the rows.

#### Returns

`Record`\<`string`, `Record`\<`string`, `any`\>\>

The totals, or null when the group has no values.

***

### findServerGroup()

> `static` **findServerGroup**(`root`, `groupingKey`): [`AggregateGroup`](../interfaces/AggregateGroup.md)

Defined in: [src/slick/remoteview.ts:699](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L699)

Finds the group of the server for the grouping key of a group of a view, by its values from the outermost group, as
the server returns the groups by the fields of the groupings in the same order.

#### Parameters

##### root

[`AggregateGroup`](../interfaces/AggregateGroup.md)

The aggregates of a response.

##### groupingKey

`string`

The grouping key of the group.

#### Returns

[`AggregateGroup`](../interfaces/AggregateGroup.md)

The group of the server, or null when it has none.

***

### formatGroupValue()

> `static` **formatGroupValue**\<`TItem`\>(`groupingInfos`, `ctx`): `FormatterResult`

Defined in: [src/slick/remoteview.ts:2061](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2061)

Formats the value of a group for its row, by the format of its grouping when it has one.

#### Type Parameters

##### TItem

`TItem` = `any`

#### Parameters

##### groupingInfos

[`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

The groupings of the view.

##### ctx

`FormatterContext`\<`Group`\<`TItem`\>\>

The formatter context, whose item is the group.

#### Returns

`FormatterResult`

***

### getAggregatesToRequest()

> `static` **getAggregatesToRequest**(`aggregators`): [`AggregateBy`](../interfaces/AggregateBy.md)[]

Defined in: [src/slick/remoteview.ts:796](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L796)

Gets what to ask the server to calculate for some aggregators, which are the ones it can calculate.

#### Parameters

##### aggregators

[`IAggregator`](../interfaces/IAggregator.md)[]

The aggregators of the totals and the groups.

#### Returns

[`AggregateBy`](../interfaces/AggregateBy.md)[]

***

### getGroupByToRequest()

> `static` **getGroupByToRequest**(`groupingInfos`, `sortBy`): [`GroupBy`](../interfaces/GroupBy.md)[]

Defined in: [src/slick/remoteview.ts:776](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L776)

Gets the groups to ask the server for the groupings of a view, which can only be by the fields, so there are none when
one of the groupings is by a function.

#### Parameters

##### groupingInfos

[`GroupInfo`](../interfaces/GroupInfo.md)\<`any`\>[]

The groupings of the view.

##### sortBy

The sort expressions of the view, which the groups of a field that is sorted descending are in the order of.

`string` | `string`[]

#### Returns

[`GroupBy`](../interfaces/GroupBy.md)[]

***

### getRequestSort()

> `static` **getRequestSort**(`sortBy`, `groupingInfos`, `localSort?`): `string`[]

Defined in: [src/slick/remoteview.ts:737](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L737)

Gets the sort of a request, which has the fields the rows are grouped by first, so the rows of a group follow each other.
A field that is also sorted keeps its direction. It only counts for the groupings that are by a field, from the outermost.

#### Parameters

##### sortBy

The sort expressions of the view.

`string` | `string`[]

##### groupingInfos

[`GroupInfo`](../interfaces/GroupInfo.md)\<`any`\>[]

The groupings of the view.

##### localSort?

`boolean`

Whether the view sorts the rows itself, so the sort is not changed.

#### Returns

`string`[]

***

### groupKeyText()

> `static` **groupKeyText**(`value`): `string`

Defined in: [src/slick/remoteview.ts:671](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L671)

Makes the value of a group the same as the key of its group of the server, which are null and undefined for a missing one.

#### Parameters

##### value

`any`

#### Returns

`string`

***

### normalizeGroupingInfos()

> `static` **normalizeGroupingInfos**\<`TItem`\>(`groupingInfo`, `defaults?`): [`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

Defined in: [src/slick/remoteview.ts:858](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L858)

Gets the groupings of a view from what it is given, with the defaults of a grouping. The groupings in an array
are replaced with their copies that have the defaults, and the array itself is returned.

#### Type Parameters

##### TItem

`TItem` = `any`

#### Parameters

##### groupingInfo

Grouping information or array of grouping information.

[`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\> | [`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

##### defaults?

`Partial`\<[`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>\>

Defaults that replace those of `groupingInfoDefaults` for this view, e.g. the
`displayTotalsRow` of its options. A value a grouping sets itself still wins.

#### Returns

[`GroupInfo`](../interfaces/GroupInfo.md)\<`TItem`\>[]

***

### resolveLevelAndGroupingKey()

> `static` **resolveLevelAndGroupingKey**(`args`): `object`

Defined in: [src/slick/remoteview.ts:1238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L1238)

Gets the level and the grouping key of a group from the arguments of collapseGroup and expandGroup, which are either
its grouping key, or the values of the groups from the outermost one.

#### Parameters

##### args

`any`[]

The arguments.

#### Returns

`object`

##### groupingKey

> **groupingKey**: `string`

##### level

> **level**: `number`
