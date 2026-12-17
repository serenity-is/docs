# Row Actions

A grid can offer actions for its records in two places: a menu on each row, and a bar that appears when you check some rows.
You need neither a column of icons nor a toolbar full of buttons.

Both are enabled for the entity grids of a StartSharp application in `autoregister-init.ts`. A grid shows them once its
class gives the actions.

## The Menu of a Row

Each row gets a `⋯` button that opens a menu, e.g. to open, ship or delete an order.

<video alt="The menu of actions of a row in the Northwind orders grid" controls preload="metadata" poster="img/row-actions-menu-poster.webp" data-scene="img/row-actions-menu.scene.json">
  <source src="img/row-actions-menu.mp4" type="video/mp4" />
</video>

A grid class gives the actions in the `autoRegisteringPlugin` method:

```ts
import { EntityGrid, type AutoRegisterArgs } from "@serenity-is/corelib";
import { RowActionsMixin, type RowActionsMixinOptions } from "@serenity-is/pro.extensions";

export class OrderGrid extends EntityGrid<OrderRow> {
    // ...

    protected override autoRegisteringPlugin(args: AutoRegisterArgs<any>) {
        super.autoRegisteringPlugin(args);

        if (args.pluginType !== RowActionsMixin)
            return;

        (args.options as RowActionsMixinOptions<OrderRow>).actions = [{
            title: "Open",
            icon: "fa-pencil",
            onClick: order => this.editItem(order.OrderID)
        }, {
            title: "Mark as shipped",
            icon: "fa-truck",
            visible: order => !order.ShippedDate,
            onClick: order => this.markShipped(order.OrderID)
        }, {
            title: "Delete…",
            icon: "fa-trash",
            kind: "danger",
            separator: true,
            onClick: order => this.deleteOrder(order.OrderID)
        }];
    }
}
```

The menu opens:

- with the button of the row,
- with a right click on the row,
- with **Shift+F10** or the context menu key on the active row,
- with a long press on a touch screen, when you set `longPress`.

The browser still shows its own menu for a right click on a link, an input or a selected text, and for **Shift** + right click.

### Action Options

| Option | Description |
| --- | --- |
| `title` | The text, or a function that returns it for the row. |
| `icon` | The icon, e.g. `fa-truck`. |
| `hint` | The tooltip. |
| `kind` | `"danger"` shows the action in red. |
| `separator` | Shows a line above the action. |
| `visible` | Tells whether the row has the action. |
| `disabled` | Tells whether the action is disabled for the row. |
| `action` | A key for the action, e.g. to find it in tests. |
| `onClick` | Called with the row and the event. |

Use the `getActions` option of the mixin instead of `actions` to return a different list for each row. A row without any
action gets no menu.

### Menu Options

| Option | Default | Description |
| --- | --- | --- |
| `buttonVisibility` | `"auto"` | `"always"` shows the buttons of all rows, and `"hover"` only the one of the row under the pointer. `"auto"` is `"always"` on a touch screen, and `"hover"` on the others. |
| `column` | `true` | `false` leaves out the column of the buttons, so the menu only opens in the other ways. |
| `position` | `"end"` | The side of the grid that the column is pinned to. |
| `contextMenu` | `true` | Whether a right click opens the menu. |
| `longPress` | `false` | Whether a long press opens it on a touch screen. |
| `keyboard` | `true` | Whether the keyboard opens it. |
| `icon` | `⋯` | The icon of the button. |
| `label` | | The accessible name of the button, which can depend on the row. |

Set an option for all grids with `defaults`, e.g. in `script-init.ts`:

```ts
// keep the menu of the browser for a right click
RowActionsMixin.defaults.contextMenu = false;
```

### Placing the Column

The column of the buttons is added to the end of the grid and pinned there. To place it yourself, add a property named
`RowActions` to the columns class:

```cs
[RowActionsColumn, PinToEnd]
public string RowActions { get; set; }
```

## The Bar of the Checked Rows

A grid with check boxes shows a bar below its rows while some are checked. It tells how many are checked, has a button that
clears them, and offers the actions you give.

<video alt="The Northwind orders grid with check boxes and the bar of the checked orders" controls preload="metadata" poster="img/row-actions-checked-poster.webp" data-scene="img/row-actions-checked.scene.json">
  <source src="img/row-actions-checked.mp4" type="video/mp4" />
</video>

First add the column of the check boxes to the columns class. The property must be named `RowSelection`:

```cs
[RowSelectionColumn, PinToStart]
public string RowSelection { get; set; }
```

Then give the actions, in the same method as the ones of the rows:

```ts
if (args.pluginType === CheckedRowActionsBar) {
    (args.options as CheckedRowActionsBarOptions).actions = [{
        title: "Mark as shipped",
        icon: "fa-truck",
        kind: "primary",
        onClick: (_, state) => this.markShipped(state.keys)
    }, {
        title: "Edit",
        icon: "fa-pencil",
        onClick: (_, state) => this.openBulkEdit(state.keys)
    }];
}
```

`state` has the checked keys, as `getSelectionState()` of the `GridRowSelectionMixin` returns them. See
[GridRowSelectionMixin](../../grids/selection.md#gridrowselectionmixin-multi-select).

### Bar Options

| Option | Default | Description |
| --- | --- | --- |
| `actions` | | The buttons. Each has a `title`, `icon`, `hint`, `cssClass`, `action` and `onClick`. |
| `placement` | `"bottom"` | `"top"` shows the bar above the rows. |
| `showClear` | `true` | Whether it has the button that clears the checked rows. |
| `getContent` | | Returns the content for the checked rows, in place of their count. |

The `kind` of a button is a theme color like `"primary"`, an outlined one like `"outline-danger"`, or `"link"`.
`disabled` can be a function that gets the `state`, e.g. for an action that needs exactly two records.

For an action that calls a service for many records, see
[Long Running Action with Progress](long-running-action-progress.md).

## Cards

When the grid shows [cards](card-view-react.md) instead of its table, each card has the same menu button and check box.

## See Also

- [Expandable Row Details](row-details.md)
- [Row Selection](../../grids/selection.md)
