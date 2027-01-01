[@serenity-is/corelib](../README.md) / GridRowSelectionState

# Interface: GridRowSelectionState

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx)

The state of the checked rows of a grid, as [GridRowSelectionMixin.getSelectionState](../classes/GridRowSelectionMixin.md#getselectionstate) reports it.

## Properties

### count

> **count**: `number`

The number of the checked rows, which is the length of [GridRowSelectionState.keys](#keys).

***

### keys

> **keys**: `string`[]

The keys of the checked rows, which may be on the pages the grid does not show.

***

### onPage

> **onPage**: `number`

The number of the checked rows that the page the grid shows has, e.g. to tell it apart from the rest.

***

### selectableOnPage

> **selectableOnPage**: `number`

The number of the rows of the page that can be checked, e.g. to tell whether all of them are.
