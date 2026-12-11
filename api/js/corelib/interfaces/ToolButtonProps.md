[@serenity-is/corelib](../README.md) / ToolButtonProps

# Interface: ToolButtonProps

Defined in: [src/ui/widgets/toolbar.tsx:109](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L109)

Props describing a single toolbar button.

## Extended by

- [`ToolButton`](ToolButton.md)

## Properties

### action?

> `optional` **action**: [`ActionKey`](../type-aliases/ActionKey.md)

Defined in: [src/ui/widgets/toolbar.tsx:111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L111)

Optional action name stored on the button's `data-action` attribute, see [CommonActionKeys](../variables/CommonActionKeys.md).

***

### checked?

> `optional` **checked**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:180](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L180)

Whether a `switch` is on, which is a value or a function like [pressed](#pressed).

***

### count?

> `optional` **count**: `string` \| `number` \| () => `string` \| `number`

Defined in: [src/ui/widgets/toolbar.tsx:167](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L167)

A number, or a short text, in a badge after the title of a segment of a `segmented` control, e.g. how many
records it filters to. A function is called for it again when the toolbar updates its interface.

***

### countColor?

> `optional` **countColor**: [`UtilityColor`](../type-aliases/UtilityColor.md)

Defined in: [src/ui/widgets/toolbar.tsx:169](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L169)

The color of the badge of the [count](#count), e.g. `danger` or `success`, which is a neutral one by default.

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:117](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L117)

Optional CSS class(es) applied to the button.

***

### disabled?

> `optional` **disabled**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:192](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L192)

Whether the button is disabled; may be a function evaluated on update.

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L115)

Optional tooltip hint shown on hover.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/widgets/toolbar.tsx:119](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L119)

Optional icon class name to display before the title.

***

### iconColor?

> `optional` **iconColor**: [`TextColor`](../type-aliases/TextColor.md)

Defined in: [src/ui/widgets/toolbar.tsx:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L125)

The color of the icon of a plain button, e.g. `green` for the new record button of a grid. It is not used
when the button has a [kind](#kind), as its icon has the color of its text then, or when the icon has a color
class (`text-*`) of its own.

***

### items?

> `optional` **items**: [`ToolButton`](ToolButton.md)[]

Defined in: [src/ui/widgets/toolbar.tsx:150](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L150)

The items of a `menu` or `split` button. They are tool buttons themselves, so they have a title, icon,
action, `visible`, `disabled` and hotkey like the others, and `Toolbar.setActionHidden` and
`Toolbar.setActionDisabled` apply to them by their action. An item whose `kind` is `danger` is red and comes
after a divider, as an item with a `separator` does. A menu none of whose items is shown is hidden,
and a split button none of whose items is shown has no arrow, so it is a button.

For a `segmented` control they are its segments: each has a [value](#value), and a title, an icon or both, and
can have a [count](#count), a hint, `visible` and `disabled`.

For a `stepper` they are its two buttons, the previous and the next one: each has an action, an icon, a hint,
which is also its title in the actions menu, an `onClick`, and can have `disabled` and a hotkey.

***

### kind?

> `optional` **kind**: [`ToolButtonKind`](../type-aliases/ToolButtonKind.md)

Defined in: [src/ui/widgets/toolbar.tsx:131](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L131)

Makes the button a Bootstrap button of a kind, e.g. `primary` for the main action of a dialog, `danger`, or
`outline-secondary`, instead of the plain tool button it is by default. Its icon has the color of its text
then, so [iconColor](#iconcolor) and a color class in the icon are left out.

***

### onChange()?

> `optional` **onChange**: (`value`, `e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:171](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L171)

Called when a segment of a `segmented` control is chosen, with its value.

#### Parameters

##### value

`string`

##### e

`Event`

#### Returns

`void`

***

### onClick()?

> `optional` **onClick**: (`e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:186](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L186)

Handler invoked when the button is clicked.

#### Parameters

##### e

`MouseEvent` & `object`

#### Returns

`void`

***

### onToggle()?

> `optional` **onToggle**: (`value`, `e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:184](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L184)

Called when a `toggle` button or a `switch` is clicked, with its new state: whether it is pressed, or on.

#### Parameters

##### value

`boolean`

##### e

`MouseEvent` & `object`

#### Returns

`void`

***

### pressed?

> `optional` **pressed**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:178](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L178)

Whether a `toggle` button is pressed. With a value, the button keeps its state itself, starting with the
value and changing when it is clicked. With a function, the state is the one of the application: the
function is called for it when the button is created, clicked, and when the toolbar updates its interface,
and [onToggle](#ontoggle) is what changes it.

***

### ref()?

> `optional` **ref**: (`el`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:188](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L188)

Callback invoked with the created button element.

#### Parameters

##### el

`HTMLElement`

#### Returns

`void`

***

### text?

> `optional` **text**: `string` \| () => `string`

Defined in: [src/ui/widgets/toolbar.tsx:155](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L155)

The text between the two buttons of a `stepper`, e.g. "3 of 120". A function is called for it again when the
toolbar updates its interface. A stepper without a text is only its two buttons.

***

### title?

> `optional` **title**: `string` \| `HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

Defined in: [src/ui/widgets/toolbar.tsx:113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L113)

The button's title (text or element).

***

### type?

> `optional` **type**: [`ToolButtonType`](../type-aliases/ToolButtonType.md)

Defined in: [src/ui/widgets/toolbar.tsx:136](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L136)

The type of the button: a `button` by default, or a `menu` when it has [items](#items). A `split` button has
its own [onClick](#onclick) for its main part, and an arrow that opens its items.

***

### value?

> `optional` **value**: `string` \| () => `string`

Defined in: [src/ui/widgets/toolbar.tsx:162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L162)

The value of the segment that is on for a `segmented` control, and the value of the segment for one of its
items. With a value, the control keeps what is chosen itself, starting with the value. With a function, it is
the state of the application: the function is called for it when the control is created, a segment is chosen,
and when the toolbar updates its interface, and [onChange](#onchange) is what changes it.

***

### visible?

> `optional` **visible**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:190](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L190)

Whether the button is visible; may be a function evaluated on update.
