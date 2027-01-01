[@serenity-is/corelib](../README.md) / SegmentedProps

# Interface: SegmentedProps

Defined in: [src/ui/widgets/segmented.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx)

The props of the [Segmented](../functions/Segmented.md) control.

## Properties

### class?

> `optional` **class**: `string`

More classes for the group.

***

### items

> **items**: [`SegmentedItem`](SegmentedItem.md)[]

The items, which should be a few with short texts, as they are side by side.

***

### label?

> `optional` **label**: `string`

What it switches, for screen readers.

***

### name

> **name**: `string`

The name of the radio buttons, which also gives their IDs, e.g. "view" gives "view_list".

***

### onChange()?

> `optional` **onChange**: (`value`, `e`) => `void`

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

> `optional` **size**: `"sm"` \| `"lg"`

`sm` for a small one, `lg` for a large one.

***

### value?

> `optional` **value**: `string`

The value of the item that is on.
