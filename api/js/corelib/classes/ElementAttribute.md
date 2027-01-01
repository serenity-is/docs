[@serenity-is/corelib](../README.md) / ElementAttribute

# Class: ElementAttribute

Defined in: [src/types/attributes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/attributes.ts)

Specifies the root element tag for a widget (e.g. `"div"`, `"span"`).
Used by the widget factory to create the default DOM element.

## Extends

- [`CustomAttribute`](CustomAttribute.md)

## Constructors

### Constructor

> **new ElementAttribute**(`value`): `ElementAttribute`

Creates a new ElementAttribute.

#### Parameters

##### value

`string`

Tag name for the widget's root element (e.g. `"div"`).

#### Returns

`ElementAttribute`

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`constructor`](CustomAttribute.md#constructor)

## Properties

### value

> **value**: `string`

Tag name for the widget's root element (e.g. `"div"`).

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`[typeInfo]`](CustomAttribute.md#typeinfo)
