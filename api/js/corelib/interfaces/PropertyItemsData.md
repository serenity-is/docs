[@serenity-is/corelib](../README.md) / PropertyItemsData

# Interface: PropertyItemsData

Defined in: [src/base/propertyitem.ts:275](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L275)

Metadata bundle for a form or columns set.

## Properties

### additionalItems

> **additionalItems**: [`PropertyItem`](PropertyItem.md)[]

Defined in: [src/base/propertyitem.ts:279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L279)

Extra fields not shown by default but available via column picker or customization (e.g. audit fields).

***

### items

> **items**: [`PropertyItem`](PropertyItem.md)[]

Defined in: [src/base/propertyitem.ts:277](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L277)

Primary fields / columns in display order.

***

### labelPlacement?

> `optional` **labelPlacement**: `"top"` \| `"side"`

Defined in: [src/base/propertyitem.ts:292](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L292)

Where the labels of the fields of the form are, from the `LabelPlacementAttribute` on the form class: "side",
beside the editors, or "top", over them. Without it, `PropertyGrid.defaultOptions.labelPlacement` applies.

***

### recordViews?

> `optional` **recordViews**: [`RecordViewInfo`](RecordViewInfo.md)[]

Defined in: [src/base/propertyitem.ts:287](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L287)

The record views of the columns class as a whole, e.g. a card view that is an alternate view of the rows of the
grid, from the `RecordViewTypeAttribute`s on the class. The ones of a property are on its item, see
[PropertyItem.recordViews](PropertyItem.md#recordviews).

***

### revision?

> `optional` **revision**: `number`

Defined in: [src/base/propertyitem.ts:281](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L281)

Optional revision number for the property items (0 or undefined means no revision).
