# Card View

A card view shows the rows of a grid as cards, in the design you give them, instead of its table. Users switch between
**Table** and **Cards**, and a grid can show the cards on its own on narrow screens, e.g. on a phone.

> thanks a lot to Brainweber Inc. for sponsoring this feature and letting us share it with community

![Card View](img/card-view.png)

## Writing a Card View

A card view is a class that derives from `CardView`. It tells which fields it needs, and renders the card of a row:

```tsx
import { CardView, type CardViewContext } from "@serenity-is/pro.extensions";
import type { CustomerRow } from "../../ServerTypes/Northwind";
import { nsNorthwind } from "../../ServerTypes/Namespaces";

export class CustomerCardView extends CardView<{}, CustomerRow> {
    static override[Symbol.typeInfo] = this.registerRecordView(nsNorthwind);

    override getFields() {
        return ["CustomerID", "CompanyName", "ContactName", "ContactTitle", "Country", "City"];
    }

    protected renderCard(item: CustomerRow, ctx: CardViewContext<CustomerRow>) {
        return <div class="customer-card">
            <a class="link" role="button" onClick={() => (ctx.host as any)["editItem"](item)}>
                <b>{ctx.formatted("CompanyName")}</b>
            </a>
            <div>{item.ContactName}, {item.ContactTitle}</div>
            <div>{item.City}, {item.Country}</div>
        </div> as HTMLElement;
    }
}
```

- The grid loads the fields of `getFields` while it shows the cards, even when their columns are hidden.
- `ctx.formatted` gives a field as the grid shows it, with the formatter of its column, and `ctx.text` gives its text.
- `ctx.host` is the grid, e.g. to open the dialog of a row.

## Adding It to a Grid

The build generates an attribute for the class, so you write no server side code for it. Put it on the columns class of the
grid:

```cs
[ColumnsScript("Northwind.Customer")]
[BasedOnRow(typeof(CustomerRow), CheckNames = true)]
[CustomerCardView(Below = "md")]
public class CustomerColumns
{
    // ...
}
```

| Option of the attribute | What it does |
| --- | --- |
| `Below` | Shows the cards on the screens narrower than a Bootstrap breakpoint, e.g. `"md"`, or than a width in pixels. |
| `Default` | Opens the grid with the cards on any screen. |
| `HideSwitch` | Hides the switch, so the grid only follows the width of the screen. |
| `SwitchPlacement` | Where the switch is: as close to the table as the grid allows (default), or in the title, the quick filters or the toolbar. |

The view that a user chooses is saved with the settings of the grid, separately for the narrow and the wide screens when the
grid has a `Below` width.

The grid needs no code. The template adds the `CardViewMixin` to the grids whose columns class has a card view, in
`Modules/Common/script-init/autoregister-init.ts`.

## What the Cards Have

- A checkbox, and *Select all*, when the rows of the grid can be checked, e.g. with a `[RowSelectionColumn]` in its columns.
- The button of the row actions menu, when the grid has the `RowActionsMixin`.
- A menu that sorts by the columns of the grid, as the cards have no headers to click.

See [Card View Controls](../../framework/grid-columns.md#card-view-controls-startsharp) for the details of these.

## Creating the Mixin Yourself

You can also create the `CardViewMixin` in the grid, e.g. for the options that the attribute doesn't have. It takes the card view
as its `view` option, or a `renderItem` function:

```tsx
import { CardViewMixin } from "@serenity-is/pro.extensions";

export class CustomerGrid extends EntityGrid<CustomerRow> {

    protected override initSleekGrid() {
        super.initSleekGrid();

        new CardViewMixin({
            grid: this,
            below: "md",
            renderItem: item => <div class="customer-card"><b>{item.CompanyName}</b></div>
        });
    }
}
```

`renderItem` returns an HTML element, which is what the JSX of Serenity gives. It can return a *React* element too, if
`ReactDOM` is available as a global.

See the *Card View* page under *Samples / Grid Display* for a running example.
