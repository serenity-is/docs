[@serenity-is/corelib](../README.md) / SegmentedItem

# Interface: SegmentedItem

Defined in: [src/ui/widgets/segmented.tsx:6](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L6)

An item of a [Segmented](../functions/Segmented.md) control.

## Properties

### count?

> `optional` **count**: `string` \| `number`

Defined in: [src/ui/widgets/segmented.tsx:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L14)

A number, or a short text, shown in a badge after the text, e.g. how many records the item filters to.

***

### countColor?

> `optional` **countColor**: [`UtilityColor`](../type-aliases/UtilityColor.md)

Defined in: [src/ui/widgets/segmented.tsx:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L16)

The color of the badge of the [count](#count), e.g. `danger` or `success`, which is a neutral one by default.

***

### disabled?

> `optional` **disabled**: `boolean`

Defined in: [src/ui/widgets/segmented.tsx:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L20)

Whether the item can't be chosen.

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/ui/widgets/segmented.tsx:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L18)

The tooltip of the item.

***

### icon?

> `optional` **icon**: [`AnyIconClass`](../type-aliases/AnyIconClass.md)

Defined in: [src/ui/widgets/segmented.tsx:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L12)

An icon before the text.

***

### text?

> `optional` **text**: `any`

Defined in: [src/ui/widgets/segmented.tsx:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L10)

The text of the item. An item without a text should have a [hint](#hint), which screen readers read then.

***

### value

> **value**: `string`

Defined in: [src/ui/widgets/segmented.tsx:8](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L8)

The value of the item.
