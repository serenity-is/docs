[@serenity-is/corelib](../README.md) / DateTimeFormatter

# Class: DateTimeFormatter

Defined in: [src/ui/formatters/datetimeformatter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/datetimeformatter.ts)

Variant of [DateFormatter](DateFormatter.md) that defaults to `Culture.dateTimeFormat`.

## Extends

- [`DateFormatter`](DateFormatter.md)

## Constructors

### Constructor

> **new DateTimeFormatter**(`props`): `DateTimeFormatter`

Creates a new DateTimeFormatter.

#### Parameters

##### props

Formatter options.

###### displayFormat?

`string`

Date-time format string (default `Culture.dateTimeFormat`).

#### Returns

`DateTimeFormatter`

#### Overrides

[`DateFormatter`](DateFormatter.md).[`constructor`](DateFormatter.md#constructor)

## Properties

### props

> `readonly` **props**: `object` = `{}`

Formatter options.

#### displayFormat?

> `optional` **displayFormat**: `string`

#### Inherited from

[`DateFormatter`](DateFormatter.md).[`props`](DateFormatter.md#props)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`DateFormatter`](DateFormatter.md).[`[typeInfo]`](DateFormatter.md#typeinfo)

## Accessors

### displayFormat

#### Get Signature

> **get** **displayFormat**(): `string`

Gets the date display format.

##### Returns

`string`

The display format string.

#### Set Signature

> **set** **displayFormat**(`value`): `void`

Sets the date display format.

##### Parameters

###### value

`string`

The display format string.

##### Returns

`void`

#### Inherited from

[`DateFormatter`](DateFormatter.md).[`displayFormat`](DateFormatter.md#displayformat)

## Methods

### format()

> **format**(`ctx`): `string`

Formats the cell value as a date string.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the cell value.

#### Returns

`string`

HTML-encoded formatted date string.

#### Inherited from

[`DateFormatter`](DateFormatter.md).[`format`](DateFormatter.md#format)

***

### format()

> `static` **format**(`value`, `format?`): `string`

Static helper to format any date-like value.

#### Parameters

##### value

`any`

Date instance or ISO string.

##### format?

`string`

Format string (defaults to culture format).

#### Returns

`string`

HTML-encoded formatted string.

#### Inherited from

[`DateFormatter`](DateFormatter.md).[`format`](DateFormatter.md#format-2)
