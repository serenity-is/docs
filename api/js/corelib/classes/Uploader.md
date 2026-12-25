[@serenity-is/corelib](../README.md) / Uploader

# Class: Uploader

Defined in: [src/base/uploader.ts:124](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L124)

File uploader that handles `input` change, drag-and-drop, paste, and directory
traversal, batching files and uploading each batch via `XMLHttpRequest`.
Supports MIME filtering, progress events, CSRF headers, and custom batch handling.

## Constructors

### Constructor

> **new Uploader**(`opt`): `Uploader`

Defined in: [src/base/uploader.ts:135](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L135)

Creates a new uploader and wires up the configured input and drop zones.

#### Parameters

##### opt

[`UploaderOptions`](../interfaces/UploaderOptions.md)

Uploader configuration; defaults from [Uploader.defaults](#defaults) are applied.

#### Returns

`Uploader`

## Properties

### defaults

> `static` **defaults**: `Partial`\<[`UploaderOptions`](../interfaces/UploaderOptions.md)\>

Defined in: [src/base/uploader.ts:204](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L204)

Default [UploaderOptions](../interfaces/UploaderOptions.md) applied when constructing an instance.

***

### requestDefaults

> `static` **requestDefaults**: `Partial`\<[`UploaderRequest`](../interfaces/UploaderRequest.md)\>

Defined in: [src/base/uploader.ts:211](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L211)

Default [UploaderRequest](../interfaces/UploaderRequest.md) applied when [Uploader.uploadBatch](#uploadbatch) is called without explicit request options.

## Methods

### isMultiple()

> **isMultiple**(): `boolean`

Defined in: [src/base/uploader.ts:219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L219)

Whether the uploader is configured for multiple file selection.

#### Returns

`boolean`

`true` if multiple files are allowed.

***

### uploadBatch()

> **uploadBatch**(`batch`, `request?`): `Promise`\<`void`\>

Defined in: [src/base/uploader.ts:415](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L415)

Uploads a single batch via `XMLHttpRequest`.

#### Parameters

##### batch

[`UploaderBatch`](../interfaces/UploaderBatch.md)

Batch payload containing `FormData` and file paths.

##### request?

[`UploaderRequest`](../interfaces/UploaderRequest.md)

Optional request overrides merged over [Uploader.requestDefaults](#requestdefaults).

#### Returns

`Promise`\<`void`\>

***

### errorHandler()

> `static` **errorHandler**(`data`): `void`

Defined in: [src/base/uploader.ts:542](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts#L542)

Default error handler. Logs the exception, surfaces server error messages,
and falls back to generic notifications or an iframe dialog for HTML responses.

#### Parameters

##### data

[`UploaderErrorData`](../interfaces/UploaderErrorData.md)

Error context for the failed upload.

#### Returns

`void`
