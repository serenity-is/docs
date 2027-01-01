[@serenity-is/sleekgrid](../README.md) / Column

# Interface: Column\<TItem\>

Defined in: [src/core/column.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts)

Definition of a single grid column.

## Type Parameters

### TItem

`TItem` = `any`

Row item type the column belongs to.

## Properties

### asyncPostRender?

> `optional` **asyncPostRender**: [`AsyncPostRender`](../type-aliases/AsyncPostRender.md)\<`TItem`\>

Async post-render hook invoked after the cell node is attached to the DOM.

***

### asyncPostRenderCleanup?

> `optional` **asyncPostRenderCleanup**: [`AsyncPostCleanup`](../type-aliases/AsyncPostCleanup.md)\<`TItem`\>

Cleanup counterpart to `asyncPostRender`; called before the node is removed or re-rendered.

***

### baseWidth?

> `optional` **baseWidth**: `number`

Width of the column before fitting with `forceFitLimits`; managed internally. Use `getColumnBaseWidth`
to read it, as it is out of date when the width changed after fitting.

***

### behavior?

> `optional` **behavior**: `any`

Arbitrary behavior token consumed by plugins (e.g. `"selectAndMove"`).

***

### cannotTriggerInsert?

> `optional` **cannotTriggerInsert**: `boolean`

When `true`, editing this column cannot trigger insertion of a new row.

***

### cssClass?

> `optional` **cssClass**: `string`

CSS class(es) applied to every body cell in this column.

***

### defaultSortAsc?

> `optional` **defaultSortAsc**: `boolean`

Default sort direction for this column; `true` means ascending.

***

### editor?

> `optional` **editor**: [`EditorClass`](EditorClass.md)

Editor class used when the cell enters edit mode.

***

### editorFixedDecimalPlaces?

> `optional` **editorFixedDecimalPlaces**: `number`

Fixed number of decimal places the editor should preserve (if applicable).

***

### explicitWidth?

> `optional` **explicitWidth**: `number`

Width that is set for the column in code, unlike a default one or one measured from its contents. While the base
width is this one, fitting shrinks the column after the others, down to `ForceFitLimits.minExplicitRatio`. The
`minFitRatio` and the `maxFitRatio` are of this width, also after the column is auto sized.

***

### field?

> `optional` **field**: `string`

Property name on `TItem` that this column is bound to.

***

### fit?

> `optional` **fit**: [`ColumnFit`](../type-aliases/ColumnFit.md)

How the column takes part when fitting with `forceFitLimits`:
- `"flexible"` columns shrink and grow first, which is also what the ones without a value do, except that one
  whose width is its `explicitWidth` shrinks after the others.
- `"rigid"` columns, e.g. dates and numbers, don't shrink, or shrink last if they have a `minFitWidth` or a
  `minFitRatio`, and they grow only after the flexible ones reach their limits.
- `"manual"` columns keep their widths, which only the user changes.

***

### fitFixed?

> `optional` **fitFixed**: `boolean`

Whether the user resized the column, so fitting with `forceFitLimits` keeps its width; managed internally.

***

### fittedWidth?

> `optional` **fittedWidth**: `number`

Width that fitting with `forceFitLimits` last gave the column; managed internally.

***

### fitWidth?

> `optional` **fitWidth**: `number`

Width that a `"rigid"` column needs, e.g. as measured from its contents. Fitting starts from it when the base width
is smaller. The base width stays, and the column has it again when fitting is turned off.

***

### focusable?

> `optional` **focusable**: `boolean`

Whether cells in this column can receive focus. Defaults to `true`.

***

### footerCssClass?

> `optional` **footerCssClass**: `string`

CSS class(es) applied to footer row cells in this column.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Modern formatter for body cells. Prefer this over the deprecated `formatter`.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Legacy formatter for body cells.

#### Deprecated

Use [Column.format](#format) instead.

***

### frozen?

> `optional` **frozen**: `boolean` \| `"end"` \| `"start"`

Freezing / pinning of the column. `true`/`"start"` pins to the start side, `"end"` to the end side.

***

### groupTotalsFormat()?

> `optional` **groupTotalsFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Formatter used to render group-totals rows for this column.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### ~~groupTotalsFormatter()?~~

> `optional` **groupTotalsFormatter**: (`totals?`, `column?`, `grid?`) => `string`

Legacy group-totals formatter.

#### Parameters

##### totals?

[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>

##### column?

`Column`\<`TItem`\>

##### grid?

`unknown`

#### Returns

`string`

#### Deprecated

Use [Column.groupTotalsFormat](#grouptotalsformat) instead.

***

### headerCssClass?

> `optional` **headerCssClass**: `string`

CSS class(es) applied to the header cell.

***

### headerGroups?

> `optional` **headerGroups**: [`ColumnGroup`](ColumnGroup.md)[]

The groups that the column is in, from the outermost one, each with a header over the adjacent columns that share it.
A column that is moved away from the others has the header of the group for itself. `TreeColumns` sets them from nested columns.

***

### id?

> `optional` **id**: `string`

Unique column identifier. Auto-generated from `field` or a fallback if omitted.

***

### maxFitRatio?

> `optional` **maxFitRatio**: `number`

Ratio that fitting grows this column to at most, instead of the limits of the grid. It is of its `explicitWidth`, or
of its base width without one. With a `maxWidth`, the smaller one is used.

***

### maxWidth?

> `optional` **maxWidth**: `any`

Maximum pixel width the column may be resized to.

***

### minFitRatio?

> `optional` **minFitRatio**: `number`

Ratio that fitting shrinks this column to at most, instead of the limits of the grid. It is of its `explicitWidth`, or
of its base width without one. With a `minWidth`, the larger one is used.

***

### minFitWidth?

> `optional` **minFitWidth**: `number`

Width in pixels that fitting with `forceFitLimits` does not shrink this column below, on top of the limits of the
grid, e.g. the width its values need. Unlike `minWidth`, the user can still make the column narrower.

***

### minWidth?

> `optional` **minWidth**: `number`

Minimum pixel width the column may be resized to.

***

### minWidthSet?

> `optional` **minWidthSet**: `boolean`

Whether the `minWidth` is set for this column in code, unlike a default one. Fitting can then shrink the column down
to it, whatever `forceFitLimits` say, unless its `minFitRatio` gives a larger width.

***

### name?

> `optional` **name**: `string`

Display name shown in the header. Defaults to a titleized form of `field`/`id`.

***

### nameFormat()?

> `optional` **nameFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Formatter used to render the header `name` content.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<`TItem`\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### previousWidth?

> `optional` **previousWidth**: `number`

Previous width before the last resize; managed internally for `forceFitColumns`.

***

### referencedFields?

> `optional` **referencedFields**: `string`[]

Extra field names the column depends on (besides `field`), used for dirty tracking.

***

### rerenderOnResize?

> `optional` **rerenderOnResize**: `boolean`

When `true`, cells are re-rendered on column resize.

***

### resizable?

> `optional` **resizable**: `boolean`

Whether the column can be resized by dragging its header border.

***

### selectable?

> `optional` **selectable**: `boolean`

Whether cells in this column can be selected.

***

### skipGroupCell?

> `optional` **skipGroupCell**: `boolean`

Whether the column is skipped when finding the column a group cell starts at, which is also
the column the data rows of a group are indented in. Set it for the columns that are not part
of the data, like a checkbox (row selection) or a row number column, so that they stay visible
in the group rows and in front of the indented data rows, instead of being covered by the group
cell. Summary columns are skipped as well, see `GroupItemMetadataProvider.hasSummaryType`.

***

### sortable?

> `optional` **sortable**: `boolean`

Whether clicking the header sorts by this column.

***

### sortOrder?

> `optional` **sortOrder**: `number`

Sort priority when multiple columns are sorted; lower numbers sort first.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Whether cells in this column participate in tab navigation.

***

### toolTip?

> `optional` **toolTip**: `string`

Tooltip text for the header cell.

***

### validator()?

> `optional` **validator**: (`value`, `editorArgs?`) => [`ValidationResult`](ValidationResult.md)

Optional validator invoked by the editor.

#### Parameters

##### value

`any`

The value to validate.

##### editorArgs?

`any`

Additional editor context, if any.

#### Returns

[`ValidationResult`](ValidationResult.md)

Validation result indicating validity and an optional message.

***

### visible?

> `optional` **visible**: `boolean`

Whether the column is currently visible. Columns with `visible: false` are hidden but retained.

***

### width?

> `optional` **width**: `number`

Current pixel width of the column.
