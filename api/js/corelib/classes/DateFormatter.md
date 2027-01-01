[@serenity-is/corelib](../README.md) / DateFormatter

# Class: DateFormatter

Defined in: [src/ui/formatters/dateformatter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/dateformatter.ts)

Formats date values using [formatDate](../functions/formatDate.md) / [Culture.dateFormat](../interfaces/DateFormat.md#dateformat).

## Extended by

- [`DateTimeFormatter`](DateTimeFormatter.md)

## Implements

- [`Formatter`](../interfaces/Formatter.md)

## Constructors

### Constructor

> **new DateFormatter**(`props?`): `DateFormatter`

Creates a new DateFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### displayFormat?

`string`

Date format string (default `Culture.dateFormat`).

#### Returns

`DateFormatter`

## Properties

### props

> `readonly` **props**: `object` = `{}`

Formatter options.

#### Type Declaration

##### displayFormat?

`string`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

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

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)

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
