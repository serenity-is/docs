[@serenity-is/corelib](../README.md) / ToolButton

# Interface: ToolButton

Defined in: [src/ui/widgets/toolbar.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L33)

A toolbar button definition, extending [ToolButtonProps](ToolButtonProps.md) with hotkey
and separator support.

## Extends

- [`ToolButtonProps`](ToolButtonProps.md)

## Properties

### action?

> `optional` **action**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L10)

Optional action name stored on the button's `data-action` attribute.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`action`](ToolButtonProps.md#action)

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L16)

Optional CSS class(es) applied to the button.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`cssClass`](ToolButtonProps.md#cssclass)

***

### disabled?

> `optional` **disabled**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L26)

Whether the button is disabled; may be a function evaluated on update.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`disabled`](ToolButtonProps.md#disabled)

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L14)

Optional tooltip hint shown on hover.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`hint`](ToolButtonProps.md#hint)

***

### hotkey?

> `optional` **hotkey**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L35)

Optional hotkey binding (e.g. "ctrl+s").

***

### hotkeyAllowDefault?

> `optional` **hotkeyAllowDefault**: `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L37)

Whether the browser's default hotkey behavior should be allowed.

***

### hotkeyContext?

> `optional` **hotkeyContext**: `any`

Defined in: [src/ui/widgets/toolbar.tsx:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L39)

Optional context element to which the hotkey is bound.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/widgets/toolbar.tsx:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L18)

Optional icon class name to display before the title.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`icon`](ToolButtonProps.md#icon)

***

### onClick()?

> `optional` **onClick**: (`e`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L20)

Handler invoked when the button is clicked.

#### Parameters

##### e

`MouseEvent` & `object`

#### Returns

`void`

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`onClick`](ToolButtonProps.md#onclick)

***

### ref()?

> `optional` **ref**: (`el`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L22)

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

Defined in: [src/ui/widgets/toolbar.tsx:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L41)

Whether (and where) a separator should be rendered before the button.

***

### title?

> `optional` **title**: `string` \| `HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

Defined in: [src/ui/widgets/toolbar.tsx:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L12)

The button's title (text or element).

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`title`](ToolButtonProps.md#title)

***

### visible?

> `optional` **visible**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L24)

Whether the button is visible; may be a function evaluated on update.

#### Inherited from

[`ToolButtonProps`](ToolButtonProps.md).[`visible`](ToolButtonProps.md#visible)
