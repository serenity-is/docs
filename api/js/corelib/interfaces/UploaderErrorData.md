[@serenity-is/corelib](../README.md) / UploaderErrorData

# Interface: UploaderErrorData

Defined in: [src/base/uploader.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts)

Data passed to error handlers when an upload fails.

## Properties

### batch?

> `optional` **batch**: [`UploaderBatch`](UploaderBatch.md)

The batch that failed, if available.

***

### event?

> `optional` **event**: `ProgressEvent`

XHR progress / error event, if available.

***

### exception?

> `optional` **exception**: `any`

Exception thrown during setup or handling, if any.

***

### request?

> `optional` **request**: [`UploaderRequest`](UploaderRequest.md)

Request configuration used for the failed attempt.

***

### response?

> `optional` **response**: `any`

Parsed response body, if available.

***

### xhr?

> `optional` **xhr**: `XMLHttpRequest`

The underlying `XMLHttpRequest`, if available.
