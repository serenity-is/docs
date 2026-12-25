[@serenity-is/corelib](../README.md) / ValidationErrorItem

# Interface: ValidationErrorItem

Defined in: [src/base/validator.tsx:54](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx#L54)

Single validation failure entry.

## Properties

### element

> **element**: [`ValidatableElement`](ValidatableElement.md)

Defined in: [src/base/validator.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx#L58)

Element that failed validation.

***

### message

> **message**: `string`

Defined in: [src/base/validator.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx#L56)

Localized error message to display.

***

### method?

> `optional` **method**: `string`

Defined in: [src/base/validator.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx#L60)

Name of the rule / method that failed (e.g. `"required"`, `"email"`).
