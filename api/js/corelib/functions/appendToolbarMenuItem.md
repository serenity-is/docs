[@serenity-is/corelib](../README.md) / appendToolbarMenuItem

# Function: appendToolbarMenuItem()

> **appendToolbarMenuItem**(`menu`, `tb`): `HTMLElement`

Defined in: [src/ui/widgets/toolbar.tsx:610](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L610)

Adds the item of a button to a menu, after a divider if the button has a separator, or is the first one of the
`danger` kind after others.

## Parameters

### menu

`HTMLElement`

The `ul.dropdown-menu` to add to.

### tb

[`ToolButtonProps`](../interfaces/ToolButtonProps.md) & `object`

The button the item is of.

## Returns

`HTMLElement`

The created item, whose parent is the `li` added to the menu.
