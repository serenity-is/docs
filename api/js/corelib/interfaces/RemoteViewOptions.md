[@serenity-is/corelib](../README.md) / RemoteViewOptions

# Interface: RemoteViewOptions\<TItem\>

Defined in: [src/slick/remoteview.ts:2051](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2051)

Options for configuring a RemoteView instance

## Type Parameters

### TItem

`TItem` = `any`

## Properties

### autoLoad?

> `optional` **autoLoad**: `boolean`

Defined in: [src/slick/remoteview.ts:2053](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2053)

Automatically load data (call populate) on initialization

***

### contentType?

> `optional` **contentType**: `string`

Defined in: [src/slick/remoteview.ts:2055](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2055)

HTTP content type for service requests

***

### dataType?

> `optional` **dataType**: `string`

Defined in: [src/slick/remoteview.ts:2057](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2057)

Expected data type of the service response

***

### displayTotalsRow?

> `optional` **displayTotalsRow**: `boolean` \| `"groupheader"`

Defined in: [src/slick/remoteview.ts:2102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2102)

Where the totals of a group, e.g. the aggregates of the summary columns, are shown by default:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). It is the default of the grouping levels that don't set it, which a grid can override
in its `getViewOptions`, like the other options of the view. When it is not set, the
`groupingInfoDefaults` of `RemoteView` apply, which is `true`, i.e. a row of their own.

***

### errormsg?

> `optional` **errormsg**: `string`

Defined in: [src/slick/remoteview.ts:2059](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2059)

Error message to display when requests fail

***

### filter?

> `optional` **filter**: [`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2061](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2061)

Filter criteria or function to apply to the data

***

### getItemMetadata()?

> `optional` **getItemMetadata**: (`item`, `row`) => `ItemMetadata`\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2063](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2063)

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

Defined in: [src/slick/remoteview.ts:2065](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2065)

Provider for group item metadata in grouped views

***

### idField?

> `optional` **idField**: `string`

Defined in: [src/slick/remoteview.ts:2075](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2075)

Name of the field containing unique item identifiers

***

### indentDataRows?

> `optional` **indentDataRows**: `boolean`

Defined in: [src/slick/remoteview.ts:2073](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2073)

Whether the first cell of the data rows inside a group is indented according to the grouping
level, so that the data rows of nested groups line up under their group rows, which is also
an option of `GroupItemMetadataProvider` (see `indentDataRows`). It is passed to the provider a
view creates for itself; when not set, the provider defaults are used, which is `true`. Data
rows are at the leaf level, so two levels of grouping indent them by two steps.

***

### indeterminatePaging?

> `optional` **indeterminatePaging**: `boolean`

Defined in: [src/slick/remoteview.ts:2107](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2107)

Whether to page without the total number of the rows, by asking the server whether there are more rows after the page,
which is faster for large tables. Default is false.

***

### localSort?

> `optional` **localSort**: `boolean`

Defined in: [src/slick/remoteview.ts:2077](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2077)

Whether to perform sorting locally instead of server-side

***

### method?

> `optional` **method**: `string`

Defined in: [src/slick/remoteview.ts:2079](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2079)

HTTP method to use for service requests

***

### onAjaxCall?

> `optional` **onAjaxCall**: [`RemoteViewAjaxCallback`](../type-aliases/RemoteViewAjaxCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2081](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2081)

Callback function invoked before AJAX calls are made

***

### onProcessData?

> `optional` **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2083](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2083)

Callback function to process data received from the server

***

### onSubmit?

> `optional` **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2085](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2085)

Callback function invoked before submitting service requests

***

### params?

> `optional` **params**: `Record`\<`string`, `object`\>

Defined in: [src/slick/remoteview.ts:2087](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2087)

Additional parameters to include in service requests

***

### rowsPerPage?

> `optional` **rowsPerPage**: `number`

Defined in: [src/slick/remoteview.ts:2089](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2089)

Number of rows to display per page (0 for no paging)

***

### seekToPage?

> `optional` **seekToPage**: `number`

Defined in: [src/slick/remoteview.ts:2109](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2109)

Initial page number to seek to on first load

***

### serverAggregates?

> `optional` **serverAggregates**: `boolean`

Defined in: [src/slick/remoteview.ts:2094](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2094)

Whether to ask the server for the aggregates of the summary options, calculated from all the rows the request
matches and not only from the current page, which only a server that supports them returns. Default is false.

***

### sortBy?

> `optional` **sortBy**: `string` \| `string`[]

Defined in: [src/slick/remoteview.ts:2111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2111)

Initial sort criteria for the data

***

### url?

> `optional` **url**: `string`

Defined in: [src/slick/remoteview.ts:2113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2113)

URL of the service endpoint for data requests
