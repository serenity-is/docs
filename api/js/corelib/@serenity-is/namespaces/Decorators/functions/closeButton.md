[@serenity-is/corelib](../../../../README.md) / [Decorators](../README.md) / closeButton

# Function: ~~closeButton()~~

> **closeButton**(`value?`): (`target`, `_context?`) => `void`

Defined in: [src/types/decorators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/decorators.ts)

Legacy decorator that attaches a [CloseButtonAttribute](../../../../classes/CloseButtonAttribute.md) to a dialog class.

## Parameters

### value?

`boolean` = `true`

Whether the dialog should show a close button. Defaults to `true`.

## Returns

(`target`, `_context?`) => `void`

Class decorator.

### Parameters

#### target

`Function`

#### \_context?

`any`

## Deprecated

Prefer `static override [Symbol.typeInfo] = classTypeInfo("...")` with [CloseButtonAttribute](../../../../classes/CloseButtonAttribute.md) metadata instead.
