[@serenity-is/corelib](../README.md) / RecordViewInfo

# Interface: RecordViewInfo

Defined in: [src/base/propertyitem.ts:84](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L84)

A record view of a [PropertyItem](PropertyItem.md), see [PropertyItem.recordViews](PropertyItem.md#recordviews).

## Properties

### params?

> `optional` **params**: `object`

Defined in: [src/base/propertyitem.ts:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L90)

The options of the view, including the `idField` that has the id of its record.

#### Index Signature

\[`key`: `string`\]: `any`

***

### placement?

> `optional` **placement**: `string`

Defined in: [src/base/propertyitem.ts:88](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L88)

Where the view is shown, e.g. `"trigger"` for a popup that the value opens; `"trigger"` when not set.

***

### type

> **type**: `string`

Defined in: [src/base/propertyitem.ts:86](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L86)

The key of the view type, e.g. `"MyProject.Northwind.CustomerHoverCard"`.
