[@serenity-is/corelib](../../../../README.md) / [Decorators](../README.md) / editor

# Function: ~~editor()~~

> **editor**(): (`target`, `_context?`) => `void`

Defined in: [src/types/decorators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/decorators.ts)

Legacy decorator that attaches an [EditorAttribute](../../../../classes/EditorAttribute.md) to an editor class.

## Returns

(`target`, `_context?`) => `void`

Class decorator.

### Parameters

#### target

`Function`

#### \_context?

`any`

## Deprecated

Prefer `static override [Symbol.typeInfo] = editorTypeInfo("...")` instead.
