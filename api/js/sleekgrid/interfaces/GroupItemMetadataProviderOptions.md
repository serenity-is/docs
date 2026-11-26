[@serenity-is/sleekgrid](../README.md) / GroupItemMetadataProviderOptions

# Interface: GroupItemMetadataProviderOptions

Defined in: [src/data/groupitemmetadataprovider.tsx:6](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L6)

Options controlling how [GroupItemMetadataProvider](../classes/GroupItemMetadataProvider.md) renders group and totals rows.

## Properties

### dataCellCssClass?

> `optional` **dataCellCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:23](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L23)

CSS class applied to the indented first cell of grouped data rows. Defaults to `"slick-group-data"`.

***

### enableExpandCollapse?

> `optional` **enableExpandCollapse**: `boolean`

Defined in: [src/data/groupitemmetadataprovider.tsx:8](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L8)

Whether group rows show an expand/collapse toggle and respond to clicks/keys. Defaults to `true`.

***

### groupCellCssClass?

> `optional` **groupCellCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:10](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L10)

CSS class applied to the group cell (the spanned cell). Defaults to `"slick-group-cell"`.

***

### groupCssClass?

> `optional` **groupCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:12](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L12)

CSS class applied to the entire group row. Defaults to `"slick-group"`.

***

### groupFocusable?

> `optional` **groupFocusable**: `boolean`

Defined in: [src/data/groupitemmetadataprovider.tsx:44](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L44)

Whether group rows can receive focus. Defaults to `true`.

***

### groupFormat?

> `optional` **groupFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<[`Group`](../classes/Group.md)\<`any`\>\>

Defined in: [src/data/groupitemmetadataprovider.tsx:46](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L46)

Modern formatter for the group title/aggregated content.

***

### ~~groupFormatter?~~

> `optional` **groupFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<[`Group`](../classes/Group.md)\<`any`\>\>

Defined in: [src/data/groupitemmetadataprovider.tsx:51](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L51)

Legacy formatter for group rows.

#### Deprecated

Use [GroupItemMetadataProviderOptions.groupFormat](#groupformat) instead.

***

### ~~groupIndentation?~~

> `optional` **groupIndentation**: `number`

Defined in: [src/data/groupitemmetadataprovider.tsx:42](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L42)

Indentation in pixels per grouping level. Defaults to `15`.

#### Deprecated

It is not used to emit an inline style anymore, as that doesn't work with a
content security policy that disallows inline styles. The indentation is now applied by
the `slick-group-level-N` classes that the provider puts on group rows, toggles and data
cells, see `--sg-group-indent` in `css/slick.grid.css`. Set that CSS variable to change
the step. This option is kept for compatibility.

***

### groupLevelPrefix?

> `optional` **groupLevelPrefix**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:53](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L53)

CSS class prefix for grouping level (appended with level number). Defaults to `"slick-group-level-"`.

***

### groupTitleCssClass?

> `optional` **groupTitleCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:55](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L55)

CSS class applied to the title span inside the group cell. Defaults to `"slick-group-title"`.

***

### hasSummaryType()?

> `optional` **hasSummaryType**: (`column`) => `boolean`

Defined in: [src/data/groupitemmetadataprovider.tsx:62](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L62)

Predicate determining whether a column has a summary/aggregate.
Used to locate the spanned group cell position.

#### Parameters

##### column

[`Column`](Column.md)

Column to test.

#### Returns

`boolean`

`true` if the column contributes a total/summary.

***

### indentDataRows?

> `optional` **indentDataRows**: `boolean`

Defined in: [src/data/groupitemmetadataprovider.tsx:21](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L21)

Whether the first cell of the data rows inside a group is indented according to the grouping
level, so that they look nested under the group rows. Defaults to `true`.

The indentation goes to the column the group cell starts at, see groupCellPosition,
which the provider can only find when it knows the grid and so its columns, i.e. when it is
registered as a plugin of the grid, which also makes the view use the same instance.

***

### minGroupCellWidth?

> `optional` **minGroupCellWidth**: `number`

Defined in: [src/data/groupitemmetadataprovider.tsx:33](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L33)

Columns that have a fixed width, i.e. the same `minWidth` and `maxWidth`, and that are
narrower than this many pixels are skipped when finding the group cell column, like the
columns marked with `skipGroupCell`. It finds the narrow utility columns, e.g. a checkbox
column of 27px, without needing a flag. The declared width is used, not the current one, so
`forceFitColumns` and resizing don't move the group cell column. Set it to `0` to disable it,
and set `skipGroupCell` on a column to skip a column that is not fixed.
Defaults to `40`.

***

### toggleCollapsedCssClass?

> `optional` **toggleCollapsedCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:68](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L68)

CSS class added when the toggle represents a collapsed group. Defaults to `"collapsed"`.

***

### toggleCssClass?

> `optional` **toggleCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:64](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L64)

CSS class for the expand/collapse toggle element. Defaults to `"slick-group-toggle"`.

***

### toggleExpandedCssClass?

> `optional` **toggleExpandedCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:66](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L66)

CSS class added when the toggle represents an expanded group. Defaults to `"expanded"`.

***

### totalsCssClass?

> `optional` **totalsCssClass**: `string`

Defined in: [src/data/groupitemmetadataprovider.tsx:70](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L70)

CSS class applied to totals rows. Defaults to `"slick-group-totals"`.

***

### totalsFocusable?

> `optional` **totalsFocusable**: `boolean`

Defined in: [src/data/groupitemmetadataprovider.tsx:72](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L72)

Whether totals rows can receive focus. Defaults to `false`.

***

### totalsFormat?

> `optional` **totalsFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<[`IGroupTotals`](IGroupTotals.md)\<`any`\>\>

Defined in: [src/data/groupitemmetadataprovider.tsx:74](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L74)

Modern formatter for totals rows.

***

### ~~totalsFormatter?~~

> `optional` **totalsFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<[`IGroupTotals`](IGroupTotals.md)\<`any`\>\>

Defined in: [src/data/groupitemmetadataprovider.tsx:79](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx#L79)

Legacy formatter for totals rows.

#### Deprecated

Use [GroupItemMetadataProviderOptions.totalsFormat](#totalsformat) instead.
