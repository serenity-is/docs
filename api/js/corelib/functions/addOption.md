[@serenity-is/corelib](../README.md) / addOption

# Function: addOption()

> **addOption**(`select`, `key`, `text`): `void`

Defined in: [src/compat/html-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/html-compat.ts)

Appends an `<option>` to a `<select>` element.

## Parameters

### select

`ArrayLike`\<`HTMLElement`\> \| `HTMLSelectElement`

Target `<select>` or array-like/jQuery-like wrapper containing it.

### key

`string`

Value attribute for the option (`null`/`undefined` → `""`).

### text

`string`

Display text for the option (`null`/`undefined` → `""`).

## Returns

`void`

## Remarks

Creates an `HTMLOptionElement` via `document.createElement("option")`. No-op if the resolved select element is falsy. Compat helper from `addOption`.
