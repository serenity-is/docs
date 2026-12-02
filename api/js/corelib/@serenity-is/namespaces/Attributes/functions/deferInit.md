[@serenity-is/corelib](../../../../README.md) / [Attributes](../README.md) / deferInit

# Function: deferInit()

> **deferInit**(`value`): [`DeferInitAttribute`](../../../../classes/DeferInitAttribute.md)

Defined in: [src/types/attributes.ts:164](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/attributes.ts#L164)

Creates a [DeferInitAttribute](../../../../classes/DeferInitAttribute.md).

## Parameters

### value

True to defer the initialization (default `true`), false to
initialize in the constructor, or `"optional"` to support both.

`boolean` | `"optional"`

## Returns

[`DeferInitAttribute`](../../../../classes/DeferInitAttribute.md)
