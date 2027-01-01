[@serenity-is/corelib](../../../../README.md) / [UploadHelper](../README.md) / populateFileSymbols

# Function: populateFileSymbols()

> **populateFileSymbols**(`c`, `items`, `displayOriginalName?`, `urlPrefix?`): `void`

Defined in: [src/ui/helpers/uploadhelper.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx)

Populates a container with file item elements for the given uploaded files.

## Parameters

### c

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The container element (or array-like of elements) to populate.

### items

[`UploadedFile`](../../../../interfaces/UploadedFile.md)[]

The uploaded files to display.

### displayOriginalName?

`boolean`

Whether to display the original file names.

### urlPrefix?

`string`

Optional URL prefix prepended to file names.

## Returns

`void`
