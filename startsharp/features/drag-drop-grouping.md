# Drag & Drop Grouping

Users can group a grid by any of its columns, by dragging the header of the column into the grouping panel above the headers,
or with *Group by This Column* in the menu of the header. They can group by more than one column, and change the order of the
groups by dragging them in the panel. The grouping is saved with the other settings of the grid.

![An orders grid grouped by country and city](img/draggable-grouping.png)

The groups also have the [summaries](customizable-summaries.md) of the columns.

## Initial Groups

Add the `[GroupOrder]` attribute to the columns that the grid is grouped by when it opens:

```cs
public class OrderColumns
{
    [GroupOrder(1)]
    public string ShipCountry { get; set; }

    [GroupOrder(2)]
    public string ShipCity { get; set; }
}
```

A user who changes the groups gets their own choice the next time.

## Adding It to Grids

The `DraggableGroupingMixin` of Pro.Extensions does this. The StartSharp template adds it to all the entity grids, except the
grid editors, in `Modules/Common/script-init/autoregister-init.ts`:

```ts
DraggableGroupingMixin.enableAutoRegister(args => {
    if (!shouldAutoRegister(args)) return;

    // hide panel when there are no grouped columns
    args.options.showPanelWhenNoGroups = false;
});
```

With `showPanelWhenNoGroups` off, the panel is not there until the grid is grouped, so users group by the first column from the
menu of its header. A grid changes the options, or leaves the grouping out, in its `autoRegisteringPlugin` method:

```ts
protected override autoRegisteringPlugin(args: AutoRegisterArgs<any>) {
    super.autoRegisteringPlugin(args);
    if (args.pluginType === DraggableGroupingMixin)
        args.options.showPanelWhenNoGroups = true; // or args.cancel = true
}
```

| Option | What it does |
| --- | --- |
| `showPanelWhenNoGroups` | Shows the panel when the grid is not grouped too. True by default, the template turns it off. |
| `showGroupName` | Shows the name of the column before the value on the rows of the groups. |
| `collapsed` | Collapses the groups at first. True by default. |
| `displayTotalsRow` | Where the totals of a group are: `"groupheader"` for the row of the group, `true` for a row of their own, `false` for nowhere. |
| `getCount` | Gives the number that is shown for a group. |

## Grouping in Code

To add it to a grid that doesn't have it, or to set the groups in code, create it in the grid. The one that you create replaces
the one the template would add:

```ts
import { DraggableGroupingMixin } from "@serenity-is/pro.extensions";

export class DragDropGroupingGrid extends OrderGrid {

    protected override initSleekGrid() {
        super.initSleekGrid();

        const groupingMixin = new DraggableGroupingMixin({ grid: this });
        groupingMixin.plugin.setDroppedGroups(["ShipCountry", "ShipCity"]);
    }

    protected override gridPersistenceFlags() {
        // the groups are set in code here, so the ones that were saved are not restored
        return { groupColumns: false };
    }

    protected override markupReady() {
        super.markupReady();

        // expand the countries and the cities at first
        this.view.expandAllGroups(0);
        this.view.expandAllGroups(1);
    }
}
```

See the *Drag & Drop Grouping* page under *Samples / Grid Display* for a running example.
