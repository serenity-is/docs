[@serenity-is/corelib](../README.md) / saveSplitToolButton

# Function: saveSplitToolButton()

> **saveSplitToolButton**(`save`, `items`): [`ToolButton`](../interfaces/ToolButton.md)

Defined in: [src/ui/dialogs/entitytoolbuttons.tsx:97](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitytoolbuttons.tsx#L97)

Makes a save button a split button, whose arrow opens the other ways of saving, e.g. the apply changes button as
its "Save & Keep Open" item. An item that has a hint and no title, like the apply changes button, has its hint
as its title, and the items have no icons and colors of their own.

## Parameters

### save

[`ToolButton`](../interfaces/ToolButton.md)

The save button, e.g. the result of `saveAndCloseToolButton`.

### items

[`ToolButton`](../interfaces/ToolButton.md)[]

The other buttons, e.g. the results of `applyChangesToolButton` and `saveAndNewToolButton`.

## Returns

[`ToolButton`](../interfaces/ToolButton.md)

Tool button definition.
