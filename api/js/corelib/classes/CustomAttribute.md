[@serenity-is/corelib](../README.md) / CustomAttribute

# Abstract Class: CustomAttribute

Defined in: [src/base/system.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system.ts)

Base class for all Serenity custom attributes (metadata attached to types).
Attributes are stored on `typeInfo.customAttributes` and queried via
[getCustomAttribute](../functions/getCustomAttribute.md) / [hasCustomAttribute](../functions/hasCustomAttribute.md).

## Extended by

- [`AdvancedFilteringAttribute`](AdvancedFilteringAttribute.md)
- [`CloseButtonAttribute`](CloseButtonAttribute.md)
- [`DeferInitAttribute`](DeferInitAttribute.md)
- [`EditorAttribute`](EditorAttribute.md)
- [`ElementAttribute`](ElementAttribute.md)
- [`EnumKeyAttribute`](EnumKeyAttribute.md)
- [`MaximizableAttribute`](MaximizableAttribute.md)
- [`OptionAttribute`](OptionAttribute.md)
- [`PanelAttribute`](PanelAttribute.md)
- [`ResizableAttribute`](ResizableAttribute.md)
- [`StaticPanelAttribute`](StaticPanelAttribute.md)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>
