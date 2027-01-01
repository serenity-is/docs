[@serenity-is/corelib](../README.md) / DialogOptions

# Interface: DialogOptions

Defined in: [src/base/dialogs.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx)

Options that configure a [Dialog](../classes/Dialog.md) instance across all providers.

## Remarks

The dialog provider is chosen automatically from [DialogOptions.preferPanel](#preferpanel),
[DialogOptions.preferBSModal](#preferbsmodal), and feature detection (`hasBSModal()` / `hasUIDialog()`).
Provider-specific options can be injected via [DialogOptions.providerOptions](#provideroptions).

## Extended by

- [`MessageDialogOptions`](MessageDialogOptions.md)

## Properties

### autoDispose?

> `optional` **autoDispose**: `boolean`

When `true`, [Dialog.dispose](../classes/Dialog.md#dispose) is called automatically on close.

#### Default Value

`true`

***

### autoOpen?

> `optional` **autoOpen**: `boolean`

When `true`, the dialog opens immediately after construction.

#### Default Value

`true`

***

### backdrop?

> `optional` **backdrop**: `boolean` \| `"static"`

Backdrop behavior for Bootstrap modals; `"static"` prevents closing on outside click.

#### Default Value

`false`

***

### buttons?

> `optional` **buttons**: [`DialogButton`](DialogButton.md)[]

Buttons rendered in the dialog footer.

***

### centered?

> `optional` **centered**: `boolean`

Vertically centers a Bootstrap modal via `modal-dialog-centered`. When `false`, the modal is anchored at the
`--s-modal-top` theme token, so it grows downwards instead of moving as its content changes; combine with
[scrollable](#scrollable) to scroll its body once it reaches the bottom of the viewport.

#### Default Value

`true`

***

### closeButton?

> `optional` **closeButton**: `boolean`

Whether to render the header close (`×` / `btn-close`) button.

#### Default Value

`true`

***

### closeOnEscape?

> `optional` **closeOnEscape**: `boolean`

Whether pressing <kbd>Escape</kbd> closes the dialog, for a panel too. It does not while something else uses the key,
e.g. an open list, calendar or menu, or a cell that is edited.

#### Default Value

`true` for a dialog with a close button

***

### dialogClass?

> `optional` **dialogClass**: `string`

Extra CSS class(es) added to the root dialog element (`.modal`, `.ui-dialog`, or `.s-Panel`).

***

### element?

> `optional` **element**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\> \| (`element`) => `void`

Body element or a callback that populates the freshly created body element. Array-like values are treated as the content node.

***

### fade?

> `optional` **fade**: `boolean`

Enables fade animation for Bootstrap modals.

#### Default Value

`false` for message dialogs, `true` otherwise

***

### fullScreen?

> `optional` **fullScreen**: `boolean` \| `"sm-down"` \| `"md-down"` \| `"lg-down"` \| `"xl-down"` \| `"xxl-down"`

Applies a `modal-fullscreen[-{breakpoint}-down]` class. Only effective for Bootstrap modals.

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

***

### modal?

> `optional` **modal**: `boolean`

jQuery UI `modal` flag. Retained for backward compatibility; does not affect Bootstrap modals.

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

***

### onOpen()?

> `optional` **onOpen**: (`e?`) => `void`

Callback invoked after the dialog is opened.

#### Parameters

##### e?

`Event`

#### Returns

`void`

***

### preferBSModal?

> `optional` **preferBSModal**: `boolean`

When both providers are available, prefer Bootstrap modal over jQuery UI dialog.

#### Default Value

`true`

***

### preferPanel?

> `optional` **preferPanel**: `boolean`

Force inline panel mode even when modal / jQuery UI providers are available.

***

### providerOptions()?

> `optional` **providerOptions**: (`type`, `opt`) => `any`

Returns provider-specific options merged into the underlying call (Bootstrap modal options or jQuery UI dialog options).

#### Parameters

##### type

[`DialogProviderType`](../type-aliases/DialogProviderType.md)

Resolved provider type.

##### opt

`DialogOptions`

The resolved dialog options.

#### Returns

`any`

Provider-specific options object.

***

### scrollable?

> `optional` **scrollable**: `boolean`

Makes the Bootstrap modal body scrollable via `modal-dialog-scrollable`.

***

### size?

> `optional` **size**: `"md"` \| `"lg"` \| `"xl"` \| `"sm"`

Bootstrap modal size.

#### Default Value

`"lg"` for regular dialogs, `"md"` for message dialogs

***

### subtitle?

> `optional` **subtitle**: [`RenderableContent`](../type-aliases/RenderableContent.md)

A short subtitle shown under the title, see `Dialog.subtitle`.

***

### title?

> `optional` **title**: [`RenderableContent`](../type-aliases/RenderableContent.md)

Title shown in the dialog header: a text, or an element, e.g. a text with a badge after it.

***

### width?

> `optional` **width**: `number`

Initial width in pixels; only used by the jQuery UI dialog provider.
