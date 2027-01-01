[@serenity-is/corelib](../../../../README.md) / [Decorators](../README.md) / filterable

# Variable: ~~filterable()~~

> `const` **filterable**: (`value?`) => (`target`, `_context?`) => `void` = `advancedFiltering`

Defined in: [src/types/decorators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/decorators.ts)

Legacy decorator that attaches an [AdvancedFilteringAttribute](../../../../classes/AdvancedFilteringAttribute.md) to a grid class.
[DEPRECATED] Prefer `static override [Symbol.typeInfo]` with [AdvancedFilteringAttribute](../../../../classes/AdvancedFilteringAttribute.md) metadata instead.

## Parameters

### value?

`boolean` = `true`

Whether advanced filtering should be enabled. Defaults to `true`.

## Returns

(`target`, `_context?`) => `void`

Class decorator.

### Parameters

#### target

`Function`

#### \_context?

`any`

## Deprecated

Use `advancedFiltering` instead
