[@serenity-is/corelib](../README.md) / RecordViewInfo

# Interface: RecordViewInfo

Defined in: [src/base/propertyitem.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts)

A record view of a [PropertyItem](PropertyItem.md), see [PropertyItem.recordViews](PropertyItem.md#recordviews).

## Properties

### params?

> `optional` **params**: `object`

The options of the view, including the `idField` that has the id of its record.

#### Index Signature

\[`key`: `string`\]: `any`

***

### placement?

> `optional` **placement**: `string`

Where the view is shown, e.g. `"trigger"` for a popup that the value opens; `"trigger"` when not set.

***

### type

> **type**: `string`

The key of the view type, e.g. `"MyProject.Northwind.CustomerHoverCard"`.
