[@serenity-is/sleekgrid](../README.md) / ForceFitLimits

# Interface: ForceFitLimits

Defined in: [src/core/gridoptions.ts:18](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L18)

Bounds for fitting columns with `forceFitColumns`. All of them are optional. A column with a `maxWidth`, or a
`minWidth` that is set in code (`Column.minWidthSet`), uses it instead of these limits. The widths are pixels on the
screen, so a `DataGrid` does not apply its column width scale to them, unlike to the ones of the columns.

## Properties

### maxRatio?

> `optional` **maxRatio**: `number`

Defined in: [src/core/gridoptions.ts:39](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L39)

A column grows at most to this ratio of its base width, e.g. `2` for twice its width, `1` for never growing.

***

### maxRigidRatio?

> `optional` **maxRigidRatio**: `number`

Defined in: [src/core/gridoptions.ts:45](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L45)

A `"rigid"` column, see `Column.fit`, grows at most to this ratio of its base width, after the other columns reach
their caps. Defaults to `maxRatio`.

***

### maxWidth?

> `optional` **maxWidth**: `number`

Defined in: [src/core/gridoptions.ts:51](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L51)

A column grows at most to this width in pixels. Together with `maxRatio`, the smaller cap wins.
A column wider than this does not shrink to reach it.

***

### minExplicitRatio?

> `optional` **minExplicitRatio**: `number`

Defined in: [src/core/gridoptions.ts:28](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L28)

A column whose width is set in code (`Column.explicitWidth`) shrinks at most to this ratio of it, after the other
columns reach their floors. Defaults to `minRatio`.

***

### minGridWidth?

> `optional` **minGridWidth**: `number` \| [`GridBreakpoint`](../type-aliases/GridBreakpoint.md)

Defined in: [src/core/gridoptions.ts:58](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L58)

The columns fit only while the grid is at least this wide, a width in pixels or a breakpoint name,
`"sm"` (576), `"md"` (768), `"lg"` (992), `"xl"` (1200) or `"xxl"` (1400). Below it the columns keep
their base widths and the grid scrolls. It is the width of the grid itself, not of the window.

***

### minRatio?

> `optional` **minRatio**: `number`

Defined in: [src/core/gridoptions.ts:22](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L22)

A column shrinks at most to this ratio of its base width, e.g. `0.6` for 60%, `1` for never shrinking.

***

### minWidth?

> `optional` **minWidth**: `number`

Defined in: [src/core/gridoptions.ts:34](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L34)

A column shrinks at most to this width in pixels. Together with `minRatio`, the larger floor wins.
A column narrower than this does not grow to reach it.
