# Excel Style Filtering

The header filters let users filter a grid from the headers of its columns, as in Excel. The filter of a column lists its
distinct values, which are read from the server, so it has all of them even when the grid shows a single page. Unlike the
quick filters, it also works with the grids whose rows are in memory.

![Excel Style Filtering](img/excel-style-filters.png)

The filters of the date and number columns open with a condition instead, e.g. *is This Month* or *between 10 and 50*, with
the list of the values one click away.

## Adding It to Grids

The `HeaderFiltersMixin` of Pro.Extensions does this. The StartSharp template adds it to all the entity grids, except the
grid editors, in `Modules/Common/script-init/autoregister-init.ts`:

```ts
HeaderFiltersMixin.enableAutoRegister(args => {
    if (!shouldAutoRegister(args)) return;

    // hide filter button when column is not filtered
    args.options.showButtonWhenNotFiltered = false;
});
```

With `showButtonWhenNotFiltered` off, the headers stay clean: users open the filter from the menu of the column header, and
the filter button is only shown for the columns that are filtered.

A grid changes the options in its `autoRegisteringPlugin` method, or leaves the filters out:

```ts
protected override autoRegisteringPlugin(args: AutoRegisterArgs<any>) {
    super.autoRegisteringPlugin(args);
    if (args.pluginType === HeaderFiltersMixin)
        args.options.showButtonWhenNotFiltered = true; // or args.cancel = true
}
```

To add it to a grid that doesn't have it, e.g. a grid editor, or in a project without the auto registration, create it in the
grid:

```ts
import { HeaderFiltersMixin } from "@serenity-is/pro.extensions";

export class OrderGrid extends EntityGrid<OrderRow> {

    protected override initSleekGrid() {
        super.initSleekGrid();

        new HeaderFiltersMixin({ grid: this });
    }
}
```

## Options

| Option | What it does |
| --- | --- |
| `showButtonWhenNotFiltered` | Shows the filter button in the headers of the columns that are not filtered too. True by default, the template turns it off. |
| `useConditions` | Opens the filters of the date and number columns with a condition. True by default. |
| `getFilterType` | Returns the kind of the filter of a column, e.g. to turn it off for one. |
| `getFilterValues` | Gives the values of a column, instead of reading them from the server. They keep the order that you give them in. |
| `getFilterText` | Gives the text of a value in the list. |
| `useColumnFormatter` | Shows the values with the formatter of the column. True by default. |
| `useNotInThreshold` | When more values than this are checked, and fewer are not, the request excludes the unchecked values instead of listing the checked ones. 20 by default. |

In a grid with the [query bar](grid-query-bar.md), the header filters write their conditions into the query, see
[Filter Dialog and Header Filters](grid-query-bar.md#filter-dialog-and-header-filters).
