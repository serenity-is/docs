[@serenity-is/corelib](../README.md) / IReadOnly

# Abstract Class: IReadOnly

Defined in: [src/interfaces/ireadonly.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/ireadonly.ts)

Type token for widgets that support read-only mode.

## Constructors

### Constructor

> **new IReadOnly**(): `IReadOnly`

#### Returns

`IReadOnly`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Gets whether the widget is read-only.

#### Returns

`boolean`

True if read-only.

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Sets read-only state.

#### Parameters

##### value

`boolean`

True to make read-only, false to make editable.

#### Returns

`void`
