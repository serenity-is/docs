[@serenity-is/corelib](../README.md) / ValidationProvider

# Type Alias: ValidationProvider()

> **ValidationProvider** = (`value`, `element`, `params?`) => `boolean` \| `string`

Defined in: [src/base/validator.tsx:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx#L45)

Validation rule implementation.
- `boolean` return: `true` passes, `false` fails using the default message.
- `string` return: non-empty string fails and is used as the error message.

It can't return a promise, as a form is saved without waiting for its rules. Check such a value while it is saved instead.

## Parameters

### value

[`ValidationValue`](ValidationValue.md)

Current field value.

### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element being validated.

### params?

`any`

Optional rule parameter (e.g. min value, regex).

## Returns

`boolean` \| `string`

Validation result.
