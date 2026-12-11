[@serenity-is/corelib](../README.md) / SegmentedProps

# Interface: SegmentedProps

Defined in: [src/ui/widgets/segmented.tsx:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L26)

The props of the [Segmented](../functions/Segmented.md) control.

## Properties

### class?

> `optional` **class**: `string`

Defined in: [src/ui/widgets/segmented.tsx:40](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L40)

More classes for the group.

***

### items

> **items**: [`SegmentedItem`](SegmentedItem.md)[]

Defined in: [src/ui/widgets/segmented.tsx:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L30)

The items, which should be a few with short texts, as they are side by side.

***

### label?

> `optional` **label**: `string`

Defined in: [src/ui/widgets/segmented.tsx:36](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L36)

What it switches, for screen readers.

***

### name

> **name**: `string`

Defined in: [src/ui/widgets/segmented.tsx:28](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L28)

The name of the radio buttons, which also gives their IDs, e.g. "view" gives "view_list".

***

### onChange()?

> `optional` **onChange**: (`value`, `e`) => `void`

Defined in: [src/ui/widgets/segmented.tsx:34](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L34)

Called with the value of the item that is chosen.

#### Parameters

##### value

`string`

##### e

`Event`

#### Returns

`void`

***

### size?

> `optional` **size**: `"lg"` \| `"sm"`

Defined in: [src/ui/widgets/segmented.tsx:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L38)

`sm` for a small one, `lg` for a large one.

***

### value?

> `optional` **value**: `string`

Defined in: [src/ui/widgets/segmented.tsx:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L32)

The value of the item that is on.
