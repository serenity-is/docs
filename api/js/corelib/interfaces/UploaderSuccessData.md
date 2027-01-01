[@serenity-is/corelib](../README.md) / UploaderSuccessData

# Interface: UploaderSuccessData

Defined in: [src/base/uploader.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts)

Data passed to [UploaderOptions.batchSuccess](UploaderOptions.md#batchsuccess) after a successful upload.

## Properties

### batch

> **batch**: [`UploaderBatch`](UploaderBatch.md)

The batch that was uploaded.

***

### event

> **event**: `ProgressEvent`

XHR load event.

***

### request

> **request**: [`UploaderRequest`](UploaderRequest.md)

Request configuration used for the upload.

***

### response

> **response**: `any`

Parsed response body (JSON or text depending on [UploaderRequest.responseType](UploaderRequest.md#responsetype)).

***

### xhr

> **xhr**: `XMLHttpRequest`

The underlying `XMLHttpRequest`.
