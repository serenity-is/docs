[@serenity-is/corelib](../README.md) / MessageDialogOptions

# Interface: MessageDialogOptions

Defined in: [src/base/dialogs.tsx:1039](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1039)

Options for helper message dialogs (`alertDialog`, `confirmDialog`, etc.).

## Remarks

Extends [DialogOptions](DialogOptions.md) with message-specific rendering flags.

## Extends

- [`DialogOptions`](DialogOptions.md)

## Extended by

- [`ConfirmDialogOptions`](ConfirmDialogOptions.md)

## Properties

### autoDispose?

> `optional` **autoDispose**: `boolean`

Defined in: [src/base/dialogs.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L58)

When `true`, [Dialog.dispose](../classes/Dialog.md#dispose) is called automatically on close.

#### Default Value

`true`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`autoDispose`](DialogOptions.md#autodispose)

***

### autoOpen?

> `optional` **autoOpen**: `boolean`

Defined in: [src/base/dialogs.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L60)

When `true`, the dialog opens immediately after construction.

#### Default Value

`true`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`autoOpen`](DialogOptions.md#autoopen)

***

### backdrop?

> `optional` **backdrop**: `boolean` \| `"static"`

Defined in: [src/base/dialogs.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L62)

Backdrop behavior for Bootstrap modals; `"static"` prevents closing on outside click.

#### Default Value

`false`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`backdrop`](DialogOptions.md#backdrop)

***

### buttons?

> `optional` **buttons**: [`DialogButton`](DialogButton.md)[]

Defined in: [src/base/dialogs.tsx:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L64)

Buttons rendered in the dialog footer.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`buttons`](DialogOptions.md#buttons)

***

### centered?

> `optional` **centered**: `boolean`

Defined in: [src/base/dialogs.tsx:70](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L70)

Vertically centers a Bootstrap modal via `modal-dialog-centered`. When `false`, the modal is anchored at the
`--s-modal-top` theme token, so it grows downwards instead of moving as its content changes; combine with
[scrollable](DialogOptions.md#scrollable) to scroll its body once it reaches the bottom of the viewport.

#### Default Value

`true`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`centered`](DialogOptions.md#centered)

***

### closeButton?

> `optional` **closeButton**: `boolean`

Defined in: [src/base/dialogs.tsx:72](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L72)

Whether to render the header close (`×` / `btn-close`) button.

#### Default Value

`true`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`closeButton`](DialogOptions.md#closebutton)

***

### closeOnEscape?

> `optional` **closeOnEscape**: `boolean`

Defined in: [src/base/dialogs.tsx:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L74)

Whether pressing <kbd>Escape</kbd> closes the dialog. Message dialogs default to `true`.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`closeOnEscape`](DialogOptions.md#closeonescape)

***

### dialogClass?

> `optional` **dialogClass**: `string`

Defined in: [src/base/dialogs.tsx:76](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L76)

Extra CSS class(es) added to the root dialog element (`.modal`, `.ui-dialog`, or `.s-Panel`).

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`dialogClass`](DialogOptions.md#dialogclass)

***

### element?

> `optional` **element**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\> \| (`element`) => `void`

Defined in: [src/base/dialogs.tsx:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L78)

Body element or a callback that populates the freshly created body element. Array-like values are treated as the content node.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`element`](DialogOptions.md#element)

***

### fade?

> `optional` **fade**: `boolean`

Defined in: [src/base/dialogs.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L80)

Enables fade animation for Bootstrap modals.

#### Default Value

`false` for message dialogs, `true` otherwise

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`fade`](DialogOptions.md#fade)

***

### fullScreen?

> `optional` **fullScreen**: `boolean` \| `"sm-down"` \| `"md-down"` \| `"lg-down"` \| `"xl-down"` \| `"xxl-down"`

Defined in: [src/base/dialogs.tsx:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L90)

Applies a `modal-fullscreen[-{breakpoint}-down]` class. Only effective for Bootstrap modals.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`fullScreen`](DialogOptions.md#fullscreen)

***

### height?

> `optional` **height**: `"auto"` \| `"md"` \| `"lg"` \| `"full"`

Defined in: [src/base/dialogs.tsx:88](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L88)

Fixed height of a Bootstrap modal: `"md"` and `"lg"` take the `--s-modal-height-md` and `--s-modal-height-lg`
theme tokens, `"full"` the height of the viewport. A modal with a fixed height keeps its size and position
while its content changes, and its body scrolls. The height is capped to the viewport, and a fullscreen modal
keeps its full height. `"auto"`, or leaving it unset, sizes the modal to its content. Only effective for
Bootstrap modals.

#### Default Value

`undefined` (auto)

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`height`](DialogOptions.md#height)

***

### ~~htmlEncode?~~

> `optional` **htmlEncode**: `boolean`

Defined in: [src/base/dialogs.tsx:1044](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1044)

Whether to HTML-encode string messages.

#### Default Value

`true`

#### Deprecated

Prefer passing a `RenderableContent` node or pre-sanitized HTML. When `false`, the string is sanitized via `sanitizeHtml`.

***

### modal?

> `optional` **modal**: `boolean`

Defined in: [src/base/dialogs.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L92)

jQuery UI `modal` flag. Retained for backward compatibility; does not affect Bootstrap modals.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`modal`](DialogOptions.md#modal)

***

### onClose()?

> `optional` **onClose**: (`result`, `e?`) => `void`

Defined in: [src/base/dialogs.tsx:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L96)

Callback invoked after the dialog is closed, receiving the result code.

#### Parameters

##### result

`string`

##### e?

`Event`

#### Returns

`void`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`onClose`](DialogOptions.md#onclose)

***

### onOpen()?

> `optional` **onOpen**: (`e?`) => `void`

Defined in: [src/base/dialogs.tsx:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L94)

Callback invoked after the dialog is opened.

#### Parameters

##### e?

`Event`

#### Returns

`void`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`onOpen`](DialogOptions.md#onopen)

***

### preferBSModal?

> `optional` **preferBSModal**: `boolean`

Defined in: [src/base/dialogs.tsx:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L98)

When both providers are available, prefer Bootstrap modal over jQuery UI dialog.

#### Default Value

`true`

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`preferBSModal`](DialogOptions.md#preferbsmodal)

***

### preferPanel?

> `optional` **preferPanel**: `boolean`

Defined in: [src/base/dialogs.tsx:100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L100)

Force inline panel mode even when modal / jQuery UI providers are available.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`preferPanel`](DialogOptions.md#preferpanel)

***

### preWrap?

> `optional` **preWrap**: `boolean`

Defined in: [src/base/dialogs.tsx:1049](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1049)

Whether to preserve line breaks via `white-space: pre-wrap` on the message container.

#### Default Value

`true`

#### Remarks

Only applied when the message is a string; element messages manage their own styling.

***

### providerOptions()?

> `optional` **providerOptions**: (`type`, `opt`) => `any`

Defined in: [src/base/dialogs.tsx:102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L102)

Returns provider-specific options merged into the underlying call (Bootstrap modal options or jQuery UI dialog options).

#### Parameters

##### type

[`DialogProviderType`](../type-aliases/DialogProviderType.md)

Resolved provider type.

##### opt

[`DialogOptions`](DialogOptions.md)

The resolved dialog options.

#### Returns

`any`

Provider-specific options object.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`providerOptions`](DialogOptions.md#provideroptions)

***

### scrollable?

> `optional` **scrollable**: `boolean`

Defined in: [src/base/dialogs.tsx:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L104)

Makes the Bootstrap modal body scrollable via `modal-dialog-scrollable`.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`scrollable`](DialogOptions.md#scrollable)

***

### size?

> `optional` **size**: `"md"` \| `"lg"` \| `"sm"` \| `"xl"`

Defined in: [src/base/dialogs.tsx:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L106)

Bootstrap modal size.

#### Default Value

`"lg"` for regular dialogs, `"md"` for message dialogs

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`size`](DialogOptions.md#size)

***

### title?

> `optional` **title**: `string`

Defined in: [src/base/dialogs.tsx:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L108)

Title text shown in the dialog header.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`title`](DialogOptions.md#title)

***

### width?

> `optional` **width**: `number`

Defined in: [src/base/dialogs.tsx:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L110)

Initial width in pixels; only used by the jQuery UI dialog provider.

#### Inherited from

[`DialogOptions`](DialogOptions.md).[`width`](DialogOptions.md#width)
