[@serenity-is/corelib](../README.md) / newBodyDiv

# Function: ~~newBodyDiv()~~

> **newBodyDiv**(): `HTMLDivElement`

Defined in: [src/compat/html-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/html-compat.ts)

Creates a new `<div>` and appends it to `document.body`.

## Returns

`HTMLDivElement`

The newly created and appended `HTMLDivElement`.

## Deprecated

Use `document.body.appendChild(document.createElement("div"))`.

## Remarks

Compat helper from `newBodyDiv`; prefer `document.createElement` + explicit append in new code.
