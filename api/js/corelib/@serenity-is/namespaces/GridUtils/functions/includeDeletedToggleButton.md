[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / includeDeletedToggleButton

# Function: includeDeletedToggleButton()

> **includeDeletedToggleButton**(`view`, `opt?`): [`ToolButton`](../../../../interfaces/ToolButton.md)

Defined in: [src/ui/helpers/gridutils.tsx:82](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx#L82)

Creates the "include deleted" toggle of a grid as a toolbar button, which sets the IncludeDeleted parameter
on the submit requests of the view, and loads the first page again when it is toggled. It has the
`s-IncludeDeletedToggle` class the toggle [addIncludeDeletedToggle](addIncludeDeletedToggle.md) adds has, and the `pressed` class
while it is on.

## Parameters

### view

[`IRemoteView`](../../../../interfaces/IRemoteView.md)\<`any`\>

The remote view.

### opt?

[`ToolButton`](../../../../interfaces/ToolButton.md)

Optional overrides merged into the button definition, e.g. `pressed` for its initial state.

## Returns

[`ToolButton`](../../../../interfaces/ToolButton.md)

Tool button definition.
