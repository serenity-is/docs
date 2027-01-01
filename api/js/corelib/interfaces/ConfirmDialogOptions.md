[@serenity-is/corelib](../README.md) / ConfirmDialogOptions

# Interface: ConfirmDialogOptions

Defined in: [src/base/dialogs.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx)

Additional options for [confirmDialog](../functions/confirmDialog.md).

## Remarks

Extends [MessageDialogOptions](MessageDialogOptions.md) with callbacks for the secondary buttons.

## Extends

- [`MessageDialogOptions`](MessageDialogOptions.md)

## Properties

### cancelButton?

> `optional` **cancelButton**: `boolean`

When `true`, an extra Cancel button (`result` `"cancel"`) is rendered alongside Yes/No.

***

### defaultButton?

> `optional` **defaultButton**: `"yes"` \| `"no"` \| `"cancel"`

The button that has the focus when the dialog opens, so that Enter or Space presses it: `"yes"` by default.
Pass `"no"`, or `"cancel"` with `cancelButton`, for a confirmation of something that can't be undone, e.g. a
delete, so that a key pressed by habit does not do it.

***

### onCancel()?

> `optional` **onCancel**: () => `void`

Callback invoked when the Cancel button is clicked (only when `cancelButton` is `true`).

#### Returns

`void`

***

### onNo()?

> `optional` **onNo**: () => `void`

Callback invoked when the No button is clicked.

#### Returns

`void`

## Inherited Members

From [`MessageDialogOptions`](MessageDialogOptions.md): ~~[`htmlEncode`](MessageDialogOptions.md#htmlencode)~~, [`preWrap`](MessageDialogOptions.md#prewrap)

From [`DialogOptions`](DialogOptions.md): [`autoDispose`](DialogOptions.md#autodispose), [`autoOpen`](DialogOptions.md#autoopen), [`backdrop`](DialogOptions.md#backdrop), [`buttons`](DialogOptions.md#buttons), [`centered`](DialogOptions.md#centered), [`closeButton`](DialogOptions.md#closebutton), [`closeOnEscape`](DialogOptions.md#closeonescape), [`dialogClass`](DialogOptions.md#dialogclass), [`element`](DialogOptions.md#element), [`fade`](DialogOptions.md#fade), [`fullScreen`](DialogOptions.md#fullscreen), [`height`](DialogOptions.md#height), [`modal`](DialogOptions.md#modal), [`onClose`](DialogOptions.md#onclose), [`onOpen`](DialogOptions.md#onopen), [`preferBSModal`](DialogOptions.md#preferbsmodal), [`preferPanel`](DialogOptions.md#preferpanel), [`providerOptions`](DialogOptions.md#provideroptions), [`scrollable`](DialogOptions.md#scrollable), [`size`](DialogOptions.md#size), [`subtitle`](DialogOptions.md#subtitle), [`title`](DialogOptions.md#title), [`width`](DialogOptions.md#width)
