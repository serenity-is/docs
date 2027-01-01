[@serenity-is/corelib](../README.md) / RemoteViewOptions

# Interface: RemoteViewOptions\<TItem\>

Defined in: [src/slick/remoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts)

Options for configuring a RemoteView instance

## Type Parameters

### TItem

`TItem` = `any`

## Properties

### autoLoad?

> `optional` **autoLoad**: `boolean`

Automatically load data (call populate) on initialization

***

### contentType?

> `optional` **contentType**: `string`

HTTP content type for service requests

***

### dataType?

> `optional` **dataType**: `string`

Expected data type of the service response

***

### displayTotalsRow?

> `optional` **displayTotalsRow**: `boolean` \| `"groupheader"`

Where the totals of a group, e.g. the aggregates of the summary columns, are shown by default:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). It is the default of the grouping levels that don't set it, which a grid can override
in its `getViewOptions`, like the other options of the view. When it is not set, the
`groupingInfoDefaults` of `RemoteView` apply, which is `true`, i.e. a row of their own.

***

### errormsg?

> `optional` **errormsg**: `string`

Error message to display when requests fail

***

### filter?

> `optional` **filter**: [`RemoteViewFilter`](../type-aliases/RemoteViewFilter.md)\<`TItem`\>

Filter criteria or function to apply to the data

***

### getItemMetadata()?

> `optional` **getItemMetadata**: (`item`, `row`) => `ItemMetadata`\<`TItem`\>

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

Provider for group item metadata in grouped views

***

### idField?

> `optional` **idField**: `string`

Name of the field containing unique item identifiers

***

### indentDataRows?

> `optional` **indentDataRows**: `boolean`

Whether the first cell of the data rows inside a group is indented according to the grouping
level, so that the data rows of nested groups line up under their group rows, which is also
an option of `GroupItemMetadataProvider` (see `indentDataRows`). It is passed to the provider a
view creates for itself; when not set, the provider defaults are used, which is `true`. Data
rows are at the leaf level, so two levels of grouping indent them by two steps.

***

### indeterminatePaging?

> `optional` **indeterminatePaging**: `boolean`

Whether to page without the total number of the rows, by asking the server whether there are more rows after the page,
which is faster for large tables. Default is false.

***

### localSort?

> `optional` **localSort**: `boolean`

Whether to perform sorting locally instead of server-side

***

### method?

> `optional` **method**: `string`

HTTP method to use for service requests

***

### onAjaxCall?

> `optional` **onAjaxCall**: [`RemoteViewAjaxCallback`](../type-aliases/RemoteViewAjaxCallback.md)\<`TItem`\>

Callback function invoked before AJAX calls are made

***

### onProcessData?

> `optional` **onProcessData**: [`RemoteViewProcessCallback`](../type-aliases/RemoteViewProcessCallback.md)\<`TItem`\>

Callback function to process data received from the server

***

### onSubmit?

> `optional` **onSubmit**: [`CancellableViewCallback`](../type-aliases/CancellableViewCallback.md)\<`TItem`\>

Callback function invoked before submitting service requests

***

### params?

> `optional` **params**: `Record`\<`string`, `object`\>

Additional parameters to include in service requests

***

### rowsPerPage?

> `optional` **rowsPerPage**: `number`

Number of rows to display per page (0 for no paging)

***

### seekToPage?

> `optional` **seekToPage**: `number`

Initial page number to seek to on first load

***

### serverAggregates?

> `optional` **serverAggregates**: `boolean`

Whether to ask the server for the aggregates of the summary options, calculated from all the rows the request
matches and not only from the current page, which only a server that supports them returns. Default is false.

***

### sortBy?

> `optional` **sortBy**: `string` \| `string`[]

Initial sort criteria for the data

***

### url?

> `optional` **url**: `string`

URL of the service endpoint for data requests
