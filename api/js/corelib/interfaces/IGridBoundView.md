[@serenity-is/corelib](../README.md) / IGridBoundView

# Interface: IGridBoundView\<TItem\>

Defined in: [src/slick/iremoteview.ts:355](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L355)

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

Defined in: [src/slick/iremoteview.ts:164](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L164)

Callback invoked before making AJAX calls

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onAjaxCall`](IRemoteView.md#onajaxcall)

***

### onDataChanged

> `readonly` **onDataChanged**: `EventEmitter`\<[`ArgsRemoteView`](ArgsRemoteView.md)\>

Defined in: [src/slick/iremoteview.ts:166](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L166)

Event fired when the underlying data changes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onDataChanged`](IRemoteView.md#ondatachanged)

***

### onDataLoaded

> `readonly` **onDataLoaded**: `EventEmitter`\<[`ArgsRemoteView`](ArgsRemoteView.md)\>

Defined in: [src/slick/iremoteview.ts:168](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L168)

Event fired when data loading completes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onDataLoaded`](IRemoteView.md#ondataloaded)

***

### onDataLoading

> `readonly` **onDataLoading**: `EventEmitter`\<[`ArgsRemoteView`](ArgsRemoteView.md)\>

Defined in: [src/slick/iremoteview.ts:170](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L170)

Event fired when data loading begins

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onDataLoading`](IRemoteView.md#ondataloading)

***

### onGroupCollapsed?

> `readonly` `optional` **onGroupCollapsed**: `EventEmitter`\<[`ArgsGroupToggle`](ArgsGroupToggle.md)\>

Defined in: [src/slick/iremoteview.ts:172](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L172)

Event fired when a group is collapsed

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onGroupCollapsed`](IRemoteView.md#ongroupcollapsed)

***

### onGroupExpanded?

> `readonly` `optional` **onGroupExpanded**: `EventEmitter`\<[`ArgsGroupToggle`](ArgsGroupToggle.md)\>

Defined in: [src/slick/iremoteview.ts:174](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L174)

Event fired when a group is expanded

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onGroupExpanded`](IRemoteView.md#ongroupexpanded)

***

### onPagingInfoChanged

> `readonly` **onPagingInfoChanged**: `EventEmitter`\<[`ArgsPagingInfo`](ArgsPagingInfo.md)\>

Defined in: [src/slick/iremoteview.ts:176](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L176)

Event fired when paging information changes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onPagingInfoChanged`](IRemoteView.md#onpaginginfochanged)

***

### onProcessData

> **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Defined in: [src/slick/iremoteview.ts:178](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L178)

Callback invoked to process data received from the server

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onProcessData`](IRemoteView.md#onprocessdata)

***

### onRecalcRows

> `readonly` **onRecalcRows**: `EventEmitter`\<[`ArgsRecalcRows`](ArgsRecalcRows.md)\>

Defined in: [src/slick/iremoteview.ts:180](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L180)

Event fired when rows need to be recalculated

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRecalcRows`](IRemoteView.md#onrecalcrows)

***

### onRowCountChanged

> `readonly` **onRowCountChanged**: `EventEmitter`\<[`ArgsRowCountChanged`](ArgsRowCountChanged.md)\>

Defined in: [src/slick/iremoteview.ts:182](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L182)

Event fired when the row count changes

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRowCountChanged`](IRemoteView.md#onrowcountchanged)

***

### onRowsChanged?

> `readonly` `optional` **onRowsChanged**: `EventEmitter`\<\{ `rows`: `number`[]; \}\>

Defined in: [../sleekgrid/dist/index.d.ts:2762](https://github.com/serenity-is/serenity/blob/master/packages/sleekgrid/dist/index.d.ts#L2762)

Event fired when specific view rows change (values or metadata).
Payload is `{ rows }` with the list of affected view indices.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRowsChanged`](IRemoteView.md#onrowschanged)

***

### onRowsOrCountChanged?

> `readonly` `optional` **onRowsOrCountChanged**: `EventEmitter`\<[`ArgsRowsOrCountChanged`](ArgsRowsOrCountChanged.md)\>

Defined in: [src/slick/iremoteview.ts:184](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L184)

Event fired when rows or count change

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onRowsOrCountChanged`](IRemoteView.md#onrowsorcountchanged)

***

### onSubmit

> **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Defined in: [src/slick/iremoteview.ts:186](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L186)

Callback invoked before submitting a request, can cancel the operation

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`onSubmit`](IRemoteView.md#onsubmit)

***

### params

> **params**: `Record`\<`string`, `any`\>

Defined in: [src/slick/iremoteview.ts:188](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L188)

Additional parameters to send with service requests

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`params`](IRemoteView.md#params)

***

### seekToPage

> **seekToPage**: `number`

Defined in: [src/slick/iremoteview.ts:215](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L215)

The page number to seek to when loading data

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`seekToPage`](IRemoteView.md#seektopage)

***

### sortBy

> **sortBy**: `string`[]

Defined in: [src/slick/iremoteview.ts:275](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L275)

Sort expressions for the data

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`sortBy`](IRemoteView.md#sortby)

***

### url

> **url**: `string`

Defined in: [src/slick/iremoteview.ts:296](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L296)

The URL to fetch data from

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`url`](IRemoteView.md#url)

## Methods

### addData()?

> `optional` **addData**(`data`): `boolean`

Defined in: [src/slick/iremoteview.ts:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L14)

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

Defined in: [src/slick/iremoteview.ts:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L19)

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

Defined in: [src/slick/iremoteview.ts:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L24)

Begins a batch update operation. Multiple changes can be made without triggering refreshes.
Call endUpdate() to complete the batch and refresh the view.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`beginUpdate`](IRemoteView.md#beginupdate)

***

### bindToGrid()

> **bindToGrid**(`grid`): `void`

Defined in: [src/slick/iremoteview.ts:360](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L360)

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

Defined in: [src/slick/iremoteview.ts:29](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L29)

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

Defined in: [src/slick/iremoteview.ts:36](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L36)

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

Defined in: [src/slick/iremoteview.ts:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L41)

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

Defined in: [src/slick/iremoteview.ts:116](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L116)

Stops the view when it is no longer used, e.g. with the grid of it, so the rows it asked for before are ignored.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`destroy`](IRemoteView.md#destroy)

***

### endUpdate()

> **endUpdate**(): `void`

Defined in: [src/slick/iremoteview.ts:46](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L46)

Ends a batch update operation. If this is the outermost endUpdate call,
refreshes the view to reflect all changes made during the batch.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`endUpdate`](IRemoteView.md#endupdate)

***

### expandAllGroups()?

> `optional` **expandAllGroups**(`level?`): `void`

Defined in: [src/slick/iremoteview.ts:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L51)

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

Defined in: [src/slick/iremoteview.ts:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L58)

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

Defined in: [src/slick/iremoteview.ts:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L63)

Gets the current filter function.

#### Returns

[`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

The current filter function

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getFilter`](IRemoteView.md#getfilter)

***

### getFilteredItems()

> **getFilteredItems**(): `any`[]

Defined in: [src/slick/iremoteview.ts:69](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L69)

Gets the filtered items (after applying the current filter).

#### Returns

`any`[]

Array of filtered items

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getFilteredItems`](IRemoteView.md#getfiltereditems)

***

### getGrandTotals()

> **getGrandTotals**(): `IGroupTotals`

Defined in: [../sleekgrid/dist/index.d.ts:2710](https://github.com/serenity-is/serenity/blob/master/packages/sleekgrid/dist/index.d.ts#L2710)

Gets grand totals aggregated over the entire data set.

#### Returns

`IGroupTotals`

Grand totals object containing `sum`/`avg`/`min`/`max`, if any.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGrandTotals`](IRemoteView.md#getgrandtotals)

***

### getGrouping()?

> `optional` **getGrouping**(): [`GroupInfo`](GroupInfo.md)\<`TItem`\>[]

Defined in: [src/slick/iremoteview.ts:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L75)

Gets the current grouping configuration.

#### Returns

[`GroupInfo`](GroupInfo.md)\<`TItem`\>[]

Array of grouping information

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGrouping`](IRemoteView.md#getgrouping)

***

### getGroupItemMetadataProvider()?

> `optional` **getGroupItemMetadataProvider**(): `GroupItemMetadataProvider`

Defined in: [src/slick/iremoteview.ts:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L80)

Gets the group item metadata provider.

#### Returns

`GroupItemMetadataProvider`

The metadata provider

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGroupItemMetadataProvider`](IRemoteView.md#getgroupitemmetadataprovider)

***

### getGroups()?

> `optional` **getGroups**(): `Group`\<`TItem`\>[]

Defined in: [src/slick/iremoteview.ts:85](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L85)

Gets the current groups.

#### Returns

`Group`\<`TItem`\>[]

Array of groups

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getGroups`](IRemoteView.md#getgroups)

***

### getIdPropertyName()

> **getIdPropertyName**(): `string`

Defined in: [src/slick/iremoteview.ts:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L90)

Gets the name of the property used as the unique identifier for items.

#### Returns

`string`

The ID property name

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getIdPropertyName`](IRemoteView.md#getidpropertyname)

***

### getIdxById()

> **getIdxById**(`id`): `number`

Defined in: [src/slick/iremoteview.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L96)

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

Defined in: [../sleekgrid/dist/index.d.ts:2721](https://github.com/serenity-is/serenity/blob/master/packages/sleekgrid/dist/index.d.ts#L2721)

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

Defined in: [src/slick/iremoteview.ts:102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L102)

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

Defined in: [src/slick/iremoteview.ts:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L108)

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

Defined in: [../sleekgrid/dist/index.d.ts:2727](https://github.com/serenity-is/serenity/blob/master/packages/sleekgrid/dist/index.d.ts#L2727)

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

Defined in: [src/slick/iremoteview.ts:112](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L112)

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

Defined in: [src/slick/iremoteview.ts:121](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L121)

Gets all items in the view.

#### Returns

`TItem`[]

Array of all items

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getItems`](IRemoteView.md#getitems)

***

### getLength()

> **getLength**(): `number`

Defined in: [../sleekgrid/dist/index.d.ts:2715](https://github.com/serenity-is/serenity/blob/master/packages/sleekgrid/dist/index.d.ts#L2715)

Gets the total number of rows currently in the view (including group headers/totals).

#### Returns

`number`

Row count.

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getLength`](IRemoteView.md#getlength)

***

### getLocalSort()?

> `optional` **getLocalSort**(): `boolean`

Defined in: [src/slick/iremoteview.ts:126](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L126)

Gets whether local sorting is enabled.

#### Returns

`boolean`

true if local sorting is enabled

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getLocalSort`](IRemoteView.md#getlocalsort)

***

### getPagingInfo()

> **getPagingInfo**(): [`PagingInfo`](PagingInfo.md)

Defined in: [src/slick/iremoteview.ts:131](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L131)

Gets the current paging information.

#### Returns

[`PagingInfo`](PagingInfo.md)

Object containing paging state information

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getPagingInfo`](IRemoteView.md#getpaginginfo)

***

### getPagingInfoText()?

> `optional` **getPagingInfoText**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Defined in: [src/slick/iremoteview.ts:139](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L139)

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

Defined in: [src/slick/iremoteview.ts:145](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L145)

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

Defined in: [src/slick/iremoteview.ts:151](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L151)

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

Defined in: [src/slick/iremoteview.ts:156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L156)

Gets all rows in the view (including group rows and totals rows).

#### Returns

(`Group`\<`any`\> \| `GroupTotals`\<`any`\> \| `TItem`)[]

Array of all rows

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`getRows`](IRemoteView.md#getrows)

***

### getRowStripe()?

> `optional` **getRowStripe**(`row`): `"odd"` \| `"even"`

Defined in: [../sleekgrid/dist/index.d.ts:2735](https://github.com/serenity-is/serenity/blob/master/packages/sleekgrid/dist/index.d.ts#L2735)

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

Defined in: [src/slick/iremoteview.ts:162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L162)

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

Defined in: [src/slick/iremoteview.ts:193](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L193)

Loads data from the server using the configured URL and parameters.

#### Returns

`boolean`

false if the operation was cancelled or no URL is configured

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`populate`](IRemoteView.md#populate)

***

### populateLock()

> **populateLock**(): `void`

Defined in: [src/slick/iremoteview.ts:198](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L198)

Locks population to prevent automatic data loading.
Use this when you want to make multiple changes without triggering loads.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`populateLock`](IRemoteView.md#populatelock)

***

### populateUnlock()

> **populateUnlock**(`skipPending?`): `void`

Defined in: [src/slick/iremoteview.ts:203](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L203)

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

Defined in: [src/slick/iremoteview.ts:209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L209)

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

Defined in: [src/slick/iremoteview.ts:213](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L213)

Re-sorts the items using the current sort settings.

#### Returns

`void`

#### Inherited from

[`IRemoteView`](IRemoteView.md).[`reSort`](IRemoteView.md#resort)

***

### setFilter()

> **setFilter**(`filterFn`): `void`

Defined in: [src/slick/iremoteview.ts:220](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L220)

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

Defined in: [src/slick/iremoteview.ts:225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L225)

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

Defined in: [src/slick/iremoteview.ts:230](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L230)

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

Defined in: [src/slick/iremoteview.ts:241](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L241)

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

Defined in: [src/slick/iremoteview.ts:236](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L236)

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

Defined in: [src/slick/iremoteview.ts:246](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L246)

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

Defined in: [src/slick/iremoteview.ts:251](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L251)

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

Defined in: [src/slick/iremoteview.ts:256](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L256)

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

Defined in: [src/slick/iremoteview.ts:262](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L262)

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

Defined in: [src/slick/iremoteview.ts:267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L267)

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

Defined in: [src/slick/iremoteview.ts:273](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L273)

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

Defined in: [src/slick/iremoteview.ts:281](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L281)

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

Defined in: [src/slick/iremoteview.ts:288](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L288)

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

Defined in: [src/slick/iremoteview.ts:294](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L294)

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
