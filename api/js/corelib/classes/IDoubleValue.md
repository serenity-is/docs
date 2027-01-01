[@serenity-is/corelib](../README.md) / IDoubleValue

# Abstract Class: IDoubleValue

Defined in: [src/interfaces/idoublevalue.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/idoublevalue.ts)

Type token for editors that expose a numeric (double) value.

## Constructors

### Constructor

> **new IDoubleValue**(): `IDoubleValue`

#### Returns

`IDoubleValue`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### get\_value()

> **get\_value**(): `any`

Gets the current numeric value.

#### Returns

`any`

Current value (number or null/undefined).

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the numeric value.

#### Parameters

##### value

`any`

New value to assign.

#### Returns

`void`
