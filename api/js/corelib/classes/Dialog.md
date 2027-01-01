[@serenity-is/corelib](../README.md) / Dialog

# Class: Dialog

Defined in: [src/base/dialogs.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx)

Unified wrapper over jQuery UI dialogs, Bootstrap modals, and Serenity inline panels.

## Remarks

Provider selection is automatic: `preferPanel` wins, otherwise jQuery UI vs. Bootstrap
is chosen via [hasUIDialog](../functions/hasUIDialog.md), [hasBSModal](../functions/hasBSModal.md), and `preferBSModal`.
Lifecycle events (`panel*`, `dialog*`, `show.bs.modal` / `hide.bs.modal`) are normalized
so that [Dialog.onOpen](#onopen) / [Dialog.onClose](#onclose) work uniformly across providers.

## Example

```ts
const dlg = new Dialog({
  title: "Hello",
  element: el => el.append("Content"),
  buttons: [okDialogButton(), cancelDialogButton()]
});
dlg.onClose(result => console.log(result));
```

## Constructors

### Constructor

> **new Dialog**(`opt?`): `Dialog`

Creates a new dialog.

#### Parameters

##### opt?

[`DialogOptions`](../interfaces/DialogOptions.md)

Configuration for the dialog; merged over [Dialog.defaults](#defaults).

#### Returns

`Dialog`

#### Remarks

The concrete provider (panel / jQuery UI / Bootstrap) is resolved from availability
and `preferPanel` / `preferBSModal` flags.

## Properties

### defaults

> `static` **defaults**: [`DialogOptions`](../interfaces/DialogOptions.md)

Default options applied to every [Dialog](Dialog.md) before caller-supplied `opt` is merged.

***

### messageDefaults

> `static` **messageDefaults**: [`MessageDialogOptions`](../interfaces/MessageDialogOptions.md)

Default options applied to helper message dialogs (`alertDialog`, `confirmDialog`, etc.).

## Accessors

### result

#### Get Signature

> **get** **result**(): `string`

Result code of the last button that closed the dialog.

##### Returns

`string`

The result string (e.g. `"ok"`, `"yes"`, `"cancel"`) or `null`/`undefined` when not yet closed.

##### Remarks

Mirrors `element.dataset.dialogResult`; survives disposal via the fallback field.

***

### type

#### Get Signature

> **get** **type**(): [`DialogProviderType`](../type-aliases/DialogProviderType.md)

Identifies the backing provider for this instance.

##### Returns

[`DialogProviderType`](../type-aliases/DialogProviderType.md)

`"bsmodal"`, `"uidialog"`, or `"panel"`, or `null` when the element is not attached or the dialog was disposed.

## Methods

### close()

#### Call Signature

> **close**(): `this`

Closes the dialog and reports a `null` result.

##### Returns

`this`

The dialog instance for chaining.

#### Call Signature

> **close**(`result`): `this`

Closes the dialog with an explicit result code.

##### Parameters

###### result

`string`

Value stored in `dataset.dialogResult` and passed to `onClose` handlers.

##### Returns

`this`

The dialog instance for chaining.

***

### dispose()

> **dispose**(): `void`

Disposes the dialog, removing it from the DOM and unbinding event handlers.

#### Returns

`void`

#### Remarks

Handles all three providers: destroys a jQuery UI dialog, disposes a Bootstrap modal instance, or removes the panel markup. Falls back to plain DOM removal when no library is present. Safe to call multiple times.

***

### getContentNode()

> **getContentNode**(): `HTMLElement`

Gets the body / content node of the dialog (`.modal-body`, `.panel-body`, or `.ui-dialog-content`).

#### Returns

`HTMLElement`

The content element, or the raw `el` supplied at construction.

***

### getDialogNode()

> **getDialogNode**(): `HTMLElement`

Gets the root dialog element (`.modal`, `.ui-dialog`, or `.s-Panel`).

#### Returns

`HTMLElement`

The root element, or `null` when not found.

***

### getEventsNode()

> **getEventsNode**(): `HTMLElement`

Gets the node that receives open/close lifecycle events (`.modal`, `.panel-body`, or `.ui-dialog-content`).

#### Returns

`HTMLElement`

The events node, or a fallback lookup via the root element.

***

### getFooterNode()

> **getFooterNode**(): `HTMLElement`

Gets the footer element (`.modal-footer`, `.panel-footer`, or `.ui-dialog-footer`), if present.

#### Returns

`HTMLElement`

The footer element or `null` when there is none.

***

### getHeaderNode()

> **getHeaderNode**(): `HTMLElement`

Gets the header element (`.modal-header`, `.panel-titlebar`, or `.ui-dialog-titlebar`), if present.

#### Returns

`HTMLElement`

The header element or `null` when there is none.

***

### onClose()

> **onClose**(`handler`, `opt?`): `this`

Subscribes to the dialog close event.

#### Parameters

##### handler

(`result?`, `e?`) => `void`

Callback invoked with the dialog result and the close event. Call `preventDefault()` on the event to cancel closing when `opt.before` is `true`.

##### opt?

`object`

Subscription options.

###### before?

`boolean`

When `true`, listens to the cancellable *before-close* event (`panelbeforeclose` / `dialogbeforeclose` / `hide.bs.modal`).

###### oneOff?

`boolean`

When `true`, the handler is removed after the first invocation. Defaults to `true` unless `before` is `true`.

#### Returns

`this`

The dialog instance for chaining.

***

### onOpen()

> **onOpen**(`handler`, `opt?`): `this`

Subscribes to the dialog open event.

#### Parameters

##### handler

(`e?`) => `void`

Callback invoked when the dialog is opened; `preventDefault()` cancels the open when `opt.before` is `true`.

##### opt?

`object`

Subscription options.

###### before?

`boolean`

When `true`, listens to the cancellable *before-open* event (`panelbeforeopen` / `dialogbeforeopen` / `show.bs.modal`).

###### oneOff?

`boolean`

Auto-remove after first invocation. Defaults to `true` unless `before` is `true`.

#### Returns

`this`

The dialog instance for chaining.

***

### open()

> **open**(): `this`

Opens the dialog.

#### Returns

`this`

The dialog instance for chaining.

#### Remarks

Dispatches the provider-specific show command (`openPanel`, `jQuery.dialog("open")`, or `bootstrap.Modal.show`).

***

### subtitle()

> **subtitle**(`value`): `this`

Sets a short subtitle under the title of the dialog, e.g. whose record it is. It is a `div.subtitle-text` in
the header, after its other contents, which the themes show on a line of its own under the title.

#### Parameters

##### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null or an empty string to remove it.

#### Returns

`this`

The dialog instance for chaining.

***

### title()

#### Call Signature

> **title**(): `string`

Gets the current title text of the dialog.

##### Returns

`string`

The header title text, or `undefined` when the dialog has no header.

#### Call Signature

> **title**(`value`): `this`

Sets the title text of the dialog.

##### Parameters

###### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

New title text to display in the header.

##### Returns

`this`

The dialog instance for chaining.

***

### getInstance()

> `static` **getInstance**(`el`): `Dialog`

Gets the dialog instance for the specified element.

#### Parameters

##### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The dialog body element (.s-Panel, .ui-dialog-content, or .modal-body) or the root element (.modal, .ui-dialog, .s-Panel)

#### Returns

`Dialog`

The dialog instance, or null if the element is not a dialog.

***

### onClose()

> `static` **onClose**(`el`, `handler`, `opt?`): `void`

Static helper that subscribes to the close event for a dialog element that may not yet be instantiated.

#### Parameters

##### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Dialog body element (`.s-Panel`, `.ui-dialog-content`, or `.modal-body`) or an array-like wrapper.

##### handler

(`result?`, `e?`) => `void`

Callback invoked with the dialog result and the close event; `preventDefault()` cancels the close when `opt.before` is `true`.

##### opt?

`object`

Subscription options.

###### before?

`boolean`

Listen to the cancellable *before-close* event.

###### oneOff?

`boolean`

Auto-remove after first invocation. Defaults to `true` unless `before` is `true`.

#### Returns

`void`

***

### onOpen()

> `static` **onOpen**(`el`, `handler`, `opt?`): `void`

Static helper that subscribes to the open event for a dialog element that may not yet be instantiated.

#### Parameters

##### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Dialog body element (`.s-Panel`, `.ui-dialog-content`, or `.modal-body`) or an array-like wrapper.

##### handler

(`e?`) => `void`

Callback invoked when the dialog is opened; `preventDefault()` cancels the open when `opt.before` is `true`.

##### opt?

`object`

Subscription options.

###### before?

`boolean`

Listen to the cancellable *before-open* event.

###### oneOff?

`boolean`

Auto-remove after first invocation. Defaults to `true` unless `before` is `true`.

#### Returns

`void`
