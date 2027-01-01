[@serenity-is/corelib](../README.md) / IGetEditValue

# Abstract Class: IGetEditValue

Defined in: [src/interfaces/igeteditvalue.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/igeteditvalue.ts)

Type token for editors that can write their value into a target object.

## Constructors

### Constructor

> **new IGetEditValue**(): `IGetEditValue`

#### Returns

`IGetEditValue`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Writes the editor value into the target object.

#### Parameters

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

Property metadata for the field.

##### target

`any`

Object to populate.

#### Returns

`void`
