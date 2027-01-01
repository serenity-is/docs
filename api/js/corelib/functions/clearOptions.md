[@serenity-is/corelib](../README.md) / clearOptions

# Function: ~~clearOptions()~~

> **clearOptions**(`select`): `void`

Defined in: [src/compat/html-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/html-compat.ts)

Removes all child options/content from a `<select>` element.

## Parameters

### select

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like/jQuery-like wrapper containing it.

## Returns

`void`

## Deprecated

Use `select.replaceChildren()`.

## Remarks

Resolves array-like wrappers via `isArrayLike` and clears with `innerHTML = ''`. No-op if the resolved element is falsy. Compat helper from `clearOptions`.
