# DisplayFormatAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets the display format for a column. This has no effect on editors! It is only for Display, "NOT Editing". For editing, you have to change UI culture.

Display format strings are specific to column data and formatter type.

If column is a Date or DateTime column, its default formatter accepts custom DateTime format strings like "dd/MM/yyyy". We don't suggest setting DisplayFormat for dates explicitly, use UI culture setting in Web.config unless a column has to display date/time in a different order than the default. You may also use following standard format strings: - "d": "dd/MM/yyyy" where DMY order changes based on current UI culture. - "g": "dd/MM/yyyy HH:mm" where DMY order changes based on current UI culture. - "G": "dd/MM/yyyy HH:mm:ss" where DMY order changes based on current UI culture. - "D": the long date pattern of the current culture, e.g. "dddd, MMMM d, yyyy". - "M": the month and day pattern of the current culture, e.g. "MMMM d". - "Y": the year and month pattern of the current culture, e.g. "MMMM yyyy". - "s": "yyyy-MM-ddTHH:mm:ss" ISO sortable date time format. - "u": "yyyy-MM-ddTHH:mm:ss.fffZ" ISO 8601 UTC.

If column is an integer, double or decimal it accepts .NET custom numeric format strings like "#,##0.00", "0.#"

```csharp
[AttributeUsage(AttributeTargets.All)]
public class DisplayFormatAttribute : Attribute
```

| parameter | description |
| --- | --- |
| value | The value. |

## Public Members

| name | description |
| --- | --- |
| [DisplayFormatAttribute](DisplayFormatAttribute/DisplayFormatAttribute.md)(…) | Sets the display format for a column. This has no effect on editors! It is only for Display, "NOT Editing". For editing, you have to change UI culture. |
| [Value](DisplayFormatAttribute/Value.md) { get; } | Gets the display format value. |

## Remarks

public class SomeColumns { [DisplayFormat("d")] public DateTime DateWithCultureDMYOrder { get; set; } [DisplayFormat("dd/MM/yyyy")] public DateTime DateWithConstantDMYOrder { get; set; } [DisplayFormat("g")] public DateTime DateTimeToMinWithCultureDMYOrder { get; set; } [DisplayFormat("dd/MM/yyyy HH:mm")] public DateTime DateTimeToMinConstantDMYOrder { get; set; } [DisplayFormat("G")] public DateTime DateTimeToSecWithCultureDMYOrder { get; set; } [DisplayFormat("dd/MM/yyyy HH:mm:ss")] public DateTime DateTimeToSecWithConstantDMYOrder { get; set; } [DisplayFormat("s")] public DateTime SortableDateTime { get; set; } [DisplayFormat("u")] public DateTime ISO8601UTC { get; set; } [DisplayFormat("#,##0.00")] public Decimal ShowTwoZerosAfterDecimalWithGrouping { get; set; } [DisplayFormat("0.00")] public Decimal ShowTwoZerosAfterDecimalNoGrouping { get; set; } }

Initializes a new instance of the [`DisplayFormatAttribute`](./DisplayFormatAttribute.md) class.

## See Also

* **Source:** *[DisplayFormatAttribute.cs](https://github.com/serenity-is/Serenity/blob/57fcdff93bb631e41a5563937cceee16300565d9/src/core/ComponentModel/Columns/Formatting/DisplayFormatAttribute.cs)*