[@serenity-is/corelib](../README.md) / UploadResponse

# Interface: UploadResponse

Defined in: [src/ui/helpers/uploadhelper.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx)

The response returned by a file upload service.

## Extends

- [`ServiceResponse`](ServiceResponse.md)

## Properties

### Error?

> `optional` **Error**: [`ServiceError`](ServiceError.md)

Error information when the request failed; `undefined` on success.

#### Inherited from

[`ServiceResponse`](ServiceResponse.md).[`Error`](ServiceResponse.md#error)

***

### Height

> **Height**: `number`

The image height.

***

### IsImage

> **IsImage**: `boolean`

Whether the file is an image.

***

### Size

> **Size**: `number`

The file size in bytes.

***

### TemporaryFile

> **TemporaryFile**: `string`

The temporary file name.

***

### Width

> **Width**: `number`

The image width.
