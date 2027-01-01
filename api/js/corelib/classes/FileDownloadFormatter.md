[@serenity-is/corelib](../README.md) / FileDownloadFormatter

# Class: FileDownloadFormatter

Defined in: [src/ui/formatters/filedownloadformatter.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/filedownloadformatter.tsx)

Renders a DB file path as a download link with an icon and optional original name.

## Implements

- [`Formatter`](../interfaces/Formatter.md)
- [`IInitializeColumn`](IInitializeColumn.md)

## Constructors

### Constructor

> **new FileDownloadFormatter**(`props?`): `FileDownloadFormatter`

Creates a new FileDownloadFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### displayFormat?

`string`

Format string for link text (default `"{0}"`).

###### iconClass?

`string`

Icon class for the download icon.

###### originalNameProperty?

`string`

Field holding the original file name.

#### Returns

`FileDownloadFormatter`

## Properties

### props

> `readonly` **props**: `object` = `{}`

Formatter options.

#### Type Declaration

##### displayFormat?

`string`

##### iconClass?

`string`

##### originalNameProperty?

`string`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IInitializeColumn`](IInitializeColumn.md).[`[Symbol.typeInfo]`](IInitializeColumn.md#symboltypeinfo)

## Accessors

### displayFormat

#### Get Signature

> **get** **displayFormat**(): `string`

Gets the format string for link text.

##### Returns

`string`

The display format.

#### Set Signature

> **set** **displayFormat**(`value`): `void`

Sets the format string for link text.

##### Parameters

###### value

`string`

The display format string.

***

### iconClass

#### Get Signature

> **get** **iconClass**(): `string`

Gets the icon class for the download icon.

##### Returns

`string`

The icon class.

#### Set Signature

> **set** **iconClass**(`value`): `void`

Sets the icon class for the download icon.

##### Parameters

###### value

`string`

The icon class.

***

### originalNameProperty

#### Get Signature

> **get** **originalNameProperty**(): `string`

Gets the field holding the original file name.

##### Returns

`string`

The original name property.

#### Set Signature

> **set** **originalNameProperty**(`value`): `void`

Sets the field holding the original file name.

##### Parameters

###### value

`string`

The original name property.

## Methods

### format()

> **format**(`ctx`): `FormatterResult`

Formats the stored file path as a download link.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the cell value and row item.

#### Returns

`FormatterResult`

Anchor element markup or an empty string if the value is empty.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)

***

### initializeColumn()

> **initializeColumn**(`column`): `void`

Declares `originalNameProperty` as a referenced field so it is fetched for formatting.

#### Parameters

##### column

`Column`

Column being initialized.

#### Returns

`void`

#### Implementation of

[`IInitializeColumn`](IInitializeColumn.md).[`initializeColumn`](IInitializeColumn.md#initializecolumn)

***

### dbFileUrl()

> `static` **dbFileUrl**(`filename`): `string`

Builds the download URL for a temp/upload file, see [UploadHelper.dbFileUrl](../@serenity-is/namespaces/UploadHelper/functions/dbFileUrl.md).

#### Parameters

##### filename

`string`

Stored file path, which is not encoded.

#### Returns

`string`

Resolved URL under `~/upload/`.
