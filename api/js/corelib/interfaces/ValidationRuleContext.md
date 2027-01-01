[@serenity-is/corelib](../README.md) / ValidationRuleContext

# Interface: ValidationRuleContext

Defined in: [src/base/validationrule.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validationrule.ts)

What a validation rule is checked with, besides the value and its parameters.

## Properties

### element?

> `optional` **element**: `HTMLElement`

The element being validated, e.g. the input of an editor.

***

### getValue()?

> `optional` **getValue**: (`field`) => `any`

Gets the value of another field of the form, e.g. for a rule comparing two fields.

#### Parameters

##### field

`string`

#### Returns

`any`
