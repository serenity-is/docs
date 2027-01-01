[@serenity-is/sleekgrid](../README.md) / Viewport

# Function: Viewport()

> **Viewport**(`props`): `JSXElement`

Defined in: [src/layouts/layout-components.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/layouts/layout-components.tsx)

Scrollable viewport + canvas pair for a single `band`/`pane` cell.
Hidden when the corresponding frozen/pinned count is `0`.

## Parameters

### props

`object`

Component props containing band, pane, refs, and signals.

#### band

[`BandKey`](../type-aliases/BandKey.md)

#### pane

[`PaneKey`](../type-aliases/PaneKey.md)

#### refs

[`GridLayoutRefs`](../type-aliases/GridLayoutRefs.md)

#### signals

`Pick`\<[`GridSignals`](../interfaces/GridSignals.md), `"frozenTopRows"` \| `"frozenBottomRows"` \| `"pinnedStartCols"` \| `"pinnedEndCols"`\>

## Returns

`JSXElement`
