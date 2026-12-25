[@serenity-is/corelib](../README.md) / PagingInfo

# Interface: PagingInfo

Defined in: [src/slick/iremoteview.ts:315](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L315)

## Properties

### actualRowsPerPage

> **actualRowsPerPage**: `number`

Defined in: [src/slick/iremoteview.ts:328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L328)

Number of rows actually used by the server for the current page. May differ from
[rowsPerPage](#rowsperpage) when the server applies a maximum or default page size.

***

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)\<`any`\>

Defined in: [src/slick/iremoteview.ts:317](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L317)

Reference to the RemoteView instance

***

### error

> **error**: `string`

Defined in: [src/slick/iremoteview.ts:319](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L319)

Current error message, if any

***

### hasMore?

> `optional` **hasMore**: `boolean`

Defined in: [src/slick/iremoteview.ts:337](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L337)

Whether there are more rows after the current page, for a view that is [indeterminate](#indeterminate).

***

### indeterminate?

> `optional` **indeterminate**: `boolean`

Defined in: [src/slick/iremoteview.ts:335](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L335)

Whether the view pages without knowing the total number of the rows, so only whether there are more after the page.

***

### loading

> **loading**: `boolean`

Defined in: [src/slick/iremoteview.ts:321](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L321)

Whether data is currently being loaded

***

### page

> **page**: `number`

Defined in: [src/slick/iremoteview.ts:323](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L323)

Current page number (1-based)

***

### pagingMode?

> `optional` **pagingMode**: `"rows"` \| `"pages"`

Defined in: [src/slick/iremoteview.ts:344](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L344)

Whether the view shows a page of the rows, or a range of them, e.g. the rows it has loaded, or the
ones in the viewport of the grid. A range view has no pages, so a pager shows no page navigation
for it. It is set even before there are any rows, so that a pager knows its layout from the start.
Default is `"pages"`.

***

### rowRange?

> `optional` **rowRange**: [`PagingRowRange`](PagingRowRange.md)

Defined in: [src/slick/iremoteview.ts:348](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L348)

The rows a pager tells of when [pagingMode](#pagingmode) is `"rows"`. It is not set when there are none yet.

***

### rowsPerPage

> **rowsPerPage**: `number`

Defined in: [src/slick/iremoteview.ts:325](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L325)

Number of rows requested per page

***

### totalCount

> **totalCount**: `number`

Defined in: [src/slick/iremoteview.ts:333](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L333)

Total number of items available, or the number of the rows known so far when the view is [indeterminate](#indeterminate), which
is more than the rows up to the current page only when there are more.
