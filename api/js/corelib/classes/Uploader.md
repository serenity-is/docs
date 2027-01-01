[@serenity-is/corelib](../README.md) / Uploader

# Class: Uploader

Defined in: [src/base/uploader.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts)

File uploader that handles `input` change, drag-and-drop, paste, and directory
traversal, batching files and uploading each batch via `XMLHttpRequest`.
Supports MIME filtering, progress events, CSRF headers, and custom batch handling.

## Constructors

### Constructor

> **new Uploader**(`opt`): `Uploader`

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

Default [UploaderOptions](../interfaces/UploaderOptions.md) applied when constructing an instance.

***

### requestDefaults

> `static` **requestDefaults**: `Partial`\<[`UploaderRequest`](../interfaces/UploaderRequest.md)\>

Default [UploaderRequest](../interfaces/UploaderRequest.md) applied when [Uploader.uploadBatch](#uploadbatch) is called without explicit request options.

## Methods

### isMultiple()

> **isMultiple**(): `boolean`

Whether the uploader is configured for multiple file selection.

#### Returns

`boolean`

`true` if multiple files are allowed.

***

### uploadBatch()

> **uploadBatch**(`batch`, `request?`): `Promise`\<`void`\>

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

Default error handler. Logs the exception, surfaces server error messages,
and falls back to generic notifications or an iframe dialog for HTML responses.

#### Parameters

##### data

[`UploaderErrorData`](../interfaces/UploaderErrorData.md)

Error context for the failed upload.

#### Returns

`void`
