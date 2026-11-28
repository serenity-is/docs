[@serenity-is/corelib](../README.md) / FileUploadEditorOptions

# Interface: FileUploadEditorOptions

Defined in: [src/ui/editors/uploadeditors.tsx:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L48)

Options for the [FileUploadEditor](../classes/FileUploadEditor.md).

## Extends

- [`FileUploadConstraints`](FileUploadConstraints.md)

## Extended by

- [`ImageUploadEditorOptions`](ImageUploadEditorOptions.md)
- [`MultipleFileUploadEditorOptions`](MultipleFileUploadEditorOptions.md)

## Properties

### allowNonImage?

> `optional` **allowNonImage**: `boolean`

Defined in: [src/ui/helpers/uploadhelper.tsx:412](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L412)

Whether non-image files are allowed.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`allowNonImage`](FileUploadConstraints.md#allownonimage)

***

### displayFileName?

> `optional` **displayFileName**: `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L64)

Whether to display the original file name.

***

### dropHint?

> `optional` **dropHint**: `string`

Defined in: [src/ui/editors/uploadeditors.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L60)

The text of the drop box while the editor has no file, in place of "Drop a file here or click to choose" (or
"Drop files here..." for a multiple editor), as a text or a local text key.

***

### dropHintDetail?

> `optional` **dropHintDetail**: `string`

Defined in: [src/ui/editors/uploadeditors.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L62)

A line under the text of the drop box, e.g. the kind or the size of the files, as a text or a local text key.

***

### maxHeight?

> `optional` **maxHeight**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:400](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L400)

The maximum image height.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`maxHeight`](FileUploadConstraints.md#maxheight)

***

### maxSize?

> `optional` **maxSize**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:408](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L408)

The maximum file size in bytes.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`maxSize`](FileUploadConstraints.md#maxsize)

***

### maxWidth?

> `optional` **maxWidth**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:392](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L392)

The maximum image width.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`maxWidth`](FileUploadConstraints.md#maxwidth)

***

### minHeight?

> `optional` **minHeight**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:396](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L396)

The minimum image height.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`minHeight`](FileUploadConstraints.md#minheight)

***

### minSize?

> `optional` **minSize**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:404](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L404)

The minimum file size in bytes.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`minSize`](FileUploadConstraints.md#minsize)

***

### minWidth?

> `optional` **minWidth**: `number`

Defined in: [src/ui/helpers/uploadhelper.tsx:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L388)

The minimum image width.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`minWidth`](FileUploadConstraints.md#minwidth)

***

### originalNameProperty?

> `optional` **originalNameProperty**: `string`

Defined in: [src/ui/helpers/uploadhelper.tsx:416](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L416)

The name of the property holding the original file name.

#### Inherited from

[`FileUploadConstraints`](FileUploadConstraints.md).[`originalNameProperty`](FileUploadConstraints.md#originalnameproperty)

***

### toolbar?

> `optional` **toolbar**: `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:55](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L55)

Whether the editor shows its toolbar with the select file (and delete) buttons, as it did before, instead of a
drop box while it has no file and buttons by its files. By default it shows it only when its toolbar has buttons
of its own besides the built-in ones, e.g. ones that a subclass adds in getToolButtons. The default can be changed
for all the editors with `FileUploadEditor.defaults.toolbar` and `MultipleFileUploadEditor.defaults.toolbar`.

***

### uploadIntent?

> `optional` **uploadIntent**: `string`

Defined in: [src/ui/editors/uploadeditors.tsx:66](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L66)

Upload intent for the upload service.

***

### uploadUrl?

> `optional` **uploadUrl**: `string`

Defined in: [src/ui/editors/uploadeditors.tsx:68](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L68)

Upload URL.

***

### urlPrefix?

> `optional` **urlPrefix**: `string`

Defined in: [src/ui/editors/uploadeditors.tsx:70](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L70)

URL prefix for file links.
