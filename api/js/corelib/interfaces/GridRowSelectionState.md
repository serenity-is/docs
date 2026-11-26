[@serenity-is/corelib](../README.md) / GridRowSelectionState

# Interface: GridRowSelectionState

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:29](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L29)

The state of the checked rows of a grid, as [GridRowSelectionMixin.getSelectionState](../classes/GridRowSelectionMixin.md#getselectionstate) reports it.

## Properties

### count

> **count**: `number`

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L33)

The number of the checked rows, which is the length of [GridRowSelectionState.keys](#keys).

***

### keys

> **keys**: `string`[]

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L31)

The keys of the checked rows, which may be on the pages the grid does not show.

***

### onPage

> **onPage**: `number`

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L35)

The number of the checked rows that the page the grid shows has, e.g. to tell it apart from the rest.

***

### selectableOnPage

> **selectableOnPage**: `number`

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L37)

The number of the rows of the page that can be checked, e.g. to tell whether all of them are.
