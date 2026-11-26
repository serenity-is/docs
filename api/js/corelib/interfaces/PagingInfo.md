[@serenity-is/corelib](../README.md) / PagingInfo

# Interface: PagingInfo

Defined in: [src/slick/iremoteview.ts:314](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L314)

## Properties

### actualRowsPerPage

> **actualRowsPerPage**: `number`

Defined in: [src/slick/iremoteview.ts:327](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L327)

Number of rows actually used by the server for the current page. May differ from
[rowsPerPage](#rowsperpage) when the server applies a maximum or default page size.

***

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)\<`any`\>

Defined in: [src/slick/iremoteview.ts:316](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L316)

Reference to the RemoteView instance

***

### error

> **error**: `string`

Defined in: [src/slick/iremoteview.ts:318](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L318)

Current error message, if any

***

### hasMore?

> `optional` **hasMore**: `boolean`

Defined in: [src/slick/iremoteview.ts:336](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L336)

Whether there are more rows after the current page, for a view that is [indeterminate](#indeterminate).

***

### indeterminate?

> `optional` **indeterminate**: `boolean`

Defined in: [src/slick/iremoteview.ts:334](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L334)

Whether the view pages without knowing the total number of the rows, so only whether there are more after the page.

***

### loading

> **loading**: `boolean`

Defined in: [src/slick/iremoteview.ts:320](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L320)

Whether data is currently being loaded

***

### page

> **page**: `number`

Defined in: [src/slick/iremoteview.ts:322](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L322)

Current page number (1-based)

***

### pagingMode?

> `optional` **pagingMode**: `"rows"` \| `"pages"`

Defined in: [src/slick/iremoteview.ts:343](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L343)

Whether the view shows a page of the rows, or a range of them, e.g. the rows it has loaded, or the
ones in the viewport of the grid. A range view has no pages, so a pager shows no page navigation
for it. It is set even before there are any rows, so that a pager knows its layout from the start.
Default is `"pages"`.

***

### rowRange?

> `optional` **rowRange**: [`PagingRowRange`](PagingRowRange.md)

Defined in: [src/slick/iremoteview.ts:347](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L347)

The rows a pager tells of when [pagingMode](#pagingmode) is `"rows"`. It is not set when there are none yet.

***

### rowsPerPage

> **rowsPerPage**: `number`

Defined in: [src/slick/iremoteview.ts:324](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L324)

Number of rows requested per page

***

### totalCount

> **totalCount**: `number`

Defined in: [src/slick/iremoteview.ts:332](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L332)

Total number of items available, or the number of the rows known so far when the view is [indeterminate](#indeterminate), which
is more than the rows up to the current page only when there are more.
