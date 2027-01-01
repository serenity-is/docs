[@serenity-is/corelib](../README.md) / IQuickFiltering

# Abstract Class: IQuickFiltering

Defined in: [src/ui/filtering/iquickfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/iquickfiltering.ts)

Interface for filtering handlers that can initialize a quick filter.

## Constructors

### Constructor

> **new IQuickFiltering**(): `IQuickFiltering`

#### Returns

`IQuickFiltering`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### initQuickFilter()

> **initQuickFilter**(`filter`): `void`

Initializes a quick filter for this field.

#### Parameters

##### filter

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>

#### Returns

`void`
