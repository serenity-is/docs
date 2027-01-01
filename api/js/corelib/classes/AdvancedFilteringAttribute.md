[@serenity-is/corelib](../README.md) / AdvancedFilteringAttribute

# Class: AdvancedFilteringAttribute

Defined in: [src/types/attributes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/attributes.ts)

Indicates whether a grid should expose the advanced filter editor.
When disabled the filter panel and advanced filter dialog are hidden.

## Extends

- [`CustomAttribute`](CustomAttribute.md)

## Constructors

### Constructor

> **new AdvancedFilteringAttribute**(`value`): `AdvancedFilteringAttribute`

Creates a new AdvancedFilteringAttribute.

#### Parameters

##### value

`boolean` = `true`

Whether advanced filtering should be enabled. Defaults to `true`.

#### Returns

`AdvancedFilteringAttribute`

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`constructor`](CustomAttribute.md#constructor)

## Properties

### value

> **value**: `boolean` = `true`

Whether advanced filtering should be enabled. Defaults to `true`.

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`CustomAttribute`](CustomAttribute.md).[`[typeInfo]`](CustomAttribute.md#typeinfo)
