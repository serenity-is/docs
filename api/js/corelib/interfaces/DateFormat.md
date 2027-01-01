[@serenity-is/corelib](../README.md) / DateFormat

# Interface: DateFormat

Defined in: [src/base/formatting.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts)

Locale settings for date/time formatting, mirroring .NET `DateTimeFormatInfo`.

## Remarks

Consumed by [formatDate](../functions/formatDate.md) and [parseDate](../functions/parseDate.md) via [Culture](../variables/Culture.md).

## Extended by

- [`Locale`](Locale.md)

## Properties

### amDesignator?

> `optional` **amDesignator**: `string`

Designator for AM hours (used with `t`/`tt` tokens).

#### Default Value

`"AM"`.

***

### dateFormat?

> `optional` **dateFormat**: `string`

Default date-only format string (e.g. `"dd/MM/yyyy"`).

***

### dateOrder?

> `optional` **dateOrder**: `string`

Token order for parsing ambiguous numeric dates: `"dmy"`, `"mdy"`, or `"ymd"`.

***

### dateSeparator?

> `optional` **dateSeparator**: `string`

Character separating date parts (e.g. `"/"` or `"."`).

***

### dateTimeFormat?

> `optional` **dateTimeFormat**: `string`

Default combined date+time format string (e.g. `"dd/MM/yyyy HH:mm:ss"`).

***

### dayNames?

> `optional` **dayNames**: `string`[]

Full day names starting with Sunday — 7 entries.

***

### firstDayOfWeek?

> `optional` **firstDayOfWeek**: `number`

Index of the first day of the week (`0` = Sunday, `1` = Monday).

***

### longDateFormat?

> `optional` **longDateFormat**: `string`

Long date pattern of the culture (e.g. `"dddd, MMMM d, yyyy"`), used by the `"D"` format of [formatDate](../functions/formatDate.md).
Unlike [dateFormat](#dateformat), it is the pattern of the culture itself, with the order of the words of its language.

***

### minimizedDayNames?

> `optional` **minimizedDayNames**: `string`[]

Two-letter day names (e.g. `"Su"`, `"Mo"`). — 7 entries.

***

### monthDayFormat?

> `optional` **monthDayFormat**: `string`

Month and day pattern of the culture (e.g. `"MMMM d"`, or `"d MMMM"` in many languages), used by the `"M"` format of [formatDate](../functions/formatDate.md).

***

### monthGenitiveNames?

> `optional` **monthGenitiveNames**: `string`[]

Full month names in the genitive case, used by [formatDate](../functions/formatDate.md) instead of [monthNames](#monthnames) when the
format also has a day number (`d` or `dd`), as .NET does, e.g. "17 listopada" instead of "17 listopad" in
Polish. Not set when they are the same as the month names, which they are in most languages.

***

### monthNames?

> `optional` **monthNames**: `string`[]

Full month names starting with January — 12 entries plus a trailing empty slot for compatibility.

***

### pmDesignator?

> `optional` **pmDesignator**: `string`

Designator for PM hours (used with `t`/`tt` tokens).

#### Default Value

`"PM"`.

***

### shortDayNames?

> `optional` **shortDayNames**: `string`[]

Abbreviated day names (e.g. `"Sun"`, `"Mon"`). — 7 entries.

***

### shortMonthGenitiveNames?

> `optional` **shortMonthGenitiveNames**: `string`[]

Abbreviated month names in the genitive case, see [monthGenitiveNames](#monthgenitivenames). Not set when they are the same as [shortMonthNames](#shortmonthnames).

***

### shortMonthNames?

> `optional` **shortMonthNames**: `string`[]

Abbreviated month names (e.g. `"Jan"`, `"Feb"`). — 12 entries plus a trailing empty slot.

***

### timeSeparator?

> `optional` **timeSeparator**: `string`

Character separating time parts.

#### Default Value

`":"`.

***

### yearMonthFormat?

> `optional` **yearMonthFormat**: `string`

Year and month pattern of the culture (e.g. `"MMMM yyyy"`), used by the `"Y"` format of [formatDate](../functions/formatDate.md).
