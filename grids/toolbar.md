# Toolbar

The `Toolbar` widget renders a horizontal bar of buttons. It is used by grids (for actions like Add, Refresh, Column Picker) and dialogs (for Save, Delete, etc.).

## The ToolButton Definition

A toolbar button is a `ToolButton`:

```ts
interface ToolButton extends ToolButtonProps {
    hotkey?: string | string[]; // e.g. ["mod+s", "alt+a"]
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

The hotkey is bound to the toolbar's `hotkeyContext` (or the widget's DOM node). It can be an array, with the first
key used for hints; `mod` means Ctrl or Command on a Mac. Mousetrap binds the keys. When a hotkey clicks a button,
the browser's default action is prevented unless `hotkeyAllowDefault: true` is set. Keys already handled by an editor
are ignored, so a rich text editor can use its own shortcuts. Code reading `hotkey` must handle arrays as well as strings.

Several buttons can have the same hotkey. It clicks the one that is shown, and if more than one is, the one that has it
earlier in its array. This is how Ctrl+S is for Save & Keep Open in a dialog, and for Save when that button is hidden.

Your code can do what a hotkey does. `getHotkeyButton` returns the button that a hotkey is for now, and
`clickHotkeyButton` clicks it:

```ts
this.toolbar.clickHotkeyButton("mod+s");
```

A menu item shows its first usable hotkey at its end when Mousetrap is available. `toolButtonHotkeyText(button)`
returns that text, or null if no hotkey is usable. `hotkeyNamesOf("mod+shift+s")` returns platform-specific key
names for your own hints, e.g. `["Ctrl", "Shift", "S"]` outside a Mac.

`toolbar.setHotkeyContext(element)` binds its hotkeys to another element. Dialogs use their root, so their shortcuts
work throughout the dialog, including panels.

## Tab Stops

With the `tabStops` option of a `Toolbar`, the Tab key also reaches its buttons:

```ts
new Toolbar({ tabStops: true, buttons });
```

A button gets `tabIndex` 0 and `role="button"`. Enter and Space press it. When it has no title, its `hint` becomes
its `aria-label`, and `aria-disabled` follows its disabled state.

It is off by default, so that Tab keeps moving between the fields of a dialog and buttons keep their hotkeys. Turn it
on for a toolbar whose actions you want to reach with the keyboard, e.g. at the top of a page.

## Button State and Actions

`CommonActionKeys` names framework actions such as `Refresh`, `ColumnPicker`, `SaveAndClose` and `Clone`; application
actions can be any string. Hide or disable by action rather than toggling an element directly:

```ts
this.toolbar.setActionHidden(CommonActionKeys.Clone, true);
this.toolbar.setActionDisabled(CommonActionKeys.SaveAndClose, true, "my-feature");
```

Without a reason, `true` hides or disables, `false` overrides the button's own `visible` or `disabled`, and `null`
returns control to the button. With a reason, `true` adds that reason and `false` removes it; a button is available
only when its own state (or the reasonless override) and all reasons allow it. `isActionHidden` and `isActionDisabled`
report action state. These methods also apply to menu items and buttons placed outside the toolbar.

`updateInterface()` evaluates the `visible` and `disabled` functions of the buttons again. Pass a list of actions to
update only their buttons, and leave the others as your code set them.

A grid can set `DataGrid.defaultOptions.hideRefreshWithPager = true` (or its `hideRefreshWithPager` option) to hide
Refresh when the pager has a reload button. StartSharp enables it; the corelib default is false. StartSharp also enables
`HeaderMenuPlugin.defaultOptions.hideColumnPickerButton` to hide the column picker while the header menu offers it.
The picker returns when no column is shown. Card view hides it while cards are shown.

## Button Types and Appearance

To show a spinner on a toolbar button during an operation, set `aria-busy="true"` on its element and remove the
attribute when the operation settles, including on failure. The spinner appears after a short delay, so fast operations
do not flash. The theme respects reduced-motion preferences.

The busy style also blocks pointer clicks, but it does not prevent other triggers such as hotkeys. Guard your handler
against repeat actions if needed. Entity dialog save buttons handle this themselves; see
[EntityDialog](../dialogs/entitydialog.md#toolbar-buttons).

Set `kind` to a Bootstrap kind such as `"primary"`, `"danger"`, `"outline-secondary"`, `"outline"` or `"link"`.
For a plain button, `iconColor` colors its icon unless the icon already has a `text-*` class. A button with a kind
uses its text color for the icon. The shared `commonIcons` map lets an application replace framework icons at startup:

```ts
import { commonIcons } from "@serenity-is/corelib";
commonIcons.refresh = "my-refresh-icon";
```

The values are read when widgets render and normally contain no color. `iconWithColor` adds a color for other widgets;
`htmlEditorIcons` holds the HTML editor toolbar icons.

A button with `items` is a menu; `type: "split"` keeps an `onClick` for the main button and puts its items behind an
arrow. Items are `ToolButton`s too, with their own actions, visibility, disabled state and hotkeys. A menu with no
visible items is hidden; a split button with no visible items has no arrow. `separator: true` or `kind: "danger"`
places an item after a divider.

A toolbar also has an actions menu for buttons with `inActionsMenu: true`, or a breakpoint like `"md"` or a number
of pixels, measured against the **toolbar** width. `"narrow"` leaves the choice to CSS: the Pro theme uses it for
dialog title bars. The toolbar's `inActionsMenu` option can decide for all buttons, and `actionsMenuButton` customizes
the menu button. Trailing danger items stay last, after a divider. Menu and split buttons themselves do not move into
the actions menu.

Other `type` values are:

- `"toggle"` and `"switch"`: `pressed` or `checked` is a boolean or a getter, and `onToggle` receives the new state.
  `isActionPressed` and `setActionPressed` read and set it by action. Menu items share the state and show a check mark.
- `"segmented"`: `items` have a `value`, title or icon, and optional `count` and `countColor`. `value` may be a
  getter; `onChange` receives the chosen value. `getActionValue` and `setActionValue` access it by action.
- `"stepper"`: two items with their own actions, handlers, hints, hotkeys and disabled state, with `text` between them.

The grid's Include Deleted control is a toggle with action `CommonActionKeys.IncludeDeleted`. It retains the
`s-IncludeDeletedToggle` and pressed classes but no longer contains a link; use the action rather than a selector for
an inner `a`. Grid settings still restore it.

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