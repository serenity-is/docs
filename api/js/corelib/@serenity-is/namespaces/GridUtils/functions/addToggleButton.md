[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / addToggleButton

# Function: addToggleButton()

> **addToggleButton**(`toolDiv`, `cssClass`, `callback`, `hint`, `initial?`): `void`

Defined in: [src/ui/helpers/gridutils.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx)

Adds a toggle button to a toolbar.

## Parameters

### toolDiv

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The toolbar element (or array-like of elements).

### cssClass

`string`

The CSS class to add to the button.

### callback

(`p1`) => `void`

Callback invoked with the new pressed state when toggled.

### hint

`string`

The tooltip text for the button.

### initial?

`boolean`

Optional initial pressed state.

## Returns

`void`
