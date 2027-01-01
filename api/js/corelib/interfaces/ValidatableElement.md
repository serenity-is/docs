[@serenity-is/corelib](../README.md) / ValidatableElement

# Interface: ValidatableElement

Defined in: [src/base/validator.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx)

An `HTMLElement` that can be validated (`input`, `select`, `textarea`, or `[contenteditable]`).
Extends `HTMLElement` with form-associated properties used by the validation engine.

## Extends

- `HTMLElement`

## Properties

### form?

> `optional` **form**: `HTMLFormElement`

Owning form element, if associated.

***

### name?

> `optional` **name**: `string`

Field name used as the validation key.

***

### type?

> `optional` **type**: `string`

Input type (e.g. `"text"`, `"checkbox"`, `"radio"`).

***

### value?

> `optional` **value**: `string`

Current string value of the element.
