# Toolbar

The `Toolbar` widget renders a horizontal bar of buttons. It is used by grids (for actions like Add, Refresh, Column Picker) and dialogs (for Save, Delete, etc.).

## The ToolButton Definition

A toolbar button is a `ToolButton`:

```ts
interface ToolButton extends ToolButtonProps {
    hotkey?: string;            // e.g. "ctrl+s"
    hotkeyAllowDefault?: boolean;
    hotkeyContext?: any;
    separator?: false | true | 'left' | 'right' | 'both';
}
```

`ToolButtonProps` provides the button's appearance and behavior:

| Property | Description |
| --- | --- |
| `title` | The button's title (text or element). |
| `hint` | Tooltip shown on hover. |
| `cssClass` | CSS class(es) applied to the button. |
| `icon` | Icon class name displayed before the title. |
| `action` | Action name stored on the button's `data-action` attribute. |
| `onClick` | Handler invoked when the button is clicked. |
| `visible` | Whether the button is visible; may be a function evaluated on update. |
| `disabled` | Whether the button is disabled; may be a function evaluated on update. |
| `ref` | Callback invoked with the created button element. |

## Adding Buttons to a Grid

Override `getButtons()` to add toolbar buttons to a grid:

```ts
protected override getButtons(): ToolButton[] {
    const buttons = super.getButtons();

    buttons.push({
        title: "My Action",
        cssClass: "my-action-button",
        icon: faIcon("star"),
        onClick: () => {
            // handle click
        },
        disabled: () => !this.hasPermission("My:Action")
    });

    return buttons;
}
```

The `visible` and `disabled` properties can be functions that are re-evaluated when the interface updates (via the `updateInterface` event).

## Adding Buttons to a Dialog

Dialogs override `getToolbarButtons()`:

```ts
protected override getToolbarButtons(): ToolButton[] {
    const buttons = super.getToolbarButtons();

    buttons.push({
        title: "Custom Action",
        onClick: () => { /* ... */ }
    });

    return buttons;
}
```

## Hotkeys

Buttons can define a hotkey:

```ts
{
    title: "Save",
    hotkey: "ctrl+s",
    onClick: () => { /* ... */ }
}
```

The hotkey is bound to the toolbar's `hotkeyContext` (or the widget's DOM node).

## Separators

Use `separator` to render a divider before a button:

```ts
{
    title: "Save",
    separator: true,
    onClick: () => { /* ... */ }
}
```

## Placing Buttons Outside the Toolbar

A grid can put its title and some of its toolbar buttons somewhere else, e.g. in the header of its page, with the
`titleElement` and `buttonElement` options of `DataGridOptions`:

- `titleElement` — an element, a selector, or a callback that receives the title element, like the `element` of a widget.
- `buttonElement(button, toolButton)` — called for each button the toolbar creates (it is also an option of `Toolbar`). A
  button the callback attaches somewhere else stays there; the others go into the toolbar. Buttons are told apart by their
  `action`, e.g. `"add"` for the add button of `EntityGrid`.

```tsx
this.grid = new MyGrid({
    element: this.masterNode,
    buttonElement: (button, tb) => {
        if (tb.action === "add")
            this.headNode.append(button);
    }
});
```

A moved button still works with `findButton`, `updateInterface`, the hotkeys and `destroy`, and the grid removes the
title and the buttons it placed outside when it is destroyed. Code that looks for a button with a query inside the
toolbar element won't find a moved one, so it should use `findButton` instead.

`pageHeaderPlacement({ header, actions })` returns both options for the header of a page: the title goes first in it, with
the text of the title (`div.title-text`) as the heading of the page, and the buttons with the given `actions` (by default
`["add"]`) into a `div.s-page-actions` after it, and the header gets the `s-page-header` class. With
`pageInitDefaults.pageHeader`, `gridPageInit` and `panelPageInit` do this for the grid they create, using the
`section.content-header` of the page, unless it already has an `h1` or the props set `titleElement` or `buttonElement`.
It is off by default; the StartSharp template turns it on in a script init file:

```ts
import { pageInitDefaults } from "@serenity-is/corelib";

pageInitDefaults.pageHeader = true;
// pageInitDefaults.pageHeaderActions = ["add", "refresh"];
```

The Playwright page objects of `Serenity.Testing.Playwright` (`DataGrid.GetToolButtonByAction`, `ClickAddButtonAsync`)
look for a button in the header of the page too, when it is not in the toolbar.

## Subtitle

`setSubtitle(value)` shows a short line under the title of a grid, e.g. the counts of its records:

```ts
protected override onViewProcessData(response: ListResponse<OrderRow>) {
    response = super.onViewProcessData(response);
    this.setSubtitle(stringFormat("{0} orders.", response.TotalCount));
    return response;
}
```

The subtitle is a `div.subtitle-text` inside the title element (`div.grid-title`), after the text of the title, so it goes
where the title goes, e.g. into the header of the page with `pageHeaderPlacement` above. The heading role stays on the title
text, so a screen reader does not read the subtitle as a part of the heading. It takes text or an element, and `null` or an
empty string removes it. It is kept when the title changes, and a grid that has no title shows it once it gets one. The
themes put it on a line of its own under the title, in the secondary color and the font of the body, e.g. the order grid of
Northwind Pro shows how many orders the filters match and how many of them are not shipped.

## See Also

- [Toolbar (API reference)](../api/js/corelib/classes/Toolbar.md) — the toolbar widget.
- [ToolButton (API reference)](../api/js/corelib/interfaces/ToolButton.md) — the button definition.
- [ToolButtonProps (API reference)](../api/js/corelib/interfaces/ToolButtonProps.md) — button props.
- [ToolbarOptions (API reference)](../api/js/corelib/interfaces/ToolbarOptions.md) — toolbar options.
- [Creating and Configuring Grids](creating-grids.md) — adding buttons to grids.
- [EntityDialog and CRUD Workflows](../dialogs/entitydialog.md) — dialog toolbar buttons.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.