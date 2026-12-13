# Customizable Summaries

Users can choose what a grid shows in the footer of a numeric column: the sum, average, minimum or maximum of its values. They
click the footer of the column, or use the menu of its header. The choice is saved with the other settings of the grid.

![Customizable Summaries](img/customizable-summaries.png)

The summaries also work with [grouping](drag-drop-grouping.md), where each group has its own:

![A products grid grouped by supplier and category, with the totals on the rows of the groups](../../release-notes/img/10.8.0/grouped-grid-totals.png)

## Default Summaries

A numeric column shows its sum, except the keys and the fields that come from another table, which have no summary, like the
columns of the other types. Use the `[SummaryType]` attribute in the columns class to change it:

```cs
public class ProductColumns
{
    [SummaryType(SummaryType.Avg)]
    public decimal UnitPrice { get; set; }

    [SummaryType(SummaryType.Sum)]
    public short UnitsInStock { get; set; }

    // users can't choose a summary for this column
    [SummaryType(SummaryType.Disabled)]
    public short ReorderLevel { get; set; }
}
```

`SummaryType.None` shows no summary until the user chooses one.

## Adding It to Grids

The `CustomSummaryMixin` of Pro.Extensions does this. The StartSharp template adds it to all the entity grids, except the grid
editors, in `Modules/Common/script-init/autoregister-init.ts`:

```ts
CustomSummaryMixin.enableAutoRegister(args => {
    if (!shouldAutoRegister(args)) return;

    // hide footer when there are no summaries
    args.options.showFooterWhenNoSummaries = false;
});
```

With `showFooterWhenNoSummaries` off, a grid has no footer until one of its columns has a summary, so users choose the first
one from the menu of the column header. The option is true by default.

A grid changes the options, or leaves the summaries out, in its `autoRegisteringPlugin` method:

```ts
protected override autoRegisteringPlugin(args: AutoRegisterArgs<any>) {
    super.autoRegisteringPlugin(args);
    if (args.pluginType === CustomSummaryMixin)
        args.options.showFooterWhenNoSummaries = true; // or args.cancel = true
}
```

To add it to a grid that doesn't have it, or in a project without the auto registration, create it in the grid:

```ts
import { CustomSummaryMixin } from "@serenity-is/pro.extensions";

export class ProductGrid extends EntityGrid<ProductRow> {

    protected override initSleekGrid() {
        super.initSleekGrid();

        new CustomSummaryMixin({ grid: this });
    }
}
```
