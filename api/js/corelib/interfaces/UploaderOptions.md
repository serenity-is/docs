[@serenity-is/corelib](../README.md) / UploaderOptions

# Interface: UploaderOptions

Defined in: [src/base/uploader.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts)

Options controlling file selection, drag-and-drop, batching, and event callbacks for [Uploader](../classes/Uploader.md).

## Properties

### accept?

> `optional` **accept**: `string`

MIME / extension filter (e.g. `"image/*,.pdf"`). Falls back to the `accept` attribute of [UploaderOptions.input](#input) when omitted.

***

### allStart()?

> `optional` **allStart**: () => `void`

Called once before the first batch starts uploading.

#### Returns

`void`

***

### allStop()?

> `optional` **allStop**: () => `void`

Called once after the last batch completes or fails.

#### Returns

`void`

***

### autoClear?

> `optional` **autoClear**: `boolean`

When `true` (default) clears the input value after handling the change event so re-selecting the same file re-triggers the handler.

***

### batchHandler()?

> `optional` **batchHandler**: (`batch`, `uploader`) => `void` \| `Promise`\<`void`\>

Custom handler for uploading a batch. When omitted [Uploader.uploadBatch](../classes/Uploader.md#uploadbatch) is used.

#### Parameters

##### batch

[`UploaderBatch`](UploaderBatch.md)

##### uploader

[`Uploader`](../classes/Uploader.md)

#### Returns

`void` \| `Promise`\<`void`\>

***

### batchProgress()?

> `optional` **batchProgress**: (`data`) => `void`

Called periodically with upload progress for the current batch.

#### Parameters

##### data

`object`

###### batch

[`UploaderBatch`](UploaderBatch.md)

###### loaded

`number`

###### total

`number`

#### Returns

`void`

***

### batchSize?

> `optional` **batchSize**: `number`

Number of files per batch when `multiple` is enabled. Defaults to `1`. Larger values upload files in groups.

***

### batchStart()?

> `optional` **batchStart**: (`data`) => `void`

Called when an individual batch is about to be uploaded.

#### Parameters

##### data

`object`

###### batch

[`UploaderBatch`](UploaderBatch.md)

#### Returns

`void`

***

### batchStop()?

> `optional` **batchStop**: (`data`) => `void`

Called when an individual batch finishes uploading or fails.

#### Parameters

##### data

`object`

###### batch

[`UploaderBatch`](UploaderBatch.md)

#### Returns

`void`

***

### batchSuccess()?

> `optional` **batchSuccess**: (`data`) => `void`

Called after a batch uploads successfully.

#### Parameters

##### data

[`UploaderSuccessData`](UploaderSuccessData.md)

#### Returns

`void`

***

### changeCallback()?

> `optional` **changeCallback**: (`e`) => `void`

Called when a change / drop / paste event occurs but no files could be resolved.

#### Parameters

##### e

`Event`

#### Returns

`void`

***

### dropZone?

> `optional` **dropZone**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

One or more elements that act as drag-and-drop targets.

***

### errorHandler()?

> `optional` **errorHandler**: (`data`) => `void`

Error handler for upload failures. Defaults to [Uploader.errorHandler](../classes/Uploader.md#errorhandler).

#### Parameters

##### data

[`UploaderErrorData`](UploaderErrorData.md)

#### Returns

`void`

***

### ignoreType?

> `optional` **ignoreType**: `boolean`

When `true` disables MIME-type filtering against `accept`.

***

### input?

> `optional` **input**: `HTMLInputElement`

File input that triggers selection. When `null`, [UploaderOptions.dropZone](#dropzone) must be provided.

***

### multiple?

> `optional` **multiple**: `boolean`

Allows multiple file selection. Falls back to the `multiple` attribute of [UploaderOptions.input](#input) when omitted.

***

### name?

> `optional` **name**: `string`

Form field name used when appending files to `FormData`. Defaults to `"files[]"`.
