[@serenity-is/corelib](../README.md) / DateFormat

# Interface: DateFormat

Defined in: [src/base/formatting.ts:28](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L28)

Locale settings for date/time formatting, mirroring .NET `DateTimeFormatInfo`.

## Remarks

Consumed by [formatDate](../functions/formatDate.md) and [parseDate](../functions/parseDate.md) via [Culture](../variables/Culture.md).

## Extended by

- [`Locale`](Locale.md)

## Properties

### amDesignator?

> `optional` **amDesignator**: `string`

Defined in: [src/base/formatting.ts:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L47)

Designator for AM hours (used with `t`/`tt` tokens).

#### Default Value

`"AM"`.

***

### dateFormat?

> `optional` **dateFormat**: `string`

Defined in: [src/base/formatting.ts:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L32)

Default date-only format string (e.g. `"dd/MM/yyyy"`).

***

### dateOrder?

> `optional` **dateOrder**: `string`

Defined in: [src/base/formatting.ts:34](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L34)

Token order for parsing ambiguous numeric dates: `"dmy"`, `"mdy"`, or `"ymd"`.

***

### dateSeparator?

> `optional` **dateSeparator**: `string`

Defined in: [src/base/formatting.ts:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L30)

Character separating date parts (e.g. `"/"` or `"."`).

***

### dateTimeFormat?

> `optional` **dateTimeFormat**: `string`

Defined in: [src/base/formatting.ts:36](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L36)

Default combined date+time format string (e.g. `"dd/MM/yyyy HH:mm:ss"`).

***

### dayNames?

> `optional` **dayNames**: `string`[]

Defined in: [src/base/formatting.ts:55](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L55)

Full day names starting with Sunday — 7 entries.

***

### firstDayOfWeek?

> `optional` **firstDayOfWeek**: `number`

Defined in: [src/base/formatting.ts:53](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L53)

Index of the first day of the week (`0` = Sunday, `1` = Monday).

***

### longDateFormat?

> `optional` **longDateFormat**: `string`

Defined in: [src/base/formatting.ts:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L41)

Long date pattern of the culture (e.g. `"dddd, MMMM d, yyyy"`), used by the `"D"` format of [formatDate](../functions/formatDate.md).
Unlike [dateFormat](#dateformat), it is the pattern of the culture itself, with the order of the words of its language.

***

### minimizedDayNames?

> `optional` **minimizedDayNames**: `string`[]

Defined in: [src/base/formatting.ts:59](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L59)

Two-letter day names (e.g. `"Su"`, `"Mo"`). — 7 entries.

***

### monthDayFormat?

> `optional` **monthDayFormat**: `string`

Defined in: [src/base/formatting.ts:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L43)

Month and day pattern of the culture (e.g. `"MMMM d"`, or `"d MMMM"` in many languages), used by the `"M"` format of [formatDate](../functions/formatDate.md).

***

### monthGenitiveNames?

> `optional` **monthGenitiveNames**: `string`[]

Defined in: [src/base/formatting.ts:69](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L69)

Full month names in the genitive case, used by [formatDate](../functions/formatDate.md) instead of [monthNames](#monthnames) when the
format also has a day number (`d` or `dd`), as .NET does, e.g. "17 listopada" instead of "17 listopad" in
Polish. Not set when they are the same as the month names, which they are in most languages.

***

### monthNames?

> `optional` **monthNames**: `string`[]

Defined in: [src/base/formatting.ts:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L61)

Full month names starting with January — 12 entries plus a trailing empty slot for compatibility.

***

### pmDesignator?

> `optional` **pmDesignator**: `string`

Defined in: [src/base/formatting.ts:49](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L49)

Designator for PM hours (used with `t`/`tt` tokens).

#### Default Value

`"PM"`.

***

### shortDayNames?

> `optional` **shortDayNames**: `string`[]

Defined in: [src/base/formatting.ts:57](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L57)

Abbreviated day names (e.g. `"Sun"`, `"Mon"`). — 7 entries.

***

### shortMonthGenitiveNames?

> `optional` **shortMonthGenitiveNames**: `string`[]

Defined in: [src/base/formatting.ts:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L71)

Abbreviated month names in the genitive case, see [monthGenitiveNames](#monthgenitivenames). Not set when they are the same as [shortMonthNames](#shortmonthnames).

***

### shortMonthNames?

> `optional` **shortMonthNames**: `string`[]

Defined in: [src/base/formatting.ts:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L63)

Abbreviated month names (e.g. `"Jan"`, `"Feb"`). — 12 entries plus a trailing empty slot.

***

### timeSeparator?

> `optional` **timeSeparator**: `string`

Defined in: [src/base/formatting.ts:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L51)

Character separating time parts.

#### Default Value

`":"`.

***

### yearMonthFormat?

> `optional` **yearMonthFormat**: `string`

Defined in: [src/base/formatting.ts:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L45)

Year and month pattern of the culture (e.g. `"MMMM yyyy"`), used by the `"Y"` format of [formatDate](../functions/formatDate.md).
