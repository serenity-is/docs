# Expandable Row Details

The rows of a grid can be expanded to show details under them, e.g. the lines, the totals and the address of an
order. A button at the start of each row opens and closes its details.

<video alt="An order of the order grid expanded, with its lines, totals and shipping address under its row" controls preload="metadata" poster="img/row-details-poster.webp" data-scene="img/row-details.scene.json">
  <source src="img/row-details.mp4" type="video/mp4" />
</video>

It is the `RowDetailsMixin` of Pro.Extensions. The Orders page of the Northwind sample in StartSharp uses it, see
`ProOrderGrid.tsx` and `OrderRowDetails.tsx`. The **Infinite & Virtual Scroll** page under Advanced Samples / Grids shows the same
grid with a switch between the paged, infinite scroll and virtual scroll views.

## Adding Details to a Grid

New StartSharp projects enable the mixin for all grids in `Modules/Common/script-init/autoregister-init.ts`:

```ts
RowDetailsMixin.enableAutoRegister(args => {
    shouldAutoRegister(args);
});
```

A grid only gets the mixin, and the column of its buttons, when it gives a `render` function. It does that in its
`autoRegisteringPlugin` method:

```tsx
import { RowDetailsMixin, type RowDetailsMixinOptions } from "@serenity-is/pro.extensions";

export class OrderGrid extends EntityGrid<OrderRow> {

    protected override autoRegisteringPlugin(args: AutoRegisterArgs): void {
        super.autoRegisteringPlugin(args);

        if (args.pluginType === RowDetailsMixin) {
            const options = args.options as Partial<RowDetailsMixinOptions<OrderRow>>;
            options.render = order => <div>Shipped to {order.ShipCity}, {order.ShipCountry}</div>;
        }
    }
}
```

Without auto registration, create the mixin after the grid is initialized, e.g. in the constructor of a grid that
does not defer its initialization, or in `afterInit`:

```ts
new RowDetailsMixin({ grid: this, render: order => ... });
```

## Loading the Details

`render` gets the record of the row, and returns an element, a document fragment or a text. It may also return a
promise, so it can be an `async` function that calls a service first:

```tsx
export async function OrderRowDetails(order: OrderRow): Promise<HTMLElement> {
    const response = await OrderService.Retrieve({
        EntityId: order.OrderID,
        IncludeColumns: ["DetailList"]
    });

    return <table>
        {response.Entity.DetailList.map(line => <tr>
            <td>{line.ProductName}</td>
            <td>{line.Quantity}</td>
        </tr>)}
    </table> as HTMLElement;
}
```

The row opens when the promise is resolved, at its final height, so the rows below move only once. Until then the
button of the row is dimmed, and a second click cancels.

`render` is called when a row is expanded, and again when the grid loads a new copy of its record, e.g. after a
refresh. Call `invalidate(id)` of the mixin to render the details of a record again yourself, or `invalidate()` for
all the expanded ones, e.g. after you change a record in place.

The content that `render` returns belongs to the mixin, which disposes it, with any widgets in it, when the details
are discarded. Return new content each time, not a cached element.

The second argument of `render` has the `grid`, the `id` of the record and the `mixin`, e.g. to collapse the row from
a button in its details.

## Options

| Option | Default | |
|---|---|---|
| `render` | | Returns the details of a row, see above. Required. |
| `canExpand` | | A function that returns `false` for the records that have no details. Their rows have no button. |
| `estimatedHeight` | `160` | The height of the details in pixels before they are measured, or a function that returns it for a record. Only used where they can't be measured in advance. |
| `single` | `false` | Whether expanding a row collapses the others. |
| `column` | `true` | Whether the mixin adds the column of the buttons when the grid has none. |
| `keyboard` | `true` | Whether the keys below work. |
| `icon` | an angle | The icon of the button, which turns a quarter when the row is expanded. |
| `expanded` | | The ids of the records that are expanded at the start. |
| `onToggle` | | Called with the record and `true` or `false` after a row is expanded or collapsed. |

`RowDetailsMixin.defaults` has the defaults of `estimatedHeight`, `single`, `column`, `keyboard` and `icon` for all
grids.

## Keyboard

The keys are the ones of the group rows:

- **+** expands the active row, and **-** collapses it.
- **Space** toggles it. In a grid with row check boxes, Space checks the row instead, as before.
- **Enter** and **Space** toggle the row when its button has the focus.

The keys are left alone while a cell is edited, on a cell that can be edited in place, and in a grid that selects
cells instead of rows.

## Using the Mixin from Code

`RowDetailsMixin.tryGetInstance(grid)` returns the mixin of a grid, which has these methods. They take a record or
its id:

| Method | |
|---|---|
| `expand(id)`, `collapse(id)`, `toggle(id)` | Expand or collapse the row of a record. |
| `collapseAll()` | Collapses all rows. |
| `isExpanded(id)`, `getExpandedIds()` | Tell which rows are expanded. |
| `invalidate(id?)` | Renders the details again. |
| `createToggleButton(item)` | Creates the button of a row, to show it in a cell of your own. |

The column of the buttons is the first one by default. To place it yourself, add
`RowDetailsMixin.createExpandColumn()` to the columns of the grid, e.g. in `createColumns`. To have no such column,
set `column: false` and put the button of `createToggleButton` in the formatter of one of your columns.

## How It Works

All rows of a grid have the same height, which is what keeps scrolling fast with many rows. So the details of a row
take a number of whole rows: one row as tall as that number of rows, followed by hidden rows that fill the rest.
The number comes from the measured height of the details, and is corrected when their size changes later.

What follows from this:

- The details are not records. They are not selected, counted or striped, and they follow their record when
  the grid is sorted, filtered or grouped.
- A row stays expanded while its record is in the grid, also across refreshes. The details of a record that is filtered
  out show again when it comes back.
- With the `bodyScroller` option of the grid, which the StartSharp template turns on, the details span the whole
  width of the grid, over the pinned columns. Without it they are in the part between the pinned columns.
- The cards of a [card view](card-view-react.md) do not show the details.
- Rows that are frozen at the top or the bottom of the grid (its `frozenRows` option) are not supported.

## Infinite and Virtual Scroll

The mixin works with the default view of the grids, with `InfiniteScrollView` and with `VirtualScrollView`.

A virtual scroll view loads only the rows near the viewport, which has two effects:

- A row that is scrolled far away keeps its details, also when its record is released from memory.
- After the rows are replaced, e.g. by a sort or a filter, only the rows whose records are among the newly loaded ones
  stay expanded.
