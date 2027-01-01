[@serenity-is/corelib](../README.md) / UrlFormatter

# Class: UrlFormatter

Defined in: [src/ui/formatters/urlformatter.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/urlformatter.tsx)

Renders a value as a hyperlink with configurable URL / display mapping.

## Implements

- [`Formatter`](../interfaces/Formatter.md)
- [`IInitializeColumn`](IInitializeColumn.md)

## Constructors

### Constructor

> **new UrlFormatter**(`props`): `UrlFormatter`

Creates a new UrlFormatter.

#### Parameters

##### props

Formatter options.

###### displayFormat?

`string`

Format string applied to display value.

###### displayProperty?

`string`

Item field used for link text (defaults to cell value).

###### target?

`string`

Anchor target (e.g. `"_blank"`).

###### urlFormat?

`string`

Format string applied to URL value.

###### urlProperty?

`string`

Item field used for URL (defaults to cell value).

#### Returns

`UrlFormatter`

## Properties

### props

> `readonly` **props**: `object` = `{}`

Formatter options.

#### displayFormat?

> `optional` **displayFormat**: `string`

#### displayProperty?

> `optional` **displayProperty**: `string`

#### target?

> `optional` **target**: `string`

#### urlFormat?

> `optional` **urlFormat**: `string`

#### urlProperty?

> `optional` **urlProperty**: `string`

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IInitializeColumn`](IInitializeColumn.md).[`[typeInfo]`](IInitializeColumn.md#typeinfo)

## Accessors

### displayFormat

#### Get Signature

> **get** **displayFormat**(): `string`

Gets the format string applied to the display value.

##### Returns

`string`

The display format.

#### Set Signature

> **set** **displayFormat**(`value`): `void`

Sets the format string applied to the display value.

##### Parameters

###### value

`string`

The display format string.

##### Returns

`void`

***

### displayProperty

#### Get Signature

> **get** **displayProperty**(): `string`

Gets the field used for link text.

##### Returns

`string`

The display property name.

#### Set Signature

> **set** **displayProperty**(`value`): `void`

Sets the field used for link text.

##### Parameters

###### value

`string`

The display property name.

##### Returns

`void`

***

### target

#### Get Signature

> **get** **target**(): `string`

Gets the anchor target (e.g. `"_blank"`).

##### Returns

`string`

The target value.

#### Set Signature

> **set** **target**(`value`): `void`

Sets the anchor target.

##### Parameters

###### value

`string`

The target value (e.g. `"_blank"`).

##### Returns

`void`

***

### urlFormat

#### Get Signature

> **get** **urlFormat**(): `string`

Gets the format string applied to the URL value.

##### Returns

`string`

The URL format.

#### Set Signature

> **set** **urlFormat**(`value`): `void`

Sets the format string applied to the URL value.

##### Parameters

###### value

`string`

The URL format string.

##### Returns

`void`

***

### urlProperty

#### Get Signature

> **get** **urlProperty**(): `string`

Gets the field used for the URL.

##### Returns

`string`

The URL property name.

#### Set Signature

> **set** **urlProperty**(`value`): `void`

Sets the field used for the URL.

##### Parameters

###### value

`string`

The URL property name.

##### Returns

`void`

## Methods

### format()

> **format**(`ctx`): `FormatterResult`

Formats the cell value as a hyperlink.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the cell value and row item.

#### Returns

`FormatterResult`

Anchor element markup or an empty string if the URL is empty.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)

***

### initializeColumn()

> **initializeColumn**(`column`): `void`

Declares any referenced fields so they are fetched for formatting.

#### Parameters

##### column

`Column`

Column being initialized.

#### Returns

`void`

#### Implementation of

[`IInitializeColumn`](IInitializeColumn.md).[`initializeColumn`](IInitializeColumn.md#initializecolumn)
