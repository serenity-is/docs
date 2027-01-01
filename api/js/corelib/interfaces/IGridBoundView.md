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

## Methods

### bindToGrid()

> **bindToGrid**(`grid`): `void`

Binds the view to a grid, so it loads its rows as the grid is scrolled.

#### Parameters

##### grid

`ISleekGrid`

The grid that shows the rows of the view.

#### Returns

`void`

## Inherited Members

From [`IRemoteView`](IRemoteView.md): [`addData`](IRemoteView.md#adddata), [`addItem`](IRemoteView.md#additem), [`beginUpdate`](IRemoteView.md#beginupdate), [`collapseAllGroups`](IRemoteView.md#collapseallgroups), [`collapseGroup`](IRemoteView.md#collapsegroup), [`deleteItem`](IRemoteView.md#deleteitem), [`destroy`](IRemoteView.md#destroy), [`endUpdate`](IRemoteView.md#endupdate), [`expandAllGroups`](IRemoteView.md#expandallgroups), [`expandGroup`](IRemoteView.md#expandgroup), [`getFilter`](IRemoteView.md#getfilter), [`getFilteredItems`](IRemoteView.md#getfiltereditems), [`getGrandTotals`](IRemoteView.md#getgrandtotals), [`getGrouping`](IRemoteView.md#getgrouping), [`getGroupItemMetadataProvider`](IRemoteView.md#getgroupitemmetadataprovider), [`getGroups`](IRemoteView.md#getgroups), [`getIdPropertyName`](IRemoteView.md#getidpropertyname), [`getIdxById`](IRemoteView.md#getidxbyid), [`getItem`](IRemoteView.md#getitem), [`getItemById`](IRemoteView.md#getitembyid), [`getItemByIdx`](IRemoteView.md#getitembyidx), [`getItemMetadata`](IRemoteView.md#getitemmetadata), [`getItemMetadataCallback`](IRemoteView.md#getitemmetadatacallback), [`getItems`](IRemoteView.md#getitems), [`getLength`](IRemoteView.md#getlength), [`getLocalSort`](IRemoteView.md#getlocalsort), [`getPagingInfo`](IRemoteView.md#getpaginginfo), [`getPagingInfoText`](IRemoteView.md#getpaginginfotext), [`getRowById`](IRemoteView.md#getrowbyid), [`getRowByItem`](IRemoteView.md#getrowbyitem), [`getRows`](IRemoteView.md#getrows), [`getRowStripe`](IRemoteView.md#getrowstripe), [`insertItem`](IRemoteView.md#insertitem), [`onAjaxCall`](IRemoteView.md#onajaxcall), [`onDataChanged`](IRemoteView.md#ondatachanged), [`onDataLoaded`](IRemoteView.md#ondataloaded), [`onDataLoading`](IRemoteView.md#ondataloading), [`onGroupCollapsed`](IRemoteView.md#ongroupcollapsed), [`onGroupExpanded`](IRemoteView.md#ongroupexpanded), [`onPagingInfoChanged`](IRemoteView.md#onpaginginfochanged), [`onProcessData`](IRemoteView.md#onprocessdata), [`onRecalcRows`](IRemoteView.md#onrecalcrows), [`onRowCountChanged`](IRemoteView.md#onrowcountchanged), [`onRowsChanged`](IRemoteView.md#onrowschanged), [`onRowsOrCountChanged`](IRemoteView.md#onrowsorcountchanged), [`onSubmit`](IRemoteView.md#onsubmit), [`params`](IRemoteView.md#params), [`populate`](IRemoteView.md#populate), [`populateLock`](IRemoteView.md#populatelock), [`populateUnlock`](IRemoteView.md#populateunlock), [`refresh`](IRemoteView.md#refresh), [`reSort`](IRemoteView.md#resort), [`seekToPage`](IRemoteView.md#seektopage), [`setFilter`](IRemoteView.md#setfilter), [`setGrouping`](IRemoteView.md#setgrouping), [`setGroupItemMetadataProvider`](IRemoteView.md#setgroupitemmetadataprovider), [`setItemMetadataCallback`](IRemoteView.md#setitemmetadatacallback), [`setItems`](IRemoteView.md#setitems), [`setLocalSort`](IRemoteView.md#setlocalsort), [`setPagingOptions`](IRemoteView.md#setpagingoptions), [`setSummaryOptions`](IRemoteView.md#setsummaryoptions), [`sort`](IRemoteView.md#sort), [`sortBy`](IRemoteView.md#sortby), [`sortedAddItem`](IRemoteView.md#sortedadditem), [`sortedUpdateItem`](IRemoteView.md#sortedupdateitem), [`syncGridCellCssStyles`](IRemoteView.md#syncgridcellcssstyles), [`syncGridSelection`](IRemoteView.md#syncgridselection), [`updateItem`](IRemoteView.md#updateitem), [`url`](IRemoteView.md#url)
