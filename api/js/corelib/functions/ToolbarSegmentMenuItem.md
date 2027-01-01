[@serenity-is/corelib](../README.md) / ToolbarSegmentMenuItem

# Function: ToolbarSegmentMenuItem()

> **ToolbarSegmentMenuItem**(`tb`, `seg`): `HTMLElement`

Defined in: [src/ui/widgets/toolbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx)

Creates the item of a segment of a `segmented` control in the actions menu of a toolbar: an item with a check mark
while its segment is the one that is on.

## Parameters

### tb

[`ToolButtonProps`](../interfaces/ToolButtonProps.md)

The `segmented` control.

### seg

[`ToolButtonProps`](../interfaces/ToolButtonProps.md)

The segment, one of its items.

## Returns

`HTMLElement`

The created item, a `button.dropdown-item.tool-item`.
