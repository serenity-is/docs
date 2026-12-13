[@serenity-is/corelib](../README.md) / ToolButton

# Interface: ToolButton

Defined in: [src/ui/widgets/toolbar.tsx:229](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L229)

A toolbar button definition, extending [ToolButtonProps](ToolButtonProps.md) with hotkey
and separator support.

## Extends

- [`ToolButtonProps`](ToolButtonProps.md)

## Properties

### action?

> `optional` **action**: [`ActionKey`](../type-aliases/ActionKey.md)

Defined in: [src/ui/widgets/toolbar.tsx:141](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L141)

Optional action name stored on the button's `data-action` attribute, see [CommonActionKeys](../variables/CommonActionKeys.md).

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`action`](ToolButtonProps.md#action)

***

### checked?

> `optional` **checked**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:210](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L210)

Whether a `switch` is on, which is a value or a function like [pressed](ToolButtonProps.md#pressed).

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`checked`](ToolButtonProps.md#checked)

***

### count?

> `optional` **count**: `string` \| `number` \| () => `string` \| `number`

Defined in: [src/ui/widgets/toolbar.tsx:197](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L197)

A number, or a short text, in a badge after the title of a segment of a `segmented` control, e.g. how many
records it filters to. A function is called for it again when the toolbar updates its interface.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`count`](ToolButtonProps.md#count)

***

### countColor?

> `optional` **countColor**: [`UtilityColor`](../type-aliases/UtilityColor.md)

Defined in: [src/ui/widgets/toolbar.tsx:199](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L199)

The color of the badge of the [count](ToolButtonProps.md#count), e.g. `danger` or `success`, which is a neutral one by default.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`countColor`](ToolButtonProps.md#countcolor)

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:147](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L147)

Optional CSS class(es) applied to the button.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`cssClass`](ToolButtonProps.md#cssclass)

***

### disabled?

> `optional` **disabled**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:222](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L222)

Whether the button is disabled; may be a function evaluated on update.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`disabled`](ToolButtonProps.md#disabled)

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:145](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L145)

Optional tooltip hint shown on hover.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`hint`](ToolButtonProps.md#hint)

***

### hotkey?

> `optional` **hotkey**: `string` \| `string`[]

Defined in: [src/ui/widgets/toolbar.tsx:236](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L236)

Optional hotkey binding, e.g. "alt+n", or several for the same button, e.g. ["mod+s", "alt+a"], of which the
first is the one to tell users. "mod" is Ctrl, or Command on a Mac. When several buttons have the same hotkey, it is
for the one that is shown, and that has it earlier in its list if more than one is. So a later one in the list is
also for when the button that has it as its first one is not there.

***

### hotkeyAllowDefault?

> `optional` **hotkeyAllowDefault**: `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:241](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L241)

Whether what the browser does for the hotkey is allowed when the button is clicked by it, e.g. its save dialog
for Ctrl+S, which is prevented otherwise.

***

### hotkeyContext?

> `optional` **hotkeyContext**: `any`

Defined in: [src/ui/widgets/toolbar.tsx:243](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L243)

Optional context element to which the hotkey is bound.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/widgets/toolbar.tsx:149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L149)

Optional icon class name to display before the title.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`icon`](ToolButtonProps.md#icon)

***

### iconColor?

> `optional` **iconColor**: [`TextColor`](../type-aliases/TextColor.md)

Defined in: [src/ui/widgets/toolbar.tsx:155](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L155)

The color of the icon of a plain button, e.g. `green` for the new record button of a grid. It is not used
when the button has a [kind](ToolButtonProps.md#kind), as its icon has the color of its text then, or when the icon has a color
class (`text-*`) of its own.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`iconColor`](ToolButtonProps.md#iconcolor)

***

### inActionsMenu?

> `optional` **inActionsMenu**: [`ToolButtonInActionsMenu`](../type-aliases/ToolButtonInActionsMenu.md)

Defined in: [src/ui/widgets/toolbar.tsx:253](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L253)

Puts the button into the actions menu of its toolbar, a menu button at the end of the toolbar that is there
while it has an item to show: always when true, or while the toolbar is narrower than a width, e.g. `md`.
The `inActionsMenu` option of the toolbar can tell it for all its buttons instead. It has no effect on a
`menu` or `split` button. A `toggle` button or `switch` is an item with a check mark there, and a
`segmented` control is an item for each of its segments, the one that is on with a check mark.

***

### items?

> `optional` **items**: `ToolButton`[]

Defined in: [src/ui/widgets/toolbar.tsx:180](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L180)

The items of a `menu` or `split` button. They are tool buttons themselves, so they have a title, icon,
action, `visible`, `disabled` and hotkey like the others, and `Toolbar.setActionHidden` and
`Toolbar.setActionDisabled` apply to them by their action. An item whose `kind` is `danger` is red and comes
after a divider, as an item with a `separator` does. A menu none of whose items is shown is hidden,
and a split button none of whose items is shown has no arrow, so it is a button.

For a `segmented` control they are its segments: each has a [value](ToolButtonProps.md#value), and a title, an icon or both, and
can have a [count](ToolButtonProps.md#count), a hint, `visible` and `disabled`.

For a `stepper` they are its two buttons, the previous and the next one: each has an action, an icon, a hint,
which is also its title in the actions menu, an `onClick`, and can have `disabled` and a hotkey.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`items`](ToolButtonProps.md#items)

***

### kind?

> `optional` **kind**: [`ToolButtonKind`](../type-aliases/ToolButtonKind.md)

Defined in: [src/ui/widgets/toolbar.tsx:161](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L161)

Makes the button a Bootstrap button of a kind, e.g. `primary` for the main action of a dialog, `danger`, or
`outline-secondary`, instead of the plain tool button it is by default. Its icon has the color of its text
then, so [iconColor](ToolButtonProps.md#iconcolor) and a color class in the icon are left out.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`kind`](ToolButtonProps.md#kind)

***

### onChange()?

> `optional` **onChange**: (`value`, `e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:201](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L201)

Called when a segment of a `segmented` control is chosen, with its value.

#### Parameters

##### value

`string`

##### e

`Event`

#### Returns

`void`

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`onChange`](ToolButtonProps.md#onchange)

***

### onClick()?

> `optional` **onClick**: (`e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L216)

Handler invoked when the button is clicked.

#### Parameters

##### e

`MouseEvent` & `object`

#### Returns

`void`

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`onClick`](ToolButtonProps.md#onclick)

***

### onToggle()?

> `optional` **onToggle**: (`value`, `e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:214](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L214)

Called when a `toggle` button or a `switch` is clicked, with its new state: whether it is pressed, or on.

#### Parameters

##### value

`boolean`

##### e

`MouseEvent` & `object`

#### Returns

`void`

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`onToggle`](ToolButtonProps.md#ontoggle)

***

### placement?

> `optional` **placement**: `"footer"` \| `"toolbar"`

Defined in: [src/ui/widgets/toolbar.tsx:258](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L258)

Where a dialog puts the button: in its `toolbar` by default, or in its `footer`, e.g. its save and cancel
buttons. A toolbar that is not the one of a dialog ignores it.

***

### pressed?

> `optional` **pressed**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:208](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L208)

Whether a `toggle` button is pressed. With a value, the button keeps its state itself, starting with the
value and changing when it is clicked. With a function, the state is the one of the application: the
function is called for it when the button is created, clicked, and when the toolbar updates its interface,
and [onToggle](ToolButtonProps.md#ontoggle) is what changes it.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`pressed`](ToolButtonProps.md#pressed)

***

### ref()?

> `optional` **ref**: (`el`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:218](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L218)

Callback invoked with the created button element.

#### Parameters

##### el

`HTMLElement`

#### Returns

`void`

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`ref`](ToolButtonProps.md#ref)

***

### separator?

> `optional` **separator**: `boolean` \| `"left"` \| `"right"` \| `"both"`

Defined in: [src/ui/widgets/toolbar.tsx:245](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L245)

Whether (and where) a separator should be rendered before the button.

***

### text?

> `optional` **text**: `string` \| () => `string`

Defined in: [src/ui/widgets/toolbar.tsx:185](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L185)

The text between the two buttons of a `stepper`, e.g. "3 of 120". A function is called for it again when the
toolbar updates its interface. A stepper without a text is only its two buttons.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`text`](ToolButtonProps.md#text)

***

### title?

> `optional` **title**: `string` \| `HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

Defined in: [src/ui/widgets/toolbar.tsx:143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L143)

The button's title (text or element).

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`title`](ToolButtonProps.md#title)

***

### type?

> `optional` **type**: [`ToolButtonType`](../type-aliases/ToolButtonType.md)

Defined in: [src/ui/widgets/toolbar.tsx:166](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L166)

The type of the button: a `button` by default, or a `menu` when it has [items](ToolButtonProps.md#items). A `split` button has
its own [onClick](ToolButtonProps.md#onclick) for its main part, and an arrow that opens its items.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`type`](ToolButtonProps.md#type)

***

### value?

> `optional` **value**: `string` \| () => `string`

Defined in: [src/ui/widgets/toolbar.tsx:192](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L192)

The value of the segment that is on for a `segmented` control, and the value of the segment for one of its
items. With a value, the control keeps what is chosen itself, starting with the value. With a function, it is
the state of the application: the function is called for it when the control is created, a segment is chosen,
and when the toolbar updates its interface, and [onChange](ToolButtonProps.md#onchange) is what changes it.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`value`](ToolButtonProps.md#value)

***

### visible?

> `optional` **visible**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:220](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L220)

Whether the button is visible; may be a function evaluated on update.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`visible`](ToolButtonProps.md#visible)
