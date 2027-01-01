[@serenity-is/corelib](../README.md) / ConfirmDialogOptions

# Interface: ConfirmDialogOptions

Defined in: [src/base/dialogs.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx)

Additional options for [confirmDialog](../functions/confirmDialog.md).

## Remarks

Extends [MessageDialogOptions](MessageDialogOptions.md) with callbacks for the secondary buttons.

## Extends

- [`MessageDialogOptions`](MessageDialogOptions.md)

## Properties

### autoDispose?

> `optional` **autoDispose**: `boolean`

When `true`, [Dialog.dispose](../classes/Dialog.md#dispose) is called automatically on close.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`autoDispose`](MessageDialogOptions.md#autodispose)

***

### autoOpen?

> `optional` **autoOpen**: `boolean`

When `true`, the dialog opens immediately after construction.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`autoOpen`](MessageDialogOptions.md#autoopen)

***

### backdrop?

> `optional` **backdrop**: `boolean` \| `"static"`

Backdrop behavior for Bootstrap modals; `"static"` prevents closing on outside click.

#### Default Value

`false`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`backdrop`](MessageDialogOptions.md#backdrop)

***

### buttons?

> `optional` **buttons**: [`DialogButton`](DialogButton.md)[]

Buttons rendered in the dialog footer.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`buttons`](MessageDialogOptions.md#buttons)

***

### cancelButton?

> `optional` **cancelButton**: `boolean`

When `true`, an extra Cancel button (`result` `"cancel"`) is rendered alongside Yes/No.

***

### centered?

> `optional` **centered**: `boolean`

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

Whether to render the header close (`×` / `btn-close`) button.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`closeButton`](MessageDialogOptions.md#closebutton)

***

### closeOnEscape?

> `optional` **closeOnEscape**: `boolean`

Whether pressing <kbd>Escape</kbd> closes the dialog, for a panel too. It does not while something else uses the key,
e.g. an open list, calendar or menu, or a cell that is edited.

#### Default Value

`true` for a dialog with a close button

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`closeOnEscape`](MessageDialogOptions.md#closeonescape)

***

### defaultButton?

> `optional` **defaultButton**: `"cancel"` \| `"yes"` \| `"no"`

The button that has the focus when the dialog opens, so that Enter or Space presses it: `"yes"` by default.
Pass `"no"`, or `"cancel"` with `cancelButton`, for a confirmation of something that can't be undone, e.g. a
delete, so that a key pressed by habit does not do it.

***

### dialogClass?

> `optional` **dialogClass**: `string`

Extra CSS class(es) added to the root dialog element (`.modal`, `.ui-dialog`, or `.s-Panel`).

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`dialogClass`](MessageDialogOptions.md#dialogclass)

***

### element?

> `optional` **element**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\> \| (`element`) => `void`

Body element or a callback that populates the freshly created body element. Array-like values are treated as the content node.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`element`](MessageDialogOptions.md#element)

***

### fade?

> `optional` **fade**: `boolean`

Enables fade animation for Bootstrap modals.

#### Default Value

`false` for message dialogs, `true` otherwise

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`fade`](MessageDialogOptions.md#fade)

***

### fullScreen?

> `optional` **fullScreen**: `boolean` \| `"sm-down"` \| `"md-down"` \| `"lg-down"` \| `"xl-down"` \| `"xxl-down"`

Applies a `modal-fullscreen[-{breakpoint}-down]` class. Only effective for Bootstrap modals.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`fullScreen`](MessageDialogOptions.md#fullscreen)

***

### height?

> `optional` **height**: `"auto"` \| `"md"` \| `"lg"` \| `"xl"` \| `"full"`

Fixed height of a Bootstrap modal: `"md"`, `"lg"` and `"xl"` take the `--s-modal-height-md`,
`--s-modal-height-lg` and `--s-modal-height-xl` theme tokens, `"full"` the height of the viewport. A modal with a fixed height keeps its size and position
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

jQuery UI `modal` flag. Retained for backward compatibility; does not affect Bootstrap modals.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`modal`](MessageDialogOptions.md#modal)

***

### onCancel()?

> `optional` **onCancel**: () => `void`

Callback invoked when the Cancel button is clicked (only when `cancelButton` is `true`).

#### Returns

`void`

***

### onClose()?

> `optional` **onClose**: (`result`, `e?`) => `void`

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

Callback invoked when the No button is clicked.

#### Returns

`void`

***

### onOpen()?

> `optional` **onOpen**: (`e?`) => `void`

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

When both providers are available, prefer Bootstrap modal over jQuery UI dialog.

#### Default Value

`true`

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`preferBSModal`](MessageDialogOptions.md#preferbsmodal)

***

### preferPanel?

> `optional` **preferPanel**: `boolean`

Force inline panel mode even when modal / jQuery UI providers are available.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`preferPanel`](MessageDialogOptions.md#preferpanel)

***

### preWrap?

> `optional` **preWrap**: `boolean`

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

Makes the Bootstrap modal body scrollable via `modal-dialog-scrollable`.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`scrollable`](MessageDialogOptions.md#scrollable)

***

### size?

> `optional` **size**: `"md"` \| `"lg"` \| `"xl"` \| `"sm"`

Bootstrap modal size.

#### Default Value

`"lg"` for regular dialogs, `"md"` for message dialogs

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`size`](MessageDialogOptions.md#size)

***

### subtitle?

> `optional` **subtitle**: [`RenderableContent`](../type-aliases/RenderableContent.md)

A short subtitle shown under the title, see `Dialog.subtitle`.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`subtitle`](MessageDialogOptions.md#subtitle)

***

### title?

> `optional` **title**: [`RenderableContent`](../type-aliases/RenderableContent.md)

Title shown in the dialog header: a text, or an element, e.g. a text with a badge after it.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`title`](MessageDialogOptions.md#title)

***

### width?

> `optional` **width**: `number`

Initial width in pixels; only used by the jQuery UI dialog provider.

#### Inherited from

[`MessageDialogOptions`](MessageDialogOptions.md).[`width`](MessageDialogOptions.md#width)
