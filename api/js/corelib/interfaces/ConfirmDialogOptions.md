[@serenity-is/corelib](../README.md) / ConfirmDialogOptions

# Interface: ConfirmDialogOptions

Defined in: [src/base/dialogs.tsx:1150](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1150)

Additional options for [confirmDialog](../functions/confirmDialog.md).

## Remarks

Extends [MessageDialogOptions](MessageDialogOptions.md) with callbacks for the secondary buttons.

## Extends

- [`MessageDialogOptions`](MessageDialogOptions.md)

## Properties

### autoDispose?

> `optional` **autoDispose**: `boolean`

Defined in: [src/base/dialogs.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L58)

When `true`, [Dialog.dispose](../classes/Dialog.md#dispose) is called automatically on close.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`autoDispose`](MessageDialogOptions.md#autodispose)

***

### autoOpen?

> `optional` **autoOpen**: `boolean`

Defined in: [src/base/dialogs.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L60)

When `true`, the dialog opens immediately after construction.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`autoOpen`](MessageDialogOptions.md#autoopen)

***

### backdrop?

> `optional` **backdrop**: `boolean` \| `"static"`

Defined in: [src/base/dialogs.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L62)

Backdrop behavior for Bootstrap modals; `"static"` prevents closing on outside click.

#### Default Value

`false`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`backdrop`](MessageDialogOptions.md#backdrop)

***

### buttons?

> `optional` **buttons**: [`DialogButton`](DialogButton.md)[]

Defined in: [src/base/dialogs.tsx:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L64)

Buttons rendered in the dialog footer.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`buttons`](MessageDialogOptions.md#buttons)

***

### cancelButton?

> `optional` **cancelButton**: `boolean`

Defined in: [src/base/dialogs.tsx:1152](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1152)

When `true`, an extra Cancel button (`result` `"cancel"`) is rendered alongside Yes/No.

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

[`MessageDialogOptions`](MessageDialogOptions.md).[`centered`](MessageDialogOptions.md#centered)

***

### closeButton?

> `optional` **closeButton**: `boolean`

Defined in: [src/base/dialogs.tsx:72](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L72)

Whether to render the header close (`×` / `btn-close`) button.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`closeButton`](MessageDialogOptions.md#closebutton)

***

### closeOnEscape?

> `optional` **closeOnEscape**: `boolean`

Defined in: [src/base/dialogs.tsx:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L74)

Whether pressing <kbd>Escape</kbd> closes the dialog. Message dialogs default to `true`.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`closeOnEscape`](MessageDialogOptions.md#closeonescape)

***

### dialogClass?

> `optional` **dialogClass**: `string`

Defined in: [src/base/dialogs.tsx:76](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L76)

Extra CSS class(es) added to the root dialog element (`.modal`, `.ui-dialog`, or `.s-Panel`).

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`dialogClass`](MessageDialogOptions.md#dialogclass)

***

### element?

> `optional` **element**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\> \| (`element`) => `void`

Defined in: [src/base/dialogs.tsx:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L78)

Body element or a callback that populates the freshly created body element. Array-like values are treated as the content node.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`element`](MessageDialogOptions.md#element)

***

### fade?

> `optional` **fade**: `boolean`

Defined in: [src/base/dialogs.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L80)

Enables fade animation for Bootstrap modals.

#### Default Value

`false` for message dialogs, `true` otherwise

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`fade`](MessageDialogOptions.md#fade)

***

### fullScreen?

> `optional` **fullScreen**: `boolean` \| `"sm-down"` \| `"md-down"` \| `"lg-down"` \| `"xl-down"` \| `"xxl-down"`

Defined in: [src/base/dialogs.tsx:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L90)

Applies a `modal-fullscreen[-{breakpoint}-down]` class. Only effective for Bootstrap modals.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`fullScreen`](MessageDialogOptions.md#fullscreen)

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

[`MessageDialogOptions`](MessageDialogOptions.md).[`height`](MessageDialogOptions.md#height)

***

### ~~htmlEncode?~~

> `optional` **htmlEncode**: `boolean`

Defined in: [src/base/dialogs.tsx:1044](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1044)

Whether to HTML-encode string messages.

#### Default Value

`true`

#### Deprecated

Prefer passing a `RenderableContent` node or pre-sanitized HTML. When `false`, the string is sanitized via `sanitizeHtml`.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`htmlEncode`](MessageDialogOptions.md#htmlencode)

***

### modal?

> `optional` **modal**: `boolean`

Defined in: [src/base/dialogs.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L92)

jQuery UI `modal` flag. Retained for backward compatibility; does not affect Bootstrap modals.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`modal`](MessageDialogOptions.md#modal)

***

### onCancel()?

> `optional` **onCancel**: () => `void`

Defined in: [src/base/dialogs.tsx:1154](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1154)

Callback invoked when the Cancel button is clicked (only when `cancelButton` is `true`).

#### Returns

`void`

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

[`MessageDialogOptions`](MessageDialogOptions.md).[`onClose`](MessageDialogOptions.md#onclose)

***

### onNo()?

> `optional` **onNo**: () => `void`

Defined in: [src/base/dialogs.tsx:1156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1156)

Callback invoked when the No button is clicked.

#### Returns

`void`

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

[`MessageDialogOptions`](MessageDialogOptions.md).[`onOpen`](MessageDialogOptions.md#onopen)

***

### preferBSModal?

> `optional` **preferBSModal**: `boolean`

Defined in: [src/base/dialogs.tsx:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L98)

When both providers are available, prefer Bootstrap modal over jQuery UI dialog.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`preferBSModal`](MessageDialogOptions.md#preferbsmodal)

***

### preferPanel?

> `optional` **preferPanel**: `boolean`

Defined in: [src/base/dialogs.tsx:100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L100)

Force inline panel mode even when modal / jQuery UI providers are available.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`preferPanel`](MessageDialogOptions.md#preferpanel)

***

### preWrap?

> `optional` **preWrap**: `boolean`

Defined in: [src/base/dialogs.tsx:1049](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L1049)

Whether to preserve line breaks via `white-space: pre-wrap` on the message container.

#### Default Value

`true`

#### Remarks

Only applied when the message is a string; element messages manage their own styling.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`preWrap`](MessageDialogOptions.md#prewrap)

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

[`MessageDialogOptions`](MessageDialogOptions.md).[`providerOptions`](MessageDialogOptions.md#provideroptions)

***

### scrollable?

> `optional` **scrollable**: `boolean`

Defined in: [src/base/dialogs.tsx:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L104)

Makes the Bootstrap modal body scrollable via `modal-dialog-scrollable`.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`scrollable`](MessageDialogOptions.md#scrollable)

***

### size?

> `optional` **size**: `"md"` \| `"lg"` \| `"sm"` \| `"xl"`

Defined in: [src/base/dialogs.tsx:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L106)

Bootstrap modal size.

#### Default Value

`"lg"` for regular dialogs, `"md"` for message dialogs

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`size`](MessageDialogOptions.md#size)

***

### title?

> `optional` **title**: `string`

Defined in: [src/base/dialogs.tsx:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L108)

Title text shown in the dialog header.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`title`](MessageDialogOptions.md#title)

***

### width?

> `optional` **width**: `number`

Defined in: [src/base/dialogs.tsx:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L110)

Initial width in pixels; only used by the jQuery UI dialog provider.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`width`](MessageDialogOptions.md#width)
