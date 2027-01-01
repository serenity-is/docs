[@serenity-is/corelib](../README.md) / NumberFormatter

# Class: NumberFormatter

Defined in: [src/ui/formatters/numberformatter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/numberformatter.ts)

Formats numeric values via [formatNumber](../functions/formatNumber.md) (default `"0.##"`).

## Implements

- [`Formatter`](../interfaces/Formatter.md)

## Constructors

### Constructor

> **new NumberFormatter**(`props?`): `NumberFormatter`

Creates a new NumberFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### displayFormat?

`string`

Number format string (default `"0.##"`).

#### Returns

`NumberFormatter`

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

Gets the number display format.

##### Returns

`string`

The display format string.

#### Set Signature

> **set** **displayFormat**(`value`): `void`

Sets the number display format.

##### Parameters

###### value

`string`

The display format string.

## Methods

### format()

> **format**(`ctx`): `string`

Formats the cell value as a number string.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the cell value.

#### Returns

`string`

Formatted number string.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)

***

### format()

> `static` **format**(`value`, `format?`): `string`

Static compat helper to format any numeric-like value with HTML encoding.

#### Parameters

##### value

`any`

Number or numeric string.

##### format?

`string`

Format string (default `"0.##"`).

#### Returns

`string`

Formatted string.

***

### formatValue()

> `static` **formatValue**(`value`, `format?`): `string`

Static helper to format any numeric-like value.
This does not HTML encode returned value.

#### Parameters

##### value

`any`

Number or numeric string.

##### format?

`string`

Format string (default `"0.##"`).

#### Returns

`string`

Formatted string.
