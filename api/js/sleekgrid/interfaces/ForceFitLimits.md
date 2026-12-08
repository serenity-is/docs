[@serenity-is/sleekgrid](../README.md) / ForceFitLimits

# Interface: ForceFitLimits

Defined in: [src/core/gridoptions.ts:17](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L17)

Bounds for fitting columns with `forceFitColumns`. All of them are optional. The `minWidth` / `maxWidth`
of the columns themselves still apply on top of these limits.

## Properties

### maxRatio?

> `optional` **maxRatio**: `number`

Defined in: [src/core/gridoptions.ts:32](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L32)

A column grows at most to this ratio of its base width, e.g. `2` for twice its width, `1` for never growing.

***

### maxWidth?

> `optional` **maxWidth**: `number`

Defined in: [src/core/gridoptions.ts:38](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L38)

A column grows at most to this width in pixels. Together with `maxRatio`, the smaller cap wins.
A column wider than this does not shrink to reach it.

***

### minGridWidth?

> `optional` **minGridWidth**: `number` \| [`GridBreakpoint`](../type-aliases/GridBreakpoint.md)

Defined in: [src/core/gridoptions.ts:45](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L45)

The columns fit only while the grid is at least this wide, a width in pixels or a breakpoint name,
`"sm"` (576), `"md"` (768), `"lg"` (992), `"xl"` (1200) or `"xxl"` (1400). Below it the columns keep
their base widths and the grid scrolls. It is the width of the grid itself, not of the window.

***

### minRatio?

> `optional` **minRatio**: `number`

Defined in: [src/core/gridoptions.ts:21](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L21)

A column shrinks at most to this ratio of its base width, e.g. `0.6` for 60%, `1` for never shrinking.

***

### minWidth?

> `optional` **minWidth**: `number`

Defined in: [src/core/gridoptions.ts:27](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L27)

A column shrinks at most to this width in pixels. Together with `minRatio`, the larger floor wins.
A column narrower than this does not grow to reach it.
