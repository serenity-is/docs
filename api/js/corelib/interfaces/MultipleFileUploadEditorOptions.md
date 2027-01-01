[@serenity-is/corelib](../README.md) / MultipleFileUploadEditorOptions

# Interface: MultipleFileUploadEditorOptions

Defined in: [src/ui/editors/uploadeditors.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx)

Options for the [MultipleFileUploadEditor](../classes/MultipleFileUploadEditor.md).

## Extends

- [`FileUploadEditorOptions`](FileUploadEditorOptions.md)

## Properties

### allowNonImage?

> `optional` **allowNonImage**: `boolean`

Whether non-image files are allowed.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`allowNonImage`](FileUploadEditorOptions.md#allownonimage)

***

### displayFileName?

> `optional` **displayFileName**: `boolean`

Whether to display the original file name.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`displayFileName`](FileUploadEditorOptions.md#displayfilename)

***

### dropHint?

> `optional` **dropHint**: `string`

The text of the drop box while the editor has no file, in place of "Drop a file here or click to choose" (or
"Drop files here..." for a multiple editor), as a text or a local text key.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`dropHint`](FileUploadEditorOptions.md#drophint)

***

### dropHintDetail?

> `optional` **dropHintDetail**: `string`

A line under the text of the drop box, e.g. the kind or the size of the files, as a text or a local text key.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`dropHintDetail`](FileUploadEditorOptions.md#drophintdetail)

***

### jsonEncodeValue?

> `optional` **jsonEncodeValue**: `boolean`

Whether to JSON-encode the value.

***

### maxHeight?

> `optional` **maxHeight**: `number`

The maximum image height.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`maxHeight`](FileUploadEditorOptions.md#maxheight)

***

### maxSize?

> `optional` **maxSize**: `number`

The maximum file size in bytes.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`maxSize`](FileUploadEditorOptions.md#maxsize)

***

### maxWidth?

> `optional` **maxWidth**: `number`

The maximum image width.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`maxWidth`](FileUploadEditorOptions.md#maxwidth)

***

### minHeight?

> `optional` **minHeight**: `number`

The minimum image height.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`minHeight`](FileUploadEditorOptions.md#minheight)

***

### minSize?

> `optional` **minSize**: `number`

The minimum file size in bytes.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`minSize`](FileUploadEditorOptions.md#minsize)

***

### minWidth?

> `optional` **minWidth**: `number`

The minimum image width.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`minWidth`](FileUploadEditorOptions.md#minwidth)

***

### originalNameProperty?

> `optional` **originalNameProperty**: `string`

The name of the property holding the original file name.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`originalNameProperty`](FileUploadEditorOptions.md#originalnameproperty)

***

### toolbar?

> `optional` **toolbar**: `boolean`

Whether the editor shows its toolbar with the select file (and delete) buttons, as it did before, instead of a
drop box while it has no file and buttons by its files. By default it shows it only when its toolbar has buttons
of its own besides the built-in ones, e.g. ones that a subclass adds in getToolButtons. The default can be changed
for all the editors with `FileUploadEditor.defaults.toolbar` and `MultipleFileUploadEditor.defaults.toolbar`.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`toolbar`](FileUploadEditorOptions.md#toolbar)

***

### uploadIntent?

> `optional` **uploadIntent**: `string`

Upload intent for the upload service.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`uploadIntent`](FileUploadEditorOptions.md#uploadintent)

***

### uploadUrl?

> `optional` **uploadUrl**: `string`

Upload URL.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`uploadUrl`](FileUploadEditorOptions.md#uploadurl)

***

### urlPrefix?

> `optional` **urlPrefix**: `string`

URL prefix for file links.

#### Inherited from

[`FileUploadEditorOptions`](FileUploadEditorOptions.md).[`urlPrefix`](FileUploadEditorOptions.md#urlprefix)
