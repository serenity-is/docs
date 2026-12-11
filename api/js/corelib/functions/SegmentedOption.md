[@serenity-is/corelib](../README.md) / SegmentedOption

# Function: SegmentedOption()

> **SegmentedOption**(`name`, `item`, `checked?`, `onChange?`): \[`HTMLInputElement`, `HTMLLabelElement`\]

Defined in: [src/ui/widgets/segmented.tsx:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/segmented.tsx#L75)

Creates one item of a [Segmented](Segmented.md) control: a radio button that is not seen, and its label, which looks like a
button. It is for the ones that build the group themselves, like the RadioButtonEditor.

## Parameters

### name

`string`

The name of the radio buttons of the group.

### item

[`SegmentedItem`](../interfaces/SegmentedItem.md)

The item.

### checked?

`boolean`

Whether it is the one that is on.

### onChange?

(`value`, `e`) => `void`

Called when it is chosen.

## Returns

\[`HTMLInputElement`, `HTMLLabelElement`\]

The radio button and its label.
