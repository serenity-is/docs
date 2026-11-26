[@serenity-is/corelib](../README.md) / RecordViewInfo

# Interface: RecordViewInfo

Defined in: [src/base/propertyitem.ts:70](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L70)

A record view of a [PropertyItem](PropertyItem.md), see [PropertyItem.recordViews](PropertyItem.md#recordviews).

## Properties

### params?

> `optional` **params**: `object`

Defined in: [src/base/propertyitem.ts:76](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L76)

The options of the view, including the `idField` that has the id of its record.

#### Index Signature

\[`key`: `string`\]: `any`

***

### placement?

> `optional` **placement**: `string`

Defined in: [src/base/propertyitem.ts:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L74)

Where the view is shown, e.g. `"trigger"` for a popup that the value opens; `"trigger"` when not set.

***

### type

> **type**: `string`

Defined in: [src/base/propertyitem.ts:72](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L72)

The key of the view type, e.g. `"MyProject.Northwind.CustomerHoverCard"`.
