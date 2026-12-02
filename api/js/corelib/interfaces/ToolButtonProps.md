[@serenity-is/corelib](../README.md) / ToolButtonProps

# Interface: ToolButtonProps

Defined in: [src/ui/widgets/toolbar.tsx:8](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L8)

Props describing a single toolbar button.

## Extended by

- [`ToolButton`](ToolButton.md)

## Properties

### action?

> `optional` **action**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L10)

Optional action name stored on the button's `data-action` attribute.

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L16)

Optional CSS class(es) applied to the button.

***

### disabled?

> `optional` **disabled**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L26)

Whether the button is disabled; may be a function evaluated on update.

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/ui/widgets/toolbar.tsx:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L14)

Optional tooltip hint shown on hover.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/widgets/toolbar.tsx:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L18)

Optional icon class name to display before the title.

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

***

### title?

> `optional` **title**: `string` \| `HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

Defined in: [src/ui/widgets/toolbar.tsx:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L12)

The button's title (text or element).

***

### visible?

> `optional` **visible**: `boolean` \| () => `boolean`

Defined in: [src/ui/widgets/toolbar.tsx:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L24)

Whether the button is visible; may be a function evaluated on update.
