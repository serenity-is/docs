[@serenity-is/corelib](../README.md) / FileUploadConstraints

# Interface: FileUploadConstraints

Defined in: [src/ui/helpers/uploadhelper.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx)

Constraints for validating uploaded files.

## Extended by

- [`FileUploadEditorOptions`](FileUploadEditorOptions.md)

## Properties

### allowNonImage?

> `optional` **allowNonImage**: `boolean`

Whether non-image files are allowed.

***

### maxHeight?

> `optional` **maxHeight**: `number`

The maximum image height.

***

### maxSize?

> `optional` **maxSize**: `number`

The maximum file size in bytes.

***

### maxWidth?

> `optional` **maxWidth**: `number`

The maximum image width.

***

### minHeight?

> `optional` **minHeight**: `number`

The minimum image height.

***

### minSize?

> `optional` **minSize**: `number`

The minimum file size in bytes.

***

### minWidth?

> `optional` **minWidth**: `number`

The minimum image width.

***

### originalNameProperty?

> `optional` **originalNameProperty**: `string`

The name of the property holding the original file name.
