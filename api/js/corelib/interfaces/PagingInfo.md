[@serenity-is/corelib](../README.md) / PagingInfo

# Interface: PagingInfo

Defined in: [src/slick/iremoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts)

## Properties

### actualRowsPerPage

> **actualRowsPerPage**: `number`

Number of rows actually used by the server for the current page. May differ from
[rowsPerPage](#rowsperpage) when the server applies a maximum or default page size.

***

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)\<`any`\>

Reference to the RemoteView instance

***

### error

> **error**: `string`

Current error message, if any

***

### hasMore?

> `optional` **hasMore**: `boolean`

Whether there are more rows after the current page, for a view that is [indeterminate](#indeterminate).

***

### indeterminate?

> `optional` **indeterminate**: `boolean`

Whether the view pages without knowing the total number of the rows, so only whether there are more after the page.

***

### loading

> **loading**: `boolean`

Whether data is currently being loaded

***

### page

> **page**: `number`

Current page number (1-based)

***

### pagingMode?

> `optional` **pagingMode**: `"rows"` \| `"pages"`

Whether the view shows a page of the rows, or a range of them, e.g. the rows it has loaded, or the
ones in the viewport of the grid. A range view has no pages, so a pager shows no page navigation
for it. It is set even before there are any rows, so that a pager knows its layout from the start.
Default is `"pages"`.

***

### rowRange?

> `optional` **rowRange**: [`PagingRowRange`](PagingRowRange.md)

The rows a pager tells of when [pagingMode](#pagingmode) is `"rows"`. It is not set when there are none yet.

***

### rowsPerPage

> **rowsPerPage**: `number`

Number of rows requested per page

***

### totalCount

> **totalCount**: `number`

Total number of items available, or the number of the rows known so far when the view is [indeterminate](#indeterminate), which
is more than the rows up to the current page only when there are more.
