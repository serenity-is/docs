[@serenity-is/corelib](../README.md) / IBooleanValue

# Abstract Class: IBooleanValue

Defined in: [src/interfaces/ibooleanvalue.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/ibooleanvalue.ts)

Type token for widgets/editors that expose a boolean value.
Implement [IBooleanValue.get\_value](#get_value) / [IBooleanValue.set\_value](#set_value) and register with the interface type system.

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### get\_value()

> **get\_value**(): `boolean`

Gets the current boolean value.

#### Returns

`boolean`

Current value.

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the boolean value.

#### Parameters

##### value

`boolean`

New value to assign.

#### Returns

`void`
