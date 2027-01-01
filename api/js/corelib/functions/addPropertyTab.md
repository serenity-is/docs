[@serenity-is/corelib](../README.md) / addPropertyTab

# Function: addPropertyTab()

> **addPropertyTab**(`container`, `opt`): `HTMLElement` \| `null`

Defined in: [src/ui/widgets/propertygrid.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx)

Adds a tab to the tabs of a property grid, e.g. of the form of an entity dialog, after its own tabs: an item with
the key, and an empty pane, which is returned to be filled, e.g. by a feature that adds a tab to the dialogs of some
entities. The tab is shown by the tabs of the grid like its own ones.

## Parameters

### container

`ParentNode`

The element of the property grid, or one that contains it.

### opt

`object`

The key of the tab, e.g. "History", its title, and the id of its pane.

#### key

`string`

#### paneId

`string`

#### title

`string`

## Returns

`HTMLElement` \| `null`

The pane of the tab, or null when the grid has no tabs.
