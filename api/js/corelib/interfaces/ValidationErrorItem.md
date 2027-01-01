[@serenity-is/corelib](../README.md) / ValidationErrorItem

# Interface: ValidationErrorItem

Defined in: [src/base/validator.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx)

Single validation failure entry.

## Properties

### element

> **element**: [`ValidatableElement`](ValidatableElement.md)

Element that failed validation.

***

### message

> **message**: `string`

Localized error message to display.

***

### method?

> `optional` **method**: `string`

Name of the rule / method that failed (e.g. `"required"`, `"email"`).
