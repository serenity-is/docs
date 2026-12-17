[@serenity-is/corelib](../../../../README.md) / [TabsExtensions](../README.md) / addTab

# Function: addTab()

> **addTab**(`tabs`, `opt`): `HTMLElement`

Defined in: [src/ui/helpers/tabsextensions.tsx:267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/tabsextensions.tsx#L267)

Adds a tab after the others of a tabs control that is initialized, e.g. the tabs in the template of a dialog.

## Parameters

### tabs

The tabs element (or array-like of elements).

`HTMLElement` | `ArrayLike`\<`HTMLElement`\>

### opt

The key of the tab, e.g. "History", its title, and the id of its pane.

#### key

`string`

#### paneId

`string`

#### title

`string`

## Returns

`HTMLElement`

The pane of the tab to fill, or null when there are no tabs, or they are jQuery UI ones.
