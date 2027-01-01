[@serenity-is/corelib](../../../../README.md) / [TabsExtensions](../README.md) / addTab

# Function: addTab()

> **addTab**(`tabs`, `opt`): `HTMLElement` \| `null`

Defined in: [src/ui/helpers/tabsextensions.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/tabsextensions.tsx)

Adds a tab after the others of a tabs control that is initialized, e.g. the tabs in the template of a dialog.

## Parameters

### tabs

`ArrayLike`\<`HTMLElement`\> \| `HTMLElement`

The tabs element (or array-like of elements).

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

The pane of the tab to fill, or null when there are no tabs, or they are jQuery UI ones.
