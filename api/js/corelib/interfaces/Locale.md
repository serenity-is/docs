[@serenity-is/corelib](../README.md) / Locale

# Interface: Locale

Defined in: [src/base/formatting.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts)

Combined locale settings, mirroring .NET `CultureInfo`.

## Remarks

Extends both [NumberFormat](NumberFormat.md) and [DateFormat](DateFormat.md) with string comparison helpers.

## Extends

- [`NumberFormat`](NumberFormat.md).[`DateFormat`](DateFormat.md)

## Properties

### amDesignator?

> `optional` **amDesignator**: `string`

Designator for AM hours (used with `t`/`tt` tokens).

#### Default Value

`"AM"`.

#### Inherited from

[`DateFormat`](DateFormat.md).[`amDesignator`](DateFormat.md#amdesignator)

***

### currencySymbol?

> `optional` **currencySymbol**: `string`

Symbol appended for currency (`"c"`) formatting.

#### Default Value

`"$"`.

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`currencySymbol`](NumberFormat.md#currencysymbol)

***

### dateFormat?

> `optional` **dateFormat**: `string`

Default date-only format string (e.g. `"dd/MM/yyyy"`).

#### Inherited from

[`DateFormat`](DateFormat.md).[`dateFormat`](DateFormat.md#dateformat)

***

### dateOrder?

> `optional` **dateOrder**: `string`

Token order for parsing ambiguous numeric dates: `"dmy"`, `"mdy"`, or `"ymd"`.

#### Inherited from

[`DateFormat`](DateFormat.md).[`dateOrder`](DateFormat.md#dateorder)

***

### dateSeparator?

> `optional` **dateSeparator**: `string`

Character separating date parts (e.g. `"/"` or `"."`).

#### Inherited from

[`DateFormat`](DateFormat.md).[`dateSeparator`](DateFormat.md#dateseparator)

***

### dateTimeFormat?

> `optional` **dateTimeFormat**: `string`

Default combined date+time format string (e.g. `"dd/MM/yyyy HH:mm:ss"`).

#### Inherited from

[`DateFormat`](DateFormat.md).[`dateTimeFormat`](DateFormat.md#datetimeformat)

***

### dayNames?

> `optional` **dayNames**: `string`[]

Full day names starting with Sunday — 7 entries.

#### Inherited from

[`DateFormat`](DateFormat.md).[`dayNames`](DateFormat.md#daynames)

***

### decimalDigits?

> `optional` **decimalDigits**: `number`

Default number of fractional digits for `"f"` / `"n"` / `"c"` / `"p"` formats.

#### Default Value

`2` (Invariant).

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`decimalDigits`](NumberFormat.md#decimaldigits)

***

### decimalSeparator

> **decimalSeparator**: `string`

Character used as the decimal separator (e.g. `"."` or `","`).

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`decimalSeparator`](NumberFormat.md#decimalseparator)

***

### firstDayOfWeek?

> `optional` **firstDayOfWeek**: `number`

Index of the first day of the week (`0` = Sunday, `1` = Monday).

#### Inherited from

[`DateFormat`](DateFormat.md).[`firstDayOfWeek`](DateFormat.md#firstdayofweek)

***

### groupSeparator?

> `optional` **groupSeparator**: `string`

Character used to group thousands (e.g. `","` or `"."`).

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`groupSeparator`](NumberFormat.md#groupseparator)

***

### longDateFormat?

> `optional` **longDateFormat**: `string`

Long date pattern of the culture (e.g. `"dddd, MMMM d, yyyy"`), used by the `"D"` format of [formatDate](../functions/formatDate.md).
Unlike [dateFormat](DateFormat.md#dateformat), it is the pattern of the culture itself, with the order of the words of its language.

#### Inherited from

[`DateFormat`](DateFormat.md).[`longDateFormat`](DateFormat.md#longdateformat)

***

### minimizedDayNames?

> `optional` **minimizedDayNames**: `string`[]

Two-letter day names (e.g. `"Su"`, `"Mo"`). — 7 entries.

#### Inherited from

[`DateFormat`](DateFormat.md).[`minimizedDayNames`](DateFormat.md#minimizeddaynames)

***

### monthDayFormat?

> `optional` **monthDayFormat**: `string`

Month and day pattern of the culture (e.g. `"MMMM d"`, or `"d MMMM"` in many languages), used by the `"M"` format of [formatDate](../functions/formatDate.md).

#### Inherited from

[`DateFormat`](DateFormat.md).[`monthDayFormat`](DateFormat.md#monthdayformat)

***

### monthGenitiveNames?

> `optional` **monthGenitiveNames**: `string`[]

Full month names in the genitive case, used by [formatDate](../functions/formatDate.md) instead of [monthNames](DateFormat.md#monthnames) when the
format also has a day number (`d` or `dd`), as .NET does, e.g. "17 listopada" instead of "17 listopad" in
Polish. Not set when they are the same as the month names, which they are in most languages.

#### Inherited from

[`DateFormat`](DateFormat.md).[`monthGenitiveNames`](DateFormat.md#monthgenitivenames)

***

### monthNames?

> `optional` **monthNames**: `string`[]

Full month names starting with January — 12 entries plus a trailing empty slot for compatibility.

#### Inherited from

[`DateFormat`](DateFormat.md).[`monthNames`](DateFormat.md#monthnames)

***

### nanSymbol?

> `optional` **nanSymbol**: `string`

String rendered for `NaN` values.

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`nanSymbol`](NumberFormat.md#nansymbol)

***

### negativeSign?

> `optional` **negativeSign**: `string`

Symbol for negative numbers.

#### Default Value

`"-"`.

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`negativeSign`](NumberFormat.md#negativesign)

***

### percentSymbol?

> `optional` **percentSymbol**: `string`

Symbol appended for percent (`"p"`) formatting.

#### Default Value

`"%"`.

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`percentSymbol`](NumberFormat.md#percentsymbol)

***

### pmDesignator?

> `optional` **pmDesignator**: `string`

Designator for PM hours (used with `t`/`tt` tokens).

#### Default Value

`"PM"`.

#### Inherited from

[`DateFormat`](DateFormat.md).[`pmDesignator`](DateFormat.md#pmdesignator)

***

### positiveSign?

> `optional` **positiveSign**: `string`

Symbol for positive numbers (rarely displayed).

#### Default Value

`"+"`.

#### Inherited from

[`NumberFormat`](NumberFormat.md).[`positiveSign`](NumberFormat.md#positivesign)

***

### shortDayNames?

> `optional` **shortDayNames**: `string`[]

Abbreviated day names (e.g. `"Sun"`, `"Mon"`). — 7 entries.

#### Inherited from

[`DateFormat`](DateFormat.md).[`shortDayNames`](DateFormat.md#shortdaynames)

***

### shortMonthGenitiveNames?

> `optional` **shortMonthGenitiveNames**: `string`[]

Abbreviated month names in the genitive case, see [monthGenitiveNames](DateFormat.md#monthgenitivenames). Not set when they are the same as [shortMonthNames](DateFormat.md#shortmonthnames).

#### Inherited from

[`DateFormat`](DateFormat.md).[`shortMonthGenitiveNames`](DateFormat.md#shortmonthgenitivenames)

***

### shortMonthNames?

> `optional` **shortMonthNames**: `string`[]

Abbreviated month names (e.g. `"Jan"`, `"Feb"`). — 12 entries plus a trailing empty slot.

#### Inherited from

[`DateFormat`](DateFormat.md).[`shortMonthNames`](DateFormat.md#shortmonthnames)

***

### stringCompare()?

> `optional` **stringCompare**: (`a`, `b`) => `number`

Locale-aware string comparator, analogous to `String.Compare`.

#### Parameters

##### a

`string`

First string to compare (may be `null`).

##### b

`string`

Second string to compare (may be `null`).

#### Returns

`number`

Negative if `a < b`, positive if `a > b`, `0` if equal.

***

### timeSeparator?

> `optional` **timeSeparator**: `string`

Character separating time parts.

#### Default Value

`":"`.

#### Inherited from

[`DateFormat`](DateFormat.md).[`timeSeparator`](DateFormat.md#timeseparator)

***

### toUpper()?

> `optional` **toUpper**: (`a`) => `string`

Locale-aware upper-casing function.

#### Parameters

##### a

`string`

String to convert.

#### Returns

`string`

The upper-cased string.

***

### yearMonthFormat?

> `optional` **yearMonthFormat**: `string`

Year and month pattern of the culture (e.g. `"MMMM yyyy"`), used by the `"Y"` format of [formatDate](../functions/formatDate.md).

#### Inherited from

[`DateFormat`](DateFormat.md).[`yearMonthFormat`](DateFormat.md#yearmonthformat)
