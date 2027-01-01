[@serenity-is/corelib](../README.md) / PanelAttribute

# Class: PanelAttribute

Defined in: [src/types/attributes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/attributes.ts)

Indicates that a dialog should open as a side panel by default.
Panels are rendered docked to the side rather than as centered modals.

## Extends

- [`CustomAttribute`](CustomAttribute.md)

## Constructors

### Constructor

> **new PanelAttribute**(`value`): `PanelAttribute`

Creates a new PanelAttribute.

#### Parameters

##### value

`boolean` = `true`

Whether the dialog should prefer panel mode. Defaults to `true`.

#### Returns

`PanelAttribute`

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`constructor`](CustomAttribute.md#constructor)

## Properties

### value

> **value**: `boolean` = `true`

Whether the dialog should prefer panel mode. Defaults to `true`.

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`[typeInfo]`](CustomAttribute.md#typeinfo)
