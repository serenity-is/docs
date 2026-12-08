[@serenity-is/corelib](../README.md) / pageHeaderPlacement

# Function: pageHeaderPlacement()

> **pageHeaderPlacement**(`opt`): `object`

Defined in: [src/ui/helpers/pageheaderplacement.ts:21](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/pageheaderplacement.ts#L21)

Returns the titleElement and buttonElement options of a grid that place its title, and the toolbar buttons
with the given actions, e.g. the add button, in the header of its page. The header gets the `s-page-header`
class, the title goes first in it as the heading of the page, and the buttons into a `div.s-page-actions` after
it. The other buttons stay in the toolbar of the grid. When there is no header, the title is not shown.

## Parameters

### opt

[`PageHeaderPlacementOptions`](../interfaces/PageHeaderPlacementOptions.md)

The header and the actions of the buttons to place in it.

## Returns

`object`

The options to pass to the grid.

### buttonElement()

> **buttonElement**: (`button`, `tb`) => `void`

#### Parameters

##### button

`HTMLElement`

##### tb

[`ToolButton`](../interfaces/ToolButton.md)

#### Returns

`void`

### titleElement()

> **titleElement**: (`title`) => `void`

#### Parameters

##### title

`HTMLElement`

#### Returns

`void`
