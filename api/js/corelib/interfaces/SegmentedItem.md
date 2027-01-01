[@serenity-is/corelib](../README.md) / SegmentedItem

# Interface: SegmentedItem

Defined in: [src/ui/widgets/segmented.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx)

An item of a [Segmented](../functions/Segmented.md) control.

## Properties

### count?

> `optional` **count**: `string` \| `number`

A number, or a short text, shown in a badge after the text, e.g. how many records the item filters to.

***

### countColor?

> `optional` **countColor**: [`UtilityColor`](../type-aliases/UtilityColor.md)

The color of the badge of the [count](#count), e.g. `danger` or `success`, which is a neutral one by default.

***

### disabled?

> `optional` **disabled**: `boolean`

Whether the item can't be chosen.

***

### hint?

> `optional` **hint**: `string`

The tooltip of the item.

***

### icon?

> `optional` **icon**: [`AnyIconClass`](../type-aliases/AnyIconClass.md)

An icon before the text.

***

### text?

> `optional` **text**: `any`

The text of the item. An item without a text should have a [hint](#hint), which screen readers read then.

***

### value

> **value**: `string`

The value of the item.
