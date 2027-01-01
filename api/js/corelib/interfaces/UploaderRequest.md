[@serenity-is/corelib](../README.md) / UploaderRequest

# Interface: UploaderRequest

Defined in: [src/base/uploader.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/uploader.ts)

Request configuration for [Uploader.uploadBatch](../classes/Uploader.md#uploadbatch).

## Properties

### headers?

> `optional` **headers**: `Record`\<`string`, `string`\>

Extra headers to send with the upload request.

***

### responseType?

> `optional` **responseType**: `"text"` \| `"json"`

Expected response type. Defaults to `"json"`.

***

### url?

> `optional` **url**: `string`

Endpoint URL for the upload. Defaults to `~/File/TemporaryUpload`.
