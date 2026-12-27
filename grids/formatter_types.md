# Formatter Types

Formatters control how cell values are rendered in a grid column. They receive a `FormatterContext` and return a string, a DOM node, or a fragment.

## The FormatterContext

A formatter is a function (or an object with a `format` method) that receives a `FormatterContext`:

```ts
interface FormatterContext<TItem = any> {
    value?: any;                 // the cell value
    row?: number;                // the row index
    cell?: number;               // the column index
    column?: Column<TItem>;      // the column definition
    item?: TItem;                // the row item
    grid?: ISleekGrid;           // the grid instance
    enableHtmlRendering: boolean; // whether HTML strings are allowed
    escape(value?: any): string; // HTML-escapes a value
    sanitizer: (dirtyHtml: string) => string; // sanitizes HTML
    purpose?: "auto-width" | "excel-export" | "pdf-export" | "print" | "header-filter" | ...;
    addClass?: string;           // extra classes for the cell
    addAttrs?: { [key: string]: string }; // extra attributes for the cell
    tooltip?: string;            // title attribute for the cell
}
```

### HTML Rendering and XSS Safety

By default `enableHtmlRendering` is `false`, which means a formatter should return plain text — the result is set via `textContent`, and `escape()` is a no-op. When `enableHtmlRendering` is `true`, a formatter may return HTML strings, but should use `ctx.escape()` to avoid script injection:

```ts
format(ctx) {
    return `<a href="${ctx.escape(ctx.value)}">${ctx.escape(ctx.value)}</a>`;
}
```

When writing formatters with JSX, values are escaped automatically, so you don't need `ctx.escape()`:

```tsx
format(ctx) {
    return <a href={ctx.value}>{ctx.value}</a>;
}
```

### Elements in Cells

The grid only has the rows in view on the page, so it calls your formatter again when a row is scrolled back. It cleans up the
elements of a row that goes away: signals and listeners that JSX set on them stop working.

So create a new element each time. If you need to keep one, e.g. as it was expensive to create, set `keepNodeAttribute` on it. The grid
then leaves it alone, and you clean it up when you don't need it anymore:

```tsx
import { invokeDisposingListeners } from "@serenity-is/domwise";
import { keepNodeAttribute } from "@serenity-is/sleekgrid";

const charts = new Map<number, HTMLElement>();

format(ctx) {
    let chart = charts.get(ctx.item.Id);
    if (!chart) {
        charts.set(ctx.item.Id, chart = createChart(ctx.item));
        chart.setAttribute(keepNodeAttribute, "");
    }
    return chart;
}

// when the grid is destroyed
charts.forEach(chart => invokeDisposingListeners(chart, { descendants: true }));
```

### Header Filter Values

StartSharp header filters use the formatter to show distinct values. When `ctx.purpose` is `"header-filter"`,
return plain text instead of e.g. an icon or a link, and don't count on the other fields of `ctx.item`, as the filter only
has the values of its column:

```ts
if (ctx.purpose === "header-filter")
    return ctx.escape(ctx.value ?? "");
```

## Built-in Formatters (corelib)

These formatters are registered in `@serenity-is/corelib` and are typically applied via formatter attributes on columns:

| Formatter | Description |
| --- | --- |
| [UrlFormatter](../api/js/corelib/classes/UrlFormatter.md) | Renders a value as a hyperlink. |
| [DateFormatter](../api/js/corelib/classes/DateFormatter.md) | Formats a date value. |
| [DateTimeFormatter](../api/js/corelib/classes/DateTimeFormatter.md) | Formats a date-time value. |
| [EnumFormatter](../api/js/corelib/classes/EnumFormatter.md) | Renders an enum value as its localized text. |
| [NumberFormatter](../api/js/corelib/classes/NumberFormatter.md) | Formats a number with a display format. |
| [BigIntFormatter](../api/js/corelib/classes/BigIntFormatter.md) | Formats big integer values, including values outside the JavaScript safe integer range, without losing precision. |
| [BooleanFormatter](../api/js/corelib/classes/BooleanFormatter.md) | Renders a boolean as localized true/false text. |
| [CheckboxFormatter](../api/js/corelib/classes/CheckboxFormatter.md) | Renders a boolean as a check mark, or a checkbox where it can be edited. See [below](#checkbox-formatter). |
| [FileDownloadFormatter](../api/js/corelib/classes/FileDownloadFormatter.md) | Renders a file download link. |
| [MinuteFormatter](../api/js/corelib/classes/MinuteFormatter.md) | Formats a minute value as hours:minutes. |

### Checkbox Formatter

Boolean columns have this formatter by default. A cell that can't be edited shows a check mark for `true` and nothing for `false`, so it doesn't
look like it can be clicked. Its tooltip, which screen readers read too, is *Yes* or *No*.

In a grid with inline editing, the cells that can be edited show a checkbox. The grid decides it for each cell, so a read-only column, or a row
the user can't edit, has check marks.

A check mark reads as something good. When `true` is not good news, give the column an icon or a text of its own:

```cs
[CheckboxFormatter(TrueIcon = "fa-ban text-muted", TrueText = "Discontinued", FalseIcon = "")]
public bool Discontinued { get; set; }
```

If your own click handler changes the value, without inline editing, the grid can't know it. Set `ShowCheckbox` to always have a checkbox:

```cs
[CheckboxFormatter(ShowCheckbox = true)]
public bool IsActive { get; set; }
```

`ShowCheckbox = false` shows check marks in all the cells. In your own formatters, use `ctx.grid.isCellEditable(ctx.row, ctx.cell)` to look
different in a cell that can't be edited.

### Enum Select Formatter

`EnumSelectFormatter` from Serenity.Extensions renders an editable enum selection. Its server attribute can take the
enum or `StringEnum` type instead of a hand-written key:

```cs
[EnumSelectFormatter(typeof(MeetingAttendeeType), AllowClear = false)]
public MeetingAttendeeType AttendeeType { get; set; }
```

The constructor resolves the enum key, including inferred keys. The formatter uses the text keys and descriptions of
the members, like `EnumEditor`.

## Built-in Formatters (SleekGrid)

SleekGrid also ships function formatters that take a `FormatterContext` directly:

| Formatter | Description |
| --- | --- |
| [PercentCompleteFormatter](../api/js/sleekgrid/functions/PercentCompleteFormatter.md) | Renders a percent value as bold colored text. |
| [PercentCompleteBarFormatter](../api/js/sleekgrid/functions/PercentCompleteBarFormatter.md) | Renders a percent value as a colored bar. |
| [YesNoFormatter](../api/js/sleekgrid/functions/YesNoFormatter.md) | Renders a boolean as "Yes"/"No". |
| [CheckBoxFormatter](../api/js/sleekgrid/functions/CheckBoxFormatter.md) | Renders a boolean as a checkbox icon. |
| [CheckmarkFormatter](../api/js/sleekgrid/functions/CheckmarkFormatter.md) | Renders a boolean as a checkmark icon. |

## URLFormatter

This formatter lets you put a link with a URL to a grid column.

It takes optional arguments below:

<table>
<tr><th>Option Name</th><th>Description</th></tr>
<tr><td>UrlFormat</td><td><p>This is the format of URL. A sample would be "<i>https://www.example.com/{0}</i>" where <i>{0}</i> is the UrlProperty value.</p><p>If no format is specified, link will be the value of UrlProperty as is.</p><p>If your URL format starts with "~/", it will be resolved to application root. For example, if format is "~/upload/{0}" and your application runs at "localhost:3045/mysite", resulting URL will be "/mysite/upload/xyz.png".</p></td></tr>
<tr><td>UrlProperty</td><td><p>This is name of the property that will be used to determine link URL.</p>
<p>If not specified, it is the name of the column that this formatter is placed on.</p><p>If UrlProperty value starts with "~/" it will be resolved like UrlFormat.</p></td></tr>
<tr><td>DisplayFormat</td><td><p>This is the display text format of link. A sample would be "<i>click to open {0}</i>" where <i>{0}</i> is the DisplayProperty value.</p><p>If no format is specified, link will be the value of DisplayProperty as is.</p></td></tr>
<tr><td>DisplayProperty</td><td><p>This is name of the property that will be used to determine link text.</p>
<p>If not specified, it is the name of the column that this formatter is placed on.</p></td></tr>
<tr><td>Target</td><td><p>This is the target of the link. Use "_blank" to open links in a new tab.</p></td></tr>
</table>

## Custom Formatters

A custom formatter is a class that implements `Formatter` (a `format(ctx)` method) and registers with `formatterTypeInfo`:

```ts
import { FormatterContext, FormatterResult } from "@serenity-is/sleekgrid";
import { formatterTypeInfo, registerType } from "@serenity-is/corelib";

export class MyFormatter implements Formatter {
    static [Symbol.typeInfo] = formatterTypeInfo("MyApp.MyFormatter");
    static { registerType(this); }

    format(ctx: FormatterContext): FormatterResult {
        return ctx.value ? "Yes" : "No";
    }
}
```

See [Type Registration](../framework/ui/type-registration.md) for details.

You can also assign a formatter directly to a column in `createColumns()`:

```tsx
protected override createColumns() {
    const columns = new UserColumns(super.createColumns());
    columns.Email && (columns.Email.format = ctx => ctx.value ?
        <a href={`mailto:${ctx.value}`}>{ctx.value}</a> : "");
    return columns.valueOf();
}
```

## See Also

- [FormatterContext (API reference)](../api/js/sleekgrid/interfaces/FormatterContext.md) — the formatter context.
- [FormatterBase (API reference)](../api/js/corelib/classes/FormatterBase.md) — the corelib formatter base class.
- [Type Registration](../framework/ui/type-registration.md) — registering formatter types.
- [Creating and Configuring Grids](creating-grids.md) — assigning formatters to columns.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.



