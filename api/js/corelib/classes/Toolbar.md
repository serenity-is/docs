[@serenity-is/corelib](../README.md) / Toolbar

# Class: Toolbar\<P\>

Defined in: [src/ui/widgets/toolbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx)

A widget that renders a horizontal toolbar of buttons, supporting separators,
hotkeys and dynamic visibility/disabled state.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`ToolbarOptions`](../interfaces/ToolbarOptions.md) = [`ToolbarOptions`](../interfaces/ToolbarOptions.md)

Widget props type, constrained to [ToolbarOptions](../interfaces/ToolbarOptions.md).

## Properties

### mouseTrap

> `protected` **mouseTrap**: `any`

The Mousetrap instance used for hotkey bindings, if any.

***

### movedButtons

> `protected` **movedButtons**: `HTMLElement`[]

The buttons the buttonElement callback placed outside the toolbar.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

## Methods

### clickHotkeyButton()

> **clickHotkeyButton**(`key`): [`ToolButton`](../interfaces/ToolButton.md) \| `null`

Clicks the button that a hotkey is for, as when the key is pressed, see [getHotkeyButton](#gethotkeybutton).

#### Parameters

##### key

`string`

The hotkey, as it is in the `hotkey` of the button, e.g. "mod+s".

#### Returns

[`ToolButton`](../interfaces/ToolButton.md) \| `null`

The button that is clicked, or null when there is none.

***

### createButton()

> **createButton**(`container`, `tb`): `HTMLElement`

Creates a button in the given container, handling separators and hotkeys. The buttonElement callback of the
options may place the button somewhere else.

#### Parameters

##### container

`ParentNode` \| `ArrayLike`\<`ParentNode`\>

The container (or array-like of containers) to append to.

##### tb

[`ToolButton`](../interfaces/ToolButton.md)

The button definition.

#### Returns

`HTMLElement`

The created button element.

***

### destroy()

> **destroy**(): `void`

Destroys the toolbar, removing click handlers and hotkey bindings, and the buttons placed outside it.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### findButton()

> **findButton**(`className`): [`Fluent`](../interfaces/Fluent.md)\<`HTMLElement`\>

Finds a button by its CSS class name.

#### Parameters

##### className

`string`

The button class name, optionally prefixed with `.`.

#### Returns

[`Fluent`](../interfaces/Fluent.md)\<`HTMLElement`\>

A [Fluent](../interfaces/Fluent.md) wrapper for the matching button element.

***

### getActionElements()

> `protected` **getActionElements**(): `HTMLElement`[]

Returns the buttons of the toolbar and the items of their menus, which are the elements that are hidden,
disabled and updated by their actions.

#### Returns

`HTMLElement`[]

***

### getActionValue()

> **getActionValue**(`action`): `string`

Returns the value of the segment that is on in the `segmented` control with the given action.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the control.

#### Returns

`string`

***

### getAvailableWidth()

> `protected` **getAvailableWidth**(): `number`

The width the buttons that are `inActionsMenu` below a width are compared with, which is the one of the toolbar.

#### Returns

`number`

***

### getButtonElements()

> `protected` **getButtonElements**(`selector?`): `HTMLElement`[]

Returns the buttons of the toolbar, including the ones placed outside it by the buttonElement callback.

#### Parameters

##### selector?

`string` = `'div.tool-button'`

#### Returns

`HTMLElement`[]

***

### getHotkeyButton()

> **getHotkeyButton**(`key`): [`ToolButton`](../interfaces/ToolButton.md) \| `null`

Returns the button that a hotkey is for now: of the buttons that have it, the first one that is shown, itself or as
an item of a menu.

#### Parameters

##### key

`string`

The hotkey, as it is in the `hotkey` of the button, e.g. "mod+s".

#### Returns

[`ToolButton`](../interfaces/ToolButton.md) \| `null`

The button, or null when there is none.

***

### isActionDisabled()

> **isActionDisabled**(`action`, `reason?`): `boolean`

Whether the action is disabled by [setActionDisabled](#setactiondisabled), for any reason or without one. It does not
tell whether a button with the action is enabled, as its own `disabled` may disable it too.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the buttons.

##### reason?

`string`

If passed, whether it is disabled for this reason.

#### Returns

`boolean`

***

### isActionHidden()

> **isActionHidden**(`action`, `reason?`): `boolean`

Whether the action is hidden by [setActionHidden](#setactionhidden), for any reason or without one. It does not tell
whether a button with the action is shown, as its own `visible` may hide it too.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the buttons.

##### reason?

`string`

If passed, whether it is hidden for this reason.

#### Returns

`boolean`

***

### isActionPressed()

> **isActionPressed**(`action`): `boolean`

Whether the toggle button with the given action is pressed, or the switch with it is on.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the button.

#### Returns

`boolean`

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the toolbar contents, creating button groups and buttons.

#### Returns

`any`

The rendered tool group element.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### setActionDisabled()

> **setActionDisabled**(`action`, `disabled`, `reason?`): `void`

Disables or enables the buttons with the given action, see `ToolButton.action`, instead of toggling their
`disabled` class. Without a reason, it replaces the `disabled` of the buttons: true disables them, false
enables them even if their `disabled` is true, and null leaves it to their `disabled` again. With a reason,
true disables them for that reason, and false or null stops disabling them for it. See [setActionHidden](#setactionhidden).

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the buttons.

##### disabled

`boolean` \| `null`

Whether to disable them.

##### reason?

`string`

What disables them, so that it can be undone on its own while the others still apply.

#### Returns

`void`

***

### setActionHidden()

> **setActionHidden**(`action`, `hidden`, `reason?`): `void`

Hides or shows the buttons with the given action, see `ToolButton.action`, instead of toggling the buttons
themselves, so that the ones that do it don't undo each other: the `updateInterface` of a grid or dialog, the
`visible` of the button, and the features that hide a button, e.g. the column picker button while it can't
be used.

Without a reason, it replaces the `visible` of the buttons: true hides them, false shows them even if their
`visible` is false, e.g. the clone button of a dialog, and null leaves it to their `visible` again. With a
reason, e.g. the name of a feature, true hides them for that reason, whatever the above tells, and false or
null stops hiding them for it. A button is shown while its `visible`, or what replaces it, allows it, and its
action is not hidden for any reason.

It applies at once, to the buttons created later and to the ones placed outside the toolbar as well.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the buttons.

##### hidden

`boolean` \| `null`

Whether to hide them.

##### reason?

`string`

What hides them, so that it can be undone on its own while the others still apply.

#### Returns

`void`

***

### setActionPressed()

> **setActionPressed**(`action`, `pressed`): `void`

Presses or releases the toggle button with the given action, or turns the switch with it on or off, without
calling its `onToggle`. It is for a button that keeps its state itself; one whose `pressed` or `checked` is a
function shows what the function returns again.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the button.

##### pressed

`boolean`

Whether it is pressed, or on.

#### Returns

`void`

***

### setActionValue()

> **setActionValue**(`action`, `value`): `void`

Chooses a segment of the `segmented` control with the given action, without calling its `onChange`. It is for a
control that keeps what is chosen itself; one whose `value` is a function shows what the function returns again.

#### Parameters

##### action

[`ActionKey`](../type-aliases/ActionKey.md)

The action of the control.

##### value

`string`

The value of the segment.

#### Returns

`void`

***

### setHotkeyContext()

> **setHotkeyContext**(`context`): `void`

Changes the element that the hotkeys of the buttons work in, see `ToolbarOptions.hotkeyContext`, e.g. to the modal
or the panel of a dialog, which is created after its toolbar.

#### Parameters

##### context

`Element`

The element.

#### Returns

`void`

***

### updateActionsMenu()

> **updateActionsMenu**(): `void`

Moves the buttons that are `inActionsMenu` below a width into the actions menu, or out of it, by the width of
the toolbar now. The toolbar calls it when its size changes.

#### Returns

`void`

***

### updateInterface()

> **updateInterface**(`actions?`): `void`

Triggers an `updateInterface` event on all buttons so dynamic
visibility/disabled functions are re-evaluated, and then hides and disables the ones whose action is hidden or
disabled, see [setActionHidden](#setactionhidden) and [setActionDisabled](#setactiondisabled).

#### Parameters

##### actions?

`string`[]

Only updates the buttons of these actions, e.g. when what the others depend on did not change.

#### Returns

`void`

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`constructor`](Widget.md#constructor), [`deferredInit`](Widget.md#deferredinit), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
