[@serenity-is/corelib](../README.md) / UploaderBatch

# Interface: UploaderBatch

Defined in: [src/base/uploader.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts)

Represents a single upload batch queued by [Uploader](../classes/Uploader.md).

## Properties

### event?

> `optional` **event**: `Event`

Originating DOM event (change / drop / paste).

***

### filePaths?

> `optional` **filePaths**: `string`[]

Relative paths / names of files in this batch.

***

### formData

> **formData**: `FormData`

`FormData` payload containing the batched files.

***

### isFirst?

> `optional` **isFirst**: `boolean`

`true` for the first batch in a multi-batch sequence.
