[@serenity-is/corelib](../README.md) / FileUploadEditorOptions

# Interface: FileUploadEditorOptions

Defined in: [src/ui/editors/uploadeditors.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx)

Options for the [FileUploadEditor](../classes/FileUploadEditor.md).

## Extends

- [`FileUploadConstraints`](FileUploadConstraints.md)

## Extended by

- [`ImageUploadEditorOptions`](ImageUploadEditorOptions.md)
- [`MultipleFileUploadEditorOptions`](MultipleFileUploadEditorOptions.md)

## Properties

### allowNonImage?

> `optional` **allowNonImage**: `boolean`

Whether non-image files are allowed.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`allowNonImage`](FileUploadConstraints.md#allownonimage)

***

### displayFileName?

> `optional` **displayFileName**: `boolean`

Whether to display the original file name.

***

### dropHint?

> `optional` **dropHint**: `string`

The text of the drop box while the editor has no file, in place of "Drop a file here or click to choose" (or
"Drop files here..." for a multiple editor), as a text or a local text key.

***

### dropHintDetail?

> `optional` **dropHintDetail**: `string`

A line under the text of the drop box, e.g. the kind or the size of the files, as a text or a local text key.

***

### maxHeight?

> `optional` **maxHeight**: `number`

The maximum image height.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`maxHeight`](FileUploadConstraints.md#maxheight)

***

### maxSize?

> `optional` **maxSize**: `number`

The maximum file size in bytes.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`maxSize`](FileUploadConstraints.md#maxsize)

***

### maxWidth?

> `optional` **maxWidth**: `number`

The maximum image width.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`maxWidth`](FileUploadConstraints.md#maxwidth)

***

### minHeight?

> `optional` **minHeight**: `number`

The minimum image height.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`minHeight`](FileUploadConstraints.md#minheight)

***

### minSize?

> `optional` **minSize**: `number`

The minimum file size in bytes.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`minSize`](FileUploadConstraints.md#minsize)

***

### minWidth?

> `optional` **minWidth**: `number`

The minimum image width.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`minWidth`](FileUploadConstraints.md#minwidth)

***

### originalNameProperty?

> `optional` **originalNameProperty**: `string`

The name of the property holding the original file name.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`originalNameProperty`](FileUploadConstraints.md#originalnameproperty)

***

### toolbar?

> `optional` **toolbar**: `boolean`

Whether the editor shows its toolbar with the select file (and delete) buttons, as it did before, instead of a
drop box while it has no file and buttons by its files. By default it shows it only when its toolbar has buttons
of its own besides the built-in ones, e.g. ones that a subclass adds in getToolButtons. The default can be changed
for all the editors with `FileUploadEditor.defaults.toolbar` and `MultipleFileUploadEditor.defaults.toolbar`.

***

### uploadIntent?

> `optional` **uploadIntent**: `string`

Upload intent for the upload service.

***

### uploadUrl?

> `optional` **uploadUrl**: `string`

Upload URL.

***

### urlPrefix?

> `optional` **urlPrefix**: `string`

URL prefix for file links.
