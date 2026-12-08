# ScriptCulture class
**namespace:** *[Serenity](../README.md#serenity-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Culture options that are passed to the client side.

```csharp
public class ScriptCulture
```

## Public Members

| name | description |
| --- | --- |
| [ScriptCulture](ScriptCulture/ScriptCulture.md)() | Initializes a new instance of the [`ScriptCulture`](./ScriptCulture.md) class using CurrentCulture. |
| [ScriptCulture](ScriptCulture/ScriptCulture.md)(…) | Initializes a new instance of the [`ScriptCulture`](./ScriptCulture.md) class. |
| [AmDesignator](ScriptCulture/AmDesignator.md) { get; set; } | Gets or sets the AM designator, e.g. `AM`. |
| [DateFormat](ScriptCulture/DateFormat.md) { get; set; } | Gets or sets the date format. |
| [DateOrder](ScriptCulture/DateOrder.md) { get; set; } | Gets or sets the date year-month-day ordering, e.g. `d/M/y`. |
| [DateSeparator](ScriptCulture/DateSeparator.md) { get; set; } | Gets or sets the date separator. |
| [DateTimeFormat](ScriptCulture/DateTimeFormat.md) { get; set; } | Gets or sets the date/time format. |
| [DayNames](ScriptCulture/DayNames.md) { get; set; } | Gets or sets the names of the days, starting with Sunday. |
| [DecimalSeparator](ScriptCulture/DecimalSeparator.md) { get; set; } | Gets or sets the decimal separator. |
| [FirstDayOfWeek](ScriptCulture/FirstDayOfWeek.md) { get; set; } | Gets or sets the first day of the week, 0 for Sunday, 1 for Monday. |
| [GroupSeparator](ScriptCulture/GroupSeparator.md) { get; set; } | Gets or sets the group separator. |
| [LongDateFormat](ScriptCulture/LongDateFormat.md) { get; set; } | Gets or sets the long date pattern of the culture, e.g. `dddd, MMMM d, yyyy`, which the `D` format of `formatDate` uses. |
| [MinimizedDayNames](ScriptCulture/MinimizedDayNames.md) { get; set; } | Gets or sets the shortest names of the days, starting with Sunday, e.g. `Su`. |
| [MonthDayFormat](ScriptCulture/MonthDayFormat.md) { get; set; } | Gets or sets the month and day pattern of the culture, e.g. `MMMM d`, which the `M` format of `formatDate` uses. |
| [MonthGenitiveNames](ScriptCulture/MonthGenitiveNames.md) { get; set; } | Gets or sets the names of the months in the genitive case, which a date with a day number uses, e.g. "17 listopada" in Polish, or null when they are the same as [`MonthNames`](./ScriptCulture/MonthNames.md). |
| [MonthNames](ScriptCulture/MonthNames.md) { get; set; } | Gets or sets the names of the months, 12 of them and an empty one, as in .NET. |
| [PmDesignator](ScriptCulture/PmDesignator.md) { get; set; } | Gets or sets the PM designator, e.g. `PM`. |
| [ShortDayNames](ScriptCulture/ShortDayNames.md) { get; set; } | Gets or sets the abbreviated names of the days, starting with Sunday, e.g. `Sun`. |
| [ShortMonthGenitiveNames](ScriptCulture/ShortMonthGenitiveNames.md) { get; set; } | Gets or sets the abbreviated names of the months in the genitive case, or null when they are the same as [`ShortMonthNames`](./ScriptCulture/ShortMonthNames.md). |
| [ShortMonthNames](ScriptCulture/ShortMonthNames.md) { get; set; } | Gets or sets the abbreviated names of the months, 12 of them and an empty one, e.g. `Jan`. |
| [TimeSeparator](ScriptCulture/TimeSeparator.md) { get; set; } | Gets or sets the time separator, e.g. `:`. |
| [YearMonthFormat](ScriptCulture/YearMonthFormat.md) { get; set; } | Gets or sets the year and month pattern of the culture, e.g. `MMMM yyyy`, which the `Y` format of `formatDate` uses. |

## See Also

* **Source:** *[ScriptCulture.cs](https://github.com/serenity-is/Serenity/blob/57fcdff93bb631e41a5563937cceee16300565d9/src/web/Common/ScriptCulture.cs)*