[@serenity-is/corelib](../README.md) / PageHeaderPlacementOptions

# Interface: PageHeaderPlacementOptions

Defined in: [src/ui/helpers/pageheaderplacement.ts:6](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/pageheaderplacement.ts#L6)

Options for [pageHeaderPlacement](../functions/pageHeaderPlacement.md).

## Properties

### actions?

> `optional` **actions**: `string`[]

Defined in: [src/ui/helpers/pageheaderplacement.ts:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/pageheaderplacement.ts#L10)

The actions of the toolbar buttons that go into the header, see ToolButton.action. Default is `["add"]`.

***

### header

> **header**: `HTMLElement` \| () => `HTMLElement`

Defined in: [src/ui/helpers/pageheaderplacement.ts:8](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/pageheaderplacement.ts#L8)

The header of the page, e.g. `section.content-header`, or a function that returns it when it is first needed.
