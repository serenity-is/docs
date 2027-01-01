[@serenity-is/corelib](../README.md) / IStringValue

# Abstract Class: IStringValue

Defined in: [src/interfaces/istringvalue.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/istringvalue.ts)

Type token for editors that expose a string value.

## Constructors

### Constructor

> **new IStringValue**(): `IStringValue`

#### Returns

`IStringValue`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### get\_value()

> **get\_value**(): `string`

Gets the current string value.

#### Returns

`string`

Current value.

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the string value.

#### Parameters

##### value

`string`

New value to assign.

#### Returns

`void`
