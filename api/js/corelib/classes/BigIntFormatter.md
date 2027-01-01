[@serenity-is/corelib](../README.md) / BigIntFormatter

# Class: BigIntFormatter

Defined in: [src/ui/formatters/bigintformatter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/bigintformatter.ts)

Formats big integer values, including values outside the JavaScript safe integer range
(2^53) that arrive as strings, without losing precision.

## Remarks

Values that fit in the safe integer range (including numeric strings and small
bigints) are delegated to [NumberFormatter](NumberFormatter.md). Only integers outside that range are
formatted from their `bigint` representation, so no digits are lost.

## Implements

- [`Formatter`](../interfaces/Formatter.md)

## Constructors

### Constructor

> **new BigIntFormatter**(`props?`): `BigIntFormatter`

Creates a BigIntFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### displayFormat?

`string`

Number format string (default `"0"`).

#### Returns

`BigIntFormatter`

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

Formats the cell value as an integer string.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the cell value.

#### Returns

`string`

Formatted integer string.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)

***

### formatBigInt()

> `static` **formatBigInt**(`value`, `format?`): `string`

Formats a bigint using .NET-style integer format strings and [Culture](../variables/Culture.md) settings.

#### Parameters

##### value

`bigint`

Value to format.

##### format?

`string`

Format specifier: `"g"`, `"d"`, `"n"`, `"x"`, or a custom pattern (`"#,##0"`, `"000"`, etc.). Defaults to `"0"`.

#### Returns

`string`

The formatted integer string.

***

### formatValue()

> `static` **formatValue**(`value`, `format?`): `string`

Static helper to format any big integer value (number, numeric string or bigint).
This does not HTML encode the return value.

#### Parameters

##### value

`any`

Number, numeric string or bigint.

##### format?

`string`

Format string (default `"0"`).

#### Returns

`string`

Formatted string.

***

### getAsBigIntIfUnsafe()

> `static` **getAsBigIntIfUnsafe**(`value`): `bigint` \| `null`

Returns the value as a bigint only when it is an integer outside the safe JavaScript
integer range (where a number would lose precision); otherwise `null`, so the caller
can delegate to the number formatter.

#### Parameters

##### value

`any`

Number, numeric string or bigint.

#### Returns

`bigint` \| `null`

The value as a bigint, or `null`.
