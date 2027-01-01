[@serenity-is/corelib](../README.md) / NumberFormat

# Interface: NumberFormat

Defined in: [src/base/formatting.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts)

Locale settings for number formatting, mirroring .NET `NumberFormatInfo`.

## Remarks

Used by [formatNumber](../functions/formatNumber.md), [parseDecimal](../functions/parseDecimal.md), and [parseInteger](../functions/parseInteger.md) via [Culture](../variables/Culture.md).

## Extended by

- [`Locale`](Locale.md)

## Properties

### currencySymbol?

> `optional` **currencySymbol**: `string`

Symbol appended for currency (`"c"`) formatting.

#### Default Value

`"$"`.

***

### decimalDigits?

> `optional` **decimalDigits**: `number`

Default number of fractional digits for `"f"` / `"n"` / `"c"` / `"p"` formats.

#### Default Value

`2` (Invariant).

***

### decimalSeparator

> **decimalSeparator**: `string`

Character used as the decimal separator (e.g. `"."` or `","`).

***

### groupSeparator?

> `optional` **groupSeparator**: `string`

Character used to group thousands (e.g. `","` or `"."`).

***

### nanSymbol?

> `optional` **nanSymbol**: `string`

String rendered for `NaN` values.

***

### negativeSign?

> `optional` **negativeSign**: `string`

Symbol for negative numbers.

#### Default Value

`"-"`.

***

### percentSymbol?

> `optional` **percentSymbol**: `string`

Symbol appended for percent (`"p"`) formatting.

#### Default Value

`"%"`.

***

### positiveSign?

> `optional` **positiveSign**: `string`

Symbol for positive numbers (rarely displayed).

#### Default Value

`"+"`.
