[@serenity-is/corelib](../README.md) / MessageDialogOptions

# Interface: MessageDialogOptions

Defined in: [src/base/dialogs.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx)

Options for helper message dialogs (`alertDialog`, `confirmDialog`, etc.).

## Remarks

Extends [DialogOptions](DialogOptions.md) with message-specific rendering flags.

## Extends

- [`DialogOptions`](DialogOptions.md)

## Extended by

- [`ConfirmDialogOptions`](ConfirmDialogOptions.md)

## Properties

### ~~htmlEncode?~~

> `optional` **htmlEncode**: `boolean`

Whether to HTML-encode string messages.

#### Default

`true`

#### Deprecated

Prefer passing a `RenderableContent` node or pre-sanitized HTML. When `false`, the string is sanitized via `sanitizeHtml`.

***

### preWrap?

> `optional` **preWrap**: `boolean`

Whether to preserve line breaks via `white-space: pre-wrap` on the message container.

#### Default

`true`

#### Remarks

Only applied when the message is a string; element messages manage their own styling.

## Inherited Members

From [`DialogOptions`](DialogOptions.md): [`autoDispose`](DialogOptions.md#autodispose), [`autoOpen`](DialogOptions.md#autoopen), [`backdrop`](DialogOptions.md#backdrop), [`buttons`](DialogOptions.md#buttons), [`centered`](DialogOptions.md#centered), [`closeButton`](DialogOptions.md#closebutton), [`closeOnEscape`](DialogOptions.md#closeonescape), [`dialogClass`](DialogOptions.md#dialogclass), [`element`](DialogOptions.md#element), [`fade`](DialogOptions.md#fade), [`fullScreen`](DialogOptions.md#fullscreen), [`height`](DialogOptions.md#height), [`modal`](DialogOptions.md#modal), [`onClose`](DialogOptions.md#onclose), [`onOpen`](DialogOptions.md#onopen), [`preferBSModal`](DialogOptions.md#preferbsmodal), [`preferPanel`](DialogOptions.md#preferpanel), [`providerOptions`](DialogOptions.md#provideroptions), [`scrollable`](DialogOptions.md#scrollable), [`size`](DialogOptions.md#size), [`subtitle`](DialogOptions.md#subtitle), [`title`](DialogOptions.md#title), [`width`](DialogOptions.md#width)
