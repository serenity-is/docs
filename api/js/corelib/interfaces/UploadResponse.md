[@serenity-is/corelib](../README.md) / UploadResponse

# Interface: UploadResponse

Defined in: [src/ui/helpers/uploadhelper.tsx:364](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L364)

The response returned by a file upload service.

## Extends

- [`ServiceResponse`](ServiceResponse.md)

## Properties

### Error?

> `optional` **Error**: [`ServiceError`](ServiceError.md)

Defined in: [src/base/servicetypes.ts:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts#L27)

Error information when the request failed; `undefined` on success.

#### Inherited from

[`ServiceResponse`](ServiceResponse.md).[`Error`](ServiceResponse.md#error)

***

### Height

> **Height**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:384](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L384)

The image height.

***

### IsImage

> **IsImage**: `boolean`

Defined in: [src/ui/helpers/uploadhelper.tsx:376](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L376)

Whether the file is an image.

***

### Size

> **Size**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:372](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L372)

The file size in bytes.

***

### TemporaryFile

> **TemporaryFile**: `string`

Defined in: [src/ui/helpers/uploadhelper.tsx:368](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L368)

The temporary file name.

***

### Width

> **Width**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:380](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L380)

The image width.
