[@serenity-is/corelib](../README.md) / Select2AjaxOptions

# Interface: Select2AjaxOptions

Defined in: [src/ui/editors/select2.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L92)

Options for ajax-based Select2 queries.

## Extends

- `RequestInit`

## Properties

### data()?

> `optional` **data**: (`term`, `page`, `context`) => `any`

Defined in: [src/ui/editors/select2.tsx:100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L100)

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

Defined in: [src/ui/editors/select2.tsx:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L94)

Request headers.

#### Overrides

`RequestInit.headers`

***

### params?

> `optional` **params**: `any`

Defined in: [src/ui/editors/select2.tsx:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L104)

Additional request parameters.

***

### quietMillis?

> `optional` **quietMillis**: `number`

Defined in: [src/ui/editors/select2.tsx:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L98)

Delay in milliseconds before the ajax request.

***

### results()?

> `optional` **results**: (`response`, `page`, `query`) => [`Select2Result`](Select2Result.md)

Defined in: [src/ui/editors/select2.tsx:102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L102)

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

Defined in: [src/ui/editors/select2.tsx:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L96)

The URL or a function returning it.

## Methods

### onError()?

> `optional` **onError**(`response`, `info?`): `boolean` \| `void`

Defined in: [src/ui/editors/select2.tsx:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L108)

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

Defined in: [src/ui/editors/select2.tsx:111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L111)

Callback invoked when the ajax request succeeds.

#### Parameters

##### response

`any`

The success response payload.

#### Returns

`void`
