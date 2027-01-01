[@serenity-is/corelib](../README.md) / addEmptyOption

# Function: ~~addEmptyOption()~~

> **addEmptyOption**(`select`): `void`

Defined in: [src/compat/html-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/html-compat.ts)

Appends an empty (placeholder) option to a `<select>` element.

## Parameters

### select

`ArrayLike`\<`HTMLElement`\> \| `HTMLSelectElement`

Target `<select>` or array-like/jQuery-like wrapper containing it.

## Returns

`void`

## Deprecated

Use [addOption](addOption.md) with an empty key.

## Remarks

Uses [SelectEditorTexts.EmptyItemText](../variables/SelectEditorTexts.md) as the display text and `""` as the value; delegates to [addOption](addOption.md). Compat helper from `addEmptyOption`.
