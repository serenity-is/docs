[@serenity-is/corelib](../README.md) / ClientValidationRule

# Interface: ClientValidationRule

Defined in: [src/base/propertyitem.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts)

A validation rule of a field as the server sends it, from a validation attribute of its property, e.g. ValidateRange,
which is checked by the rule of the same name registered with [registerValidationRule](../functions/registerValidationRule.md).

## Properties

### message?

> `optional` **message**: `string`

The message as it is, used when there is no text of the key. The default message of the rule is used without both.

***

### params?

> `optional` **params**: `any`

The parameters of the rule, e.g. `[1, 10]` for a range.

***

### rule

> **rule**: `string`

The name of the rule, e.g. `range`.

***

### textKey?

> `optional` **textKey**: `string`

The local text key of the message, used when it has a text.
