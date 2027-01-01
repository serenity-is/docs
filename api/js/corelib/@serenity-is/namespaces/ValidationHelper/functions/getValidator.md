[@serenity-is/corelib](../../../../README.md) / [ValidationHelper](../README.md) / getValidator

# Function: getValidator()

> **getValidator**(`elem`): [`Validator`](../../../../classes/Validator.md)

Defined in: [src/compat/validation.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/validation.ts)

Gets the [Validator](../../../../classes/Validator.md) instance associated with the given element.

## Parameters

### elem

`ArrayLike`\<`HTMLElement`\> \| `HTMLElement`

The form/element (or array-like wrapper) to look up the validator for.

## Returns

[`Validator`](../../../../classes/Validator.md)

The existing [Validator](../../../../classes/Validator.md) instance, or `null`/`undefined` if none is attached.
