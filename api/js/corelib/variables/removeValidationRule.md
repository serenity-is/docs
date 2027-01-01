[@serenity-is/corelib](../README.md) / removeValidationRule

# Variable: removeValidationRule()

> `const` **removeValidationRule**: (`element`, `uniqueName`) => `void` = `Validator.removeCustomRule`

Defined in: [src/base/validator.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx)

Alias for [Validator.removeCustomRule](../classes/Validator.md#removecustomrule).

Removes a custom validation callback previously added with [Validator.addCustomRule](../classes/Validator.md#addcustomrule).

## Parameters

### element

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like collection.

### uniqueName

`string`

Key under which the rule was registered.

## Returns

`void`
