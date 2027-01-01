[@serenity-is/corelib](../README.md) / StaticPanelAttribute

# Class: StaticPanelAttribute

Defined in: [src/types/attributes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/attributes.ts)

Indicates that the widget should render as a static panel (plain div embedded
in the page without title bar / modal behavior).
Useful for embedding widgets directly in page layout.

## Extends

- [`CustomAttribute`](CustomAttribute.md)

## Constructors

### Constructor

> **new StaticPanelAttribute**(`value?`): `StaticPanelAttribute`

Creates a new [StaticPanelAttribute](StaticPanelAttribute.md).

#### Parameters

##### value?

`boolean` = `true`

Whether the widget should render as a static panel. Defaults to `true`.

#### Returns

`StaticPanelAttribute`

## Properties

### value

> **value**: `boolean` = `true`

Whether the widget should render as a static panel. Defaults to `true`.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`[Symbol.typeInfo]`](CustomAttribute.md#symboltypeinfo)
