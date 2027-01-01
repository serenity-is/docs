[@serenity-is/corelib](../README.md) / ISetEditValue

# Abstract Class: ISetEditValue

Defined in: [src/interfaces/iseteditvalue.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/iseteditvalue.ts)

Type token for editors that can be populated from a source object.

## Constructors

### Constructor

> **new ISetEditValue**(): `ISetEditValue`

#### Returns

`ISetEditValue`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

Populates the editor from a source object.

#### Parameters

##### source

`any`

Object containing property values.

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

Property metadata for the field.

#### Returns

`void`
