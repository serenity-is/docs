[@serenity-is/corelib](../README.md) / ToolButton

# Interface: ToolButton

Defined in: [src/ui/widgets/toolbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx)

A toolbar button definition, extending [ToolButtonProps](ToolButtonProps.md) with hotkey
and separator support.

## Extends

- [`ToolButtonProps`](ToolButtonProps.md)

## Properties

### hotkey?

> `optional` **hotkey**: `string` \| `string`[]

Optional hotkey binding, e.g. "alt+n", or several for the same button, e.g. ["mod+s", "alt+a"], of which the
first is the one to tell users. "mod" is Ctrl, or Command on a Mac. When several buttons have the same hotkey, it is
for the one that is shown, and that has it earlier in its list if more than one is. So a later one in the list is
also for when the button that has it as its first one is not there.

***

### hotkeyAllowDefault?

> `optional` **hotkeyAllowDefault**: `boolean`

Whether what the browser does for the hotkey is allowed when the button is clicked by it, e.g. its save dialog
for Ctrl+S, which is prevented otherwise.

***

### hotkeyContext?

> `optional` **hotkeyContext**: `any`

Optional context element to which the hotkey is bound.

***

### inActionsMenu?

> `optional` **inActionsMenu**: [`ToolButtonInActionsMenu`](../type-aliases/ToolButtonInActionsMenu.md)

Puts the button into the actions menu of its toolbar, a menu button at the end of the toolbar that is there
while it has an item to show: always when true, or while the toolbar is narrower than a width, e.g. `md`.
The `inActionsMenu` option of the toolbar can tell it for all its buttons instead. It has no effect on a
`menu` or `split` button. A `toggle` button or `switch` is an item with a check mark there, and a
`segmented` control is an item for each of its segments, the one that is on with a check mark.

***

### placement?

> `optional` **placement**: `"toolbar"` \| `"footer"`

Where a dialog puts the button: in its `toolbar` by default, or in its `footer`, e.g. its save and cancel
buttons. A toolbar that is not the one of a dialog ignores it.

***

### separator?

> `optional` **separator**: `false` \| `true` \| `"left"` \| `"right"` \| `"both"`

Whether (and where) a separator should be rendered before the button.

## Inherited Members

From [`ToolButtonProps`](ToolButtonProps.md): [`action`](ToolButtonProps.md#action), [`checked`](ToolButtonProps.md#checked), [`count`](ToolButtonProps.md#count), [`countColor`](ToolButtonProps.md#countcolor), [`cssClass`](ToolButtonProps.md#cssclass), [`disabled`](ToolButtonProps.md#disabled), [`hint`](ToolButtonProps.md#hint), [`icon`](ToolButtonProps.md#icon), [`iconColor`](ToolButtonProps.md#iconcolor), [`items`](ToolButtonProps.md#items), [`kind`](ToolButtonProps.md#kind), [`onChange`](ToolButtonProps.md#onchange), [`onClick`](ToolButtonProps.md#onclick), [`onToggle`](ToolButtonProps.md#ontoggle), [`pressed`](ToolButtonProps.md#pressed), [`ref`](ToolButtonProps.md#ref), [`text`](ToolButtonProps.md#text), [`title`](ToolButtonProps.md#title), [`type`](ToolButtonProps.md#type), [`value`](ToolButtonProps.md#value), [`visible`](ToolButtonProps.md#visible)
