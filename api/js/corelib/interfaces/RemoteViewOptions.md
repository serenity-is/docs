[@serenity-is/corelib](../README.md) / RemoteViewOptions

# Interface: RemoteViewOptions\<TItem\>

Defined in: [src/slick/remoteview.ts:2087](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2087)

Options for configuring a RemoteView instance

## Type Parameters

### TItem

`TItem` = `any`

## Properties

### autoLoad?

> `optional` **autoLoad**: `boolean`

Defined in: [src/slick/remoteview.ts:2089](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2089)

Automatically load data (call populate) on initialization

***

### contentType?

> `optional` **contentType**: `string`

Defined in: [src/slick/remoteview.ts:2091](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2091)

HTTP content type for service requests

***

### dataType?

> `optional` **dataType**: `string`

Defined in: [src/slick/remoteview.ts:2093](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2093)

Expected data type of the service response

***

### displayTotalsRow?

> `optional` **displayTotalsRow**: `boolean` \| `"groupheader"`

Defined in: [src/slick/remoteview.ts:2138](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2138)

Where the totals of a group, e.g. the aggregates of the summary columns, are shown by default:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). It is the default of the grouping levels that don't set it, which a grid can override
in its `getViewOptions`, like the other options of the view. When it is not set, the
`groupingInfoDefaults` of `RemoteView` apply, which is `true`, i.e. a row of their own.

***

### errormsg?

> `optional` **errormsg**: `string`

Defined in: [src/slick/remoteview.ts:2095](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2095)

Error message to display when requests fail

***

### filter?

> `optional` **filter**: [`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2097](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2097)

Filter criteria or function to apply to the data

***

### getItemMetadata()?

> `optional` **getItemMetadata**: (`item`, `row`) => `ItemMetadata`\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2099](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2099)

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

Defined in: [src/slick/remoteview.ts:2101](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2101)

Provider for group item metadata in grouped views

***

### idField?

> `optional` **idField**: `string`

Defined in: [src/slick/remoteview.ts:2111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2111)

Name of the field containing unique item identifiers

***

### indentDataRows?

> `optional` **indentDataRows**: `boolean`

Defined in: [src/slick/remoteview.ts:2109](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2109)

Whether the first cell of the data rows inside a group is indented according to the grouping
level, so that the data rows of nested groups line up under their group rows, which is also
an option of `GroupItemMetadataProvider` (see `indentDataRows`). It is passed to the provider a
view creates for itself; when not set, the provider defaults are used, which is `true`. Data
rows are at the leaf level, so two levels of grouping indent them by two steps.

***

### indeterminatePaging?

> `optional` **indeterminatePaging**: `boolean`

Defined in: [src/slick/remoteview.ts:2143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2143)

Whether to page without the total number of the rows, by asking the server whether there are more rows after the page,
which is faster for large tables. Default is false.

***

### localSort?

> `optional` **localSort**: `boolean`

Defined in: [src/slick/remoteview.ts:2113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2113)

Whether to perform sorting locally instead of server-side

***

### method?

> `optional` **method**: `string`

Defined in: [src/slick/remoteview.ts:2115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2115)

HTTP method to use for service requests

***

### onAjaxCall?

> `optional` **onAjaxCall**: [`RemoteViewAjaxCallback`](../type-aliases/RemoteViewAjaxCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2117](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2117)

Callback function invoked before AJAX calls are made

***

### onProcessData?

> `optional` **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2119](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2119)

Callback function to process data received from the server

***

### onSubmit?

> `optional` **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Defined in: [src/slick/remoteview.ts:2121](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2121)

Callback function invoked before submitting service requests

***

### params?

> `optional` **params**: `Record`\<`string`, `object`\>

Defined in: [src/slick/remoteview.ts:2123](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2123)

Additional parameters to include in service requests

***

### rowsPerPage?

> `optional` **rowsPerPage**: `number`

Defined in: [src/slick/remoteview.ts:2125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2125)

Number of rows to display per page (0 for no paging)

***

### seekToPage?

> `optional` **seekToPage**: `number`

Defined in: [src/slick/remoteview.ts:2145](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2145)

Initial page number to seek to on first load

***

### serverAggregates?

> `optional` **serverAggregates**: `boolean`

Defined in: [src/slick/remoteview.ts:2130](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2130)

Whether to ask the server for the aggregates of the summary options, calculated from all the rows the request
matches and not only from the current page, which only a server that supports them returns. Default is false.

***

### sortBy?

> `optional` **sortBy**: `string` \| `string`[]

Defined in: [src/slick/remoteview.ts:2147](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2147)

Initial sort criteria for the data

***

### url?

> `optional` **url**: `string`

Defined in: [src/slick/remoteview.ts:2149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L2149)

URL of the service endpoint for data requests
