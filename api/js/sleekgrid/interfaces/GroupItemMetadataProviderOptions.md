[@serenity-is/sleekgrid](../README.md) / GroupItemMetadataProviderOptions

# Interface: GroupItemMetadataProviderOptions

Defined in: [src/data/groupitemmetadataprovider.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/data/groupitemmetadataprovider.tsx)

Options controlling how [GroupItemMetadataProvider](../classes/GroupItemMetadataProvider.md) renders group and totals rows.

## Properties

### dataCellCssClass?

> `optional` **dataCellCssClass**: `string`

CSS class applied to the indented first cell of grouped data rows. Defaults to `"slick-group-data"`.

***

### enableExpandCollapse?

> `optional` **enableExpandCollapse**: `boolean`

Whether group rows show an expand/collapse toggle and respond to clicks/keys. Defaults to `true`.

***

### groupCellCssClass?

> `optional` **groupCellCssClass**: `string`

CSS class applied to the group cell (the spanned cell). Defaults to `"slick-group-cell"`.

***

### groupCssClass?

> `optional` **groupCssClass**: `string`

CSS class applied to the entire group row. Defaults to `"slick-group"`.

***

### groupFocusable?

> `optional` **groupFocusable**: `boolean`

Whether group rows can receive focus. Defaults to `true`.

***

### groupFormat?

> `optional` **groupFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<[`Group`](../classes/Group.md)\<`any`\>\>

Modern formatter for the group title/aggregated content.

***

### ~~groupFormatter?~~

> `optional` **groupFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<[`Group`](../classes/Group.md)\<`any`\>\>

Legacy formatter for group rows.

#### Deprecated

Use [GroupItemMetadataProviderOptions.groupFormat](#groupformat) instead.

***

### ~~groupIndentation?~~

> `optional` **groupIndentation**: `number`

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

CSS class prefix for grouping level (appended with level number). Defaults to `"slick-group-level-"`.

***

### groupTitleCssClass?

> `optional` **groupTitleCssClass**: `string`

CSS class applied to the title span inside the group cell. Defaults to `"slick-group-title"`.

***

### hasSummaryType()?

> `optional` **hasSummaryType**: (`column`) => `boolean`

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

Whether the first cell of the data rows inside a group is indented according to the grouping
level, so that they look nested under the group rows. Defaults to `true`.

The indentation goes to the column the group cell starts at, see groupCellPosition,
which the provider can only find when it knows the grid and so its columns, i.e. when it is
registered as a plugin of the grid, which also makes the view use the same instance.

***

### minGroupCellWidth?

> `optional` **minGroupCellWidth**: `number`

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

CSS class added when the toggle represents a collapsed group. Defaults to `"collapsed"`.

***

### toggleCssClass?

> `optional` **toggleCssClass**: `string`

CSS class for the expand/collapse toggle element. Defaults to `"slick-group-toggle"`.

***

### toggleExpandedCssClass?

> `optional` **toggleExpandedCssClass**: `string`

CSS class added when the toggle represents an expanded group. Defaults to `"expanded"`.

***

### totalsCssClass?

> `optional` **totalsCssClass**: `string`

CSS class applied to totals rows. Defaults to `"slick-group-totals"`.

***

### totalsFocusable?

> `optional` **totalsFocusable**: `boolean`

Whether totals rows can receive focus. Defaults to `false`.

***

### totalsFormat?

> `optional` **totalsFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<[`IGroupTotals`](IGroupTotals.md)\<`any`\>\>

Modern formatter for totals rows.

***

### ~~totalsFormatter?~~

> `optional` **totalsFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<[`IGroupTotals`](IGroupTotals.md)\<`any`\>\>

Legacy formatter for totals rows.

#### Deprecated

Use [GroupItemMetadataProviderOptions.totalsFormat](#totalsformat) instead.
