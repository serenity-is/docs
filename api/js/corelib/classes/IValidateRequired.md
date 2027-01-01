[@serenity-is/corelib](../README.md) / IValidateRequired

# Abstract Class: IValidateRequired

Defined in: [src/interfaces/ivalidaterequired.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/ivalidaterequired.ts)

Type token for editors that support a required-field flag.

## Constructors

### Constructor

> **new IValidateRequired**(): `IValidateRequired`

#### Returns

`IValidateRequired`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### get\_required()

> **get\_required**(): `boolean`

Gets whether a value is required.

#### Returns

`boolean`

True if required.

***

### set\_required()

> **set\_required**(`value`): `void`

Sets whether a value is required.

#### Parameters

##### value

`boolean`

True to require a value.

#### Returns

`void`
