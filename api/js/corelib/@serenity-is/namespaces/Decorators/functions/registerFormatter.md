[@serenity-is/corelib](../../../../README.md) / [Decorators](../README.md) / registerFormatter

# Function: registerFormatter()

> **registerFormatter**(`nameOrIntf?`, `intf2?`): (`target`, `_context?`) => `void`

Defined in: [src/types/decorators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/decorators.ts)

Registers a formatter class.

## Parameters

### nameOrIntf?

`string` \| [`InterfaceType`](../../../../type-aliases/InterfaceType.md)[]

Full type name or interface list (default `[ISlickFormatter]`).

### intf2?

[`InterfaceType`](../../../../type-aliases/InterfaceType.md)[]

Additional interfaces.

## Returns

(`target`, `_context?`) => `void`

Class decorator.

### Parameters

#### target

`Function`

#### \_context?

`any`
