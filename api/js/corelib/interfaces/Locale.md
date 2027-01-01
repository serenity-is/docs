[@serenity-is/corelib](../README.md) / Locale

# Interface: Locale

Defined in: [src/base/formatting.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts)

Combined locale settings, mirroring .NET `CultureInfo`.

## Remarks

Extends both [NumberFormat](NumberFormat.md) and [DateFormat](DateFormat.md) with string comparison helpers.

## Extends

- [`NumberFormat`](NumberFormat.md)
- [`DateFormat`](DateFormat.md)

## Properties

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

## Inherited Members

From [`NumberFormat`](NumberFormat.md): [`currencySymbol`](NumberFormat.md#currencysymbol), [`decimalDigits`](NumberFormat.md#decimaldigits), [`decimalSeparator`](NumberFormat.md#decimalseparator), [`groupSeparator`](NumberFormat.md#groupseparator), [`nanSymbol`](NumberFormat.md#nansymbol), [`negativeSign`](NumberFormat.md#negativesign), [`percentSymbol`](NumberFormat.md#percentsymbol), [`positiveSign`](NumberFormat.md#positivesign)

From [`DateFormat`](DateFormat.md): [`amDesignator`](DateFormat.md#amdesignator), [`dateFormat`](DateFormat.md#dateformat), [`dateOrder`](DateFormat.md#dateorder), [`dateSeparator`](DateFormat.md#dateseparator), [`dateTimeFormat`](DateFormat.md#datetimeformat), [`dayNames`](DateFormat.md#daynames), [`firstDayOfWeek`](DateFormat.md#firstdayofweek), [`longDateFormat`](DateFormat.md#longdateformat), [`minimizedDayNames`](DateFormat.md#minimizeddaynames), [`monthDayFormat`](DateFormat.md#monthdayformat), [`monthGenitiveNames`](DateFormat.md#monthgenitivenames), [`monthNames`](DateFormat.md#monthnames), [`pmDesignator`](DateFormat.md#pmdesignator), [`shortDayNames`](DateFormat.md#shortdaynames), [`shortMonthGenitiveNames`](DateFormat.md#shortmonthgenitivenames), [`shortMonthNames`](DateFormat.md#shortmonthnames), [`timeSeparator`](DateFormat.md#timeseparator), [`yearMonthFormat`](DateFormat.md#yearmonthformat)
