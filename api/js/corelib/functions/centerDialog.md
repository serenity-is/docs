[@serenity-is/corelib](../README.md) / centerDialog

# Function: ~~centerDialog()~~

> **centerDialog**(`el`): `void`

Defined in: [src/compat/layout.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts)

Centers a jQuery UI dialog containing the given element within the viewport.
Compat shim for `centerDialog`. Requires jQuery and jQuery UI `position`; clamps negative `left` / `top` to `0`.

## Parameters

### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

An element inside the dialog (e.g., `.ui-dialog-content`) or the dialog element itself; array-like collections use the first element.

## Returns

`void`

## Deprecated

Prefer native dialog centering or Bootstrap modal positioning. Kept for legacy jQuery UI dialogs.
