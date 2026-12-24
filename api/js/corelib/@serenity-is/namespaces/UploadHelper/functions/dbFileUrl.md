[@serenity-is/corelib](../../../../README.md) / [UploadHelper](../README.md) / dbFileUrl

# Function: dbFileUrl()

> **dbFileUrl**(`filename`): `string`

Defined in: [src/ui/helpers/uploadhelper.tsx:198](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L198)

Returns the resolved URL for a database-stored file. The parts of its path are encoded, as a file name can have
characters like # or %, so the filename should not be encoded before.

## Parameters

### filename

`string`

The filename, as it is stored.

## Returns

`string`

The resolved file URL.
