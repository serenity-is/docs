[@serenity-is/corelib](../README.md) / Tooltip

# Class: Tooltip

Defined in: [src/base/tooltip.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/tooltip.ts)

Thin wrapper around Bootstrap / jQuery tooltip plugins with a fallback to the native
`title` attribute. Handles instance reuse, cleanup, and title updates.

## Constructors

### Constructor

> **new Tooltip**(`el`, `opt?`): `Tooltip`

Creates or wraps a tooltip for an element.

#### Parameters

##### el

`ArrayLike`\<`HTMLElement`\> \| `HTMLElement`

Target element or array-like collection (first element is used).

##### opt?

[`TooltipOptions`](../interfaces/TooltipOptions.md)

Tooltip options; if omitted defaults are applied.

#### Returns

`Tooltip`

A `Tooltip` wrapper instance.

## Properties

### defaults

> `static` **defaults**: [`TooltipOptions`](../interfaces/TooltipOptions.md)

Default options applied when none are supplied.

## Accessors

### isAvailable

#### Get Signature

> **get** `static` **isAvailable**(): `boolean`

Whether a tooltip implementation (Bootstrap or jQuery) is available in the current environment.

##### Returns

`boolean`

`true` if Bootstrap Tooltip or jQuery tooltip is available, otherwise `false`.

## Methods

### delayedDispose()

> **delayedDispose**(`delay?`): `void`

Disposes the tooltip after a delay.

#### Parameters

##### delay?

`number` = `5000`

Delay in milliseconds before disposing. Defaults to `5000`.

#### Returns

`void`

***

### delayedHide()

> **delayedHide**(`delay?`): `void`

Hides the tooltip after a delay.

#### Parameters

##### delay?

`number` = `5000`

Delay in milliseconds before hiding. Defaults to `5000`.

#### Returns

`void`

***

### dispose()

> **dispose**(): `void`

Disposes the underlying tooltip instance and clears internal Bootstrap state.

#### Returns

`void`

***

### hide()

> **hide**(): `Tooltip`

Hides the tooltip.

#### Returns

`Tooltip`

This instance for chaining.

***

### setTitle()

> **setTitle**(`value`): `Tooltip`

Updates the tooltip title text and synchronizes it with the underlying implementation.

#### Parameters

##### value

`string`

New title text.

#### Returns

`Tooltip`

This instance for chaining.

***

### show()

> **show**(): `Tooltip`

Shows the tooltip.

#### Returns

`Tooltip`

This instance for chaining.

***

### toggle()

> **toggle**(`show`): `Tooltip`

Shows or hides the tooltip.

#### Parameters

##### show

`boolean`

`true` to show, `false` to hide.

#### Returns

`Tooltip`

This instance for chaining.

***

### getInstance()

> `static` **getInstance**(`el`): `Tooltip`

Gets the existing tooltip wrapper for an element, if any.

#### Parameters

##### el

`ArrayLike`\<`HTMLElement`\> \| `HTMLElement`

Target element or array-like collection.

#### Returns

`Tooltip`

A `Tooltip` wrapper around the existing instance, or `null` if none exists.
