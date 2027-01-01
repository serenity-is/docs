[@serenity-is/corelib](../README.md) / PageHeaderPlacementOptions

# Interface: PageHeaderPlacementOptions

Defined in: [src/ui/helpers/pageheaderplacement.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/pageheaderplacement.ts)

Options for [pageHeaderPlacement](../functions/pageHeaderPlacement.md).

## Properties

### actions?

> `optional` **actions**: `string`[]

The actions of the toolbar buttons that go into the header, see ToolButton.action. Default is `["add"]`.

***

### header

> **header**: `HTMLElement` \| (() => `HTMLElement`)

The header of the page, e.g. `section.content-header`, or a function that returns it when it is first needed.
