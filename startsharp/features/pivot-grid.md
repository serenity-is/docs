# Pivot Grid

> This feature is available in the **Business** and **Enterprise** editions.

`PivotGrid` summarizes records by the fields in its rows and columns, e.g. the sales by category and quarter. Users drag the fields
between the parts of the pivot to look at the same data in another way:

![The sales by category and quarter, with the list of the fields](img/pivot-grid.webp)

It is in the `Serenity.Pro.BusinessExtensions` package. See the *Samples / Grid Display / Pivot Grid* page for a working example. To show a
pivot on a dashboard without code, use the [pivot widget](dashboards.md#pivot-widget) (Enterprise).

## What Users Can Do

- Drag a field from the list to *Filters*, *Columns*, *Rows* or *Values*, between them, or back to the list to remove it. Everything is
  also in the menu of a field, so it works with the keyboard too.
- Click a field to change the interval of a date, the summary of a value (sum, average, count, distinct count, minimum, maximum), or to
  show it as a percentage of the row, the column or the grand total.
- Click a group to open or close it, and the button in a column group to show only its total.
- Click a column header to sort the rows by its values.
- Click a value to see the records behind it.
- Export the pivot to Excel or CSV, with all its rows, also the ones that are closed.

## Adding It to a Page

Point it to a list service, and to a columns class that has the titles and the formats of the fields:

```tsx
import { AggregateType, DateGroupInterval, gridPageInit } from "@serenity-is/corelib";
import { PivotGrid } from "@serenity-is/pro.businessextensions";

export default () => gridPageInit(PivotGrid, {
    class: "card flex-row",
    columnsKey: SalesPivotColumns.columnsKey,
    service: OrderDetailService.Methods.List,
    layout: {
        rows: [{ field: "ProductCategoryName" }, { field: "ProductName" }],
        columns: [{ field: "OrderDate", interval: DateGroupInterval.Year }, { field: "OrderDate", interval: DateGroupInterval.Quarter }],
        values: [{ field: "LineTotal", summary: AggregateType.Sum }],
        filters: [{ field: "OrderCustomerCountry" }]
    },
    persistenceKey: "SalesPivot"
});
```

There is nothing to write on the server: the list handlers of entities already group records for a request, with the permissions and the
filters of the service. Only the totals are sent to the browser, so it can summarize a table with many records.

Users can only add the fields that you allow. These are the columns of the columns class, or the ones in the `fields` option:

```ts
fields: ["ProductCategoryName", "OrderDate", { name: "LineTotal", title: "Revenue", summaries: [AggregateType.Sum, AggregateType.Avg] }]
```

The layout of the pages includes its styles with `@Html.LayoutCssFiles()`, which is in the StartSharp template.

### Records in the Browser

Pass the records as `items` when you already have them, with the fields they have. Call `setItems` to change them:

```ts
new PivotGrid({
    element: "#Pivot",
    items: sales,
    fields: [{ name: "Region" }, { name: "Date", kind: "date" }, { name: "Amount", kind: "number", format: "#,##0.00" }],
    layout: { rows: [{ field: "Region" }], values: [{ field: "Amount" }] }
}).init();
```

For anything else, implement the `PivotSource` interface and pass it as `source`.

### Criteria of the Page

`service` can also have what all the requests get, e.g. to only include the records of a customer:

```ts
service: { service: OrderDetailService.Methods.List, request: () => ({ EqualityFilter: { CustomerID: this.customerId } }) }
```

## Options

| Option | Meaning |
| --- | --- |
| `fieldList` | `true` shows the list of the fields, `"hidden"` only a button for it, and `false` leaves it out, so users can't rearrange them |
| `totalColumn`, `totalRow` | the totals at the end of the rows and the columns, on by default |
| `subtotals` | the totals of the row groups, on by default |
| `columnSubtotals` | a column for the total of each column group, off by default. A closed group always shows its total |
| `expandedLevels` | how many levels of the rows are open at first, none by default |
| `limits` | the most fields in each part. By default, 3 in the rows, 2 in the columns, 10 values and 10 filters |
| `topRows` | shows only the first rows by the value they are sorted by, or by the first value. The totals are still of all the rows, and a note tells it |
| `maxColumns` | the most columns, 100 by default. The totals also have the ones that are left out, and a note tells it |
| `exportName` | the name of the exported files, or `false` for no export |
| `persistenceKey` | keeps the fields a user rearranged for the next visit, in the storage of the grid settings. They are not kept without a key |
| `rows` | `false` for no records behind a value, `{ columnsKey }` for other columns in their dialog, or a function that is called instead |
| `onLayoutChange` | called after a user changes the fields or the sort |
| `onEditValue` | adds *Title, Format and Colors…* to the menu of a value, for a page where the pivot is designed. It gets the value, and a function to pass the changes to |
| `getErrorMessage` | returns the message to show for an error of the source |

Read or set the `layout` property to save it yourself, as it can be saved as JSON.

## Colors

Give a value `toneRules` to color its cells, e.g. the small ones in red and the large ones in green:

```ts
values: [{
    field: "LineTotal",
    toneRules: [
        { Condition: ToneCondition.LessThan, Value: 1000, Tone: "danger" },
        { Condition: ToneCondition.AtLeast, Value: 50000, Tone: "ok" }
    ]
}]
```

The first rule that matches gives the color: `ok`, `warn`, `danger`, `info` or `muted`. The subtotals and totals have no colors unless you set
`toneTotals`, and `toneTextOnly` colors only the text. For a value that is shown as a percentage, the limits are percentages, e.g. `25`. When a
user changes the summary of a value or how it is shown, its rules are removed, as they are for other numbers.

## Limits

- The server returns at most 5,000 groups for a level. With more of them the pivot asks for a filter or fewer fields, as partial totals would be
  misleading.
- Use a field with few different values in the columns, and the ones with many in the rows.
- An exported file can have up to 2 million cells. A pivot with few records can reach that too, when most of them have a row and a column of
  their own.
- A distinct count can't be added up from its parts, so it takes a few more requests than the other summaries.

## Loading It by Its Key

Code that can't reference the package can load the grid when it is needed, e.g. a module that also works in the other editions:

```ts
const PivotGrid = await EditorTypeRegistry.getOrLoad("Serenity.Pro.BusinessExtensions.PivotGrid");
```

The package declares the `PivotGrid` feature, so `[FeatureBarrier("PivotGrid")]` on an action makes the page and its navigation link
available only when the package is there. This needs `disableUnknown: true` in `AddApplicationPartsFeatureToggles`, which the StartSharp template
has. See [Lazy Loading Types](../../framework/ui/type-registration.md#lazy-loading-types).
