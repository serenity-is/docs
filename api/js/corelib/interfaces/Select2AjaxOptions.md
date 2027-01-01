[@serenity-is/corelib](../README.md) / Select2AjaxOptions

# Interface: Select2AjaxOptions

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

Options for ajax-based Select2 queries.

## Extends

- `RequestInit`

## Properties

### data()?

> `optional` **data**: (`term`, `page`, `context`) => `any`

Callback that builds the request data.

#### Parameters

##### term

`string`

##### page

`number`

##### context

`any`

#### Returns

`any`

***

### headers?

> `optional` **headers**: `Record`\<`string`, `string`\>

Request headers.

#### Overrides

`RequestInit.headers`

***

### params?

> `optional` **params**: `any`

Additional request parameters.

***

### quietMillis?

> `optional` **quietMillis**: `number`

Delay in milliseconds before the ajax request.

***

### results()?

> `optional` **results**: (`response`, `page`, `query`) => [`Select2Result`](Select2Result.md)

Callback that processes the response.

#### Parameters

##### response

`any`

##### page

`number`

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

[`Select2Result`](Select2Result.md)

***

### url?

> `optional` **url**: `string` \| (`term`, `page`, `context`) => `string`

The URL or a function returning it.

## Methods

### onError()?

> `optional` **onError**(`response`, `info?`): `boolean` \| `void`

Callback invoked when the ajax request fails.

#### Parameters

##### response

`any`

The error response payload.

##### info?

`any`

Additional error info.

#### Returns

`boolean` \| `void`

***

### onSuccess()?

> `optional` **onSuccess**(`response`): `void`

Callback invoked when the ajax request succeeds.

#### Parameters

##### response

`any`

The success response payload.

#### Returns

`void`
