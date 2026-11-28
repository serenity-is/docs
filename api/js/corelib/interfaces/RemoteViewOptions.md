[@serenity-is/corelib](../README.md) / RemoteViewOptions

# Interface: RemoteViewOptions\<TItem\>

Defined in: [src/slick/remoteview.ts:2017](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2017)

Options for configuring a RemoteView instance

## Type Parameters

### TItem

`TItem` = `any`

## Properties

### autoLoad?

> `optional` **autoLoad**: `boolean`

Defined in: [src/slick/remoteview.ts:2019](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2019)

Automatically load data (call populate) on initialization

***

### contentType?

> `optional` **contentType**: `string`

Defined in: [src/slick/remoteview.ts:2021](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2021)

HTTP content type for service requests

***

### dataType?

> `optional` **dataType**: `string`

Defined in: [src/slick/remoteview.ts:2023](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2023)

Expected data type of the service response

***

### displayTotalsRow?

> `optional` **displayTotalsRow**: `boolean` \| `"groupheader"`

Defined in: [src/slick/remoteview.ts:2068](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2068)

Where the totals of a group, e.g. the aggregates of the summary columns, are shown by default:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). It is the default of the grouping levels that don't set it, which a grid can override
in its `getViewOptions`, like the other options of the view. When it is not set, the
`groupingInfoDefaults` of `RemoteView` apply, which is `true`, i.e. a row of their own.

***

### errormsg?

> `optional` **errormsg**: `string`

Defined in: [src/slick/remoteview.ts:2025](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2025)

Error message to display when requests fail

***

### filter?

> `optional` **filter**: [`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2027](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2027)

Filter criteria or function to apply to the data

***

### getItemMetadata()?

> `optional` **getItemMetadata**: (`item`, `row`) => `ItemMetadata`\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2029](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2029)

Callback function to get metadata for individual items

#### Parameters

##### item

`TItem`

##### row

`number`

#### Returns

`ItemMetadata`\<`TItem`\>

***

### groupItemMetadataProvider?

> `optional` **groupItemMetadataProvider**: `GroupItemMetadataProvider`

Defined in: [src/slick/remoteview.ts:2031](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2031)

Provider for group item metadata in grouped views

***

### idField?

> `optional` **idField**: `string`

Defined in: [src/slick/remoteview.ts:2041](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2041)

Name of the field containing unique item identifiers

***

### indentDataRows?

> `optional` **indentDataRows**: `boolean`

Defined in: [src/slick/remoteview.ts:2039](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2039)

Whether the first cell of the data rows inside a group is indented according to the grouping
level, so that the data rows of nested groups line up under their group rows, which is also
an option of `GroupItemMetadataProvider` (see `indentDataRows`). It is passed to the provider a
view creates for itself; when not set, the provider defaults are used, which is `true`. Data
rows are at the leaf level, so two levels of grouping indent them by two steps.

***

### indeterminatePaging?

> `optional` **indeterminatePaging**: `boolean`

Defined in: [src/slick/remoteview.ts:2073](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2073)

Whether to page without the total number of the rows, by asking the server whether there are more rows after the page,
which is faster for large tables. Default is false.

***

### localSort?

> `optional` **localSort**: `boolean`

Defined in: [src/slick/remoteview.ts:2043](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2043)

Whether to perform sorting locally instead of server-side

***

### method?

> `optional` **method**: `string`

Defined in: [src/slick/remoteview.ts:2045](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2045)

HTTP method to use for service requests

***

### onAjaxCall?

> `optional` **onAjaxCall**: [`RemoteViewAjaxCallback`](../type-aliases/RemoteViewAjaxCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2047](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2047)

Callback function invoked before AJAX calls are made

***

### onProcessData?

> `optional` **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2049](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2049)

Callback function to process data received from the server

***

### onSubmit?

> `optional` **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2051](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2051)

Callback function invoked before submitting service requests

***

### params?

> `optional` **params**: `Record`\<`string`, `object`\>

Defined in: [src/slick/remoteview.ts:2053](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2053)

Additional parameters to include in service requests

***

### rowsPerPage?

> `optional` **rowsPerPage**: `number`

Defined in: [src/slick/remoteview.ts:2055](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2055)

Number of rows to display per page (0 for no paging)

***

### seekToPage?

> `optional` **seekToPage**: `number`

Defined in: [src/slick/remoteview.ts:2075](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2075)

Initial page number to seek to on first load

***

### serverAggregates?

> `optional` **serverAggregates**: `boolean`

Defined in: [src/slick/remoteview.ts:2060](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2060)

Whether to ask the server for the aggregates of the summary options, calculated from all the rows the request
matches and not only from the current page, which only a server that supports them returns. Default is false.

***

### sortBy?

> `optional` **sortBy**: `string` \| `string`[]

Defined in: [src/slick/remoteview.ts:2077](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2077)

Initial sort criteria for the data

***

### url?

> `optional` **url**: `string`

Defined in: [src/slick/remoteview.ts:2079](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2079)

URL of the service endpoint for data requests
