[@serenity-is/sleekgrid](../README.md) / Column

# Interface: Column\<TItem\>

Defined in: [src/core/column.ts:10](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L10)

Definition of a single grid column.

## Type Parameters

### TItem

`TItem` = `any`

Row item type the column belongs to.

## Properties

### asyncPostRender?

> `optional` **asyncPostRender**: [`AsyncPostRender`](../type-aliases/AsyncPostRender.md)\<`TItem`\>

Defined in: [src/core/column.ts:12](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L12)

Async post-render hook invoked after the cell node is attached to the DOM.

***

### asyncPostRenderCleanup?

> `optional` **asyncPostRenderCleanup**: [`AsyncPostCleanup`](../type-aliases/AsyncPostCleanup.md)\<`TItem`\>

Defined in: [src/core/column.ts:14](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L14)

Cleanup counterpart to `asyncPostRender`; called before the node is removed or re-rendered.

***

### baseWidth?

> `optional` **baseWidth**: `number`

Defined in: [src/core/column.ts:75](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L75)

Width of the column before fitting with `forceFitLimits`; managed internally. Use `getColumnBaseWidth`
to read it, as it is out of date when the width changed after fitting.

***

### behavior?

> `optional` **behavior**: `any`

Defined in: [src/core/column.ts:16](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L16)

Arbitrary behavior token consumed by plugins (e.g. `"selectAndMove"`).

***

### cannotTriggerInsert?

> `optional` **cannotTriggerInsert**: `boolean`

Defined in: [src/core/column.ts:18](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L18)

When `true`, editing this column cannot trigger insertion of a new row.

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/core/column.ts:20](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L20)

CSS class(es) applied to every body cell in this column.

***

### defaultSortAsc?

> `optional` **defaultSortAsc**: `boolean`

Defined in: [src/core/column.ts:22](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L22)

Default sort direction for this column; `true` means ascending.

***

### editor?

> `optional` **editor**: [`EditorClass`](EditorClass.md)

Defined in: [src/core/column.ts:24](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L24)

Editor class used when the cell enters edit mode.

***

### editorFixedDecimalPlaces?

> `optional` **editorFixedDecimalPlaces**: `number`

Defined in: [src/core/column.ts:26](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L26)

Fixed number of decimal places the editor should preserve (if applicable).

***

### field?

> `optional` **field**: `string`

Defined in: [src/core/column.ts:28](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L28)

Property name on `TItem` that this column is bound to.

***

### fitFixed?

> `optional` **fitFixed**: `boolean`

Defined in: [src/core/column.ts:79](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L79)

Whether the user resized the column, so fitting with `forceFitLimits` keeps its width; managed internally.

***

### fittedWidth?

> `optional` **fittedWidth**: `number`

Defined in: [src/core/column.ts:77](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L77)

Width that fitting with `forceFitLimits` last gave the column; managed internally.

***

### focusable?

> `optional` **focusable**: `boolean`

Defined in: [src/core/column.ts:32](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L32)

Whether cells in this column can receive focus. Defaults to `true`.

***

### footerCssClass?

> `optional` **footerCssClass**: `string`

Defined in: [src/core/column.ts:34](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L34)

CSS class(es) applied to footer row cells in this column.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/column.ts:44](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L44)

Modern formatter for body cells. Prefer this over the deprecated `formatter`.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/column.ts:49](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L49)

Legacy formatter for body cells.

#### Deprecated

Use [Column.format](#format) instead.

***

### frozen?

> `optional` **frozen**: `boolean` \| `"end"` \| `"start"`

Defined in: [src/core/column.ts:30](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L30)

Freezing / pinning of the column. `true`/`"start"` pins to the start side, `"end"` to the end side.

***

### groupTotalsFormat()?

> `optional` **groupTotalsFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Defined in: [src/core/column.ts:51](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L51)

Formatter used to render group-totals rows for this column.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### ~~groupTotalsFormatter()?~~

> `optional` **groupTotalsFormatter**: (`totals?`, `column?`, `grid?`) => `string`

Defined in: [src/core/column.ts:56](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L56)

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

Defined in: [src/core/column.ts:58](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L58)

CSS class(es) applied to the header cell.

***

### id?

> `optional` **id**: `string`

Defined in: [src/core/column.ts:60](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L60)

Unique column identifier. Auto-generated from `field` or a fallback if omitted.

***

### maxWidth?

> `optional` **maxWidth**: `any`

Defined in: [src/core/column.ts:62](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L62)

Maximum pixel width the column may be resized to.

***

### minFitWidth?

> `optional` **minFitWidth**: `number`

Defined in: [src/core/column.ts:84](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L84)

Width in pixels that fitting with `forceFitLimits` does not shrink this column below, on top of the limits of the
grid, e.g. the width its values need. Unlike `minWidth`, the user can still make the column narrower.

***

### minWidth?

> `optional` **minWidth**: `number`

Defined in: [src/core/column.ts:64](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L64)

Minimum pixel width the column may be resized to.

***

### name?

> `optional` **name**: `string`

Defined in: [src/core/column.ts:66](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L66)

Display name shown in the header. Defaults to a titleized form of `field`/`id`.

***

### nameFormat()?

> `optional` **nameFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Defined in: [src/core/column.ts:68](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L68)

Formatter used to render the header `name` content.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<`TItem`\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### previousWidth?

> `optional` **previousWidth**: `number`

Defined in: [src/core/column.ts:70](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L70)

Previous width before the last resize; managed internally for `forceFitColumns`.

***

### referencedFields?

> `optional` **referencedFields**: `string`[]

Defined in: [src/core/column.ts:86](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L86)

Extra field names the column depends on (besides `field`), used for dirty tracking.

***

### rerenderOnResize?

> `optional` **rerenderOnResize**: `boolean`

Defined in: [src/core/column.ts:88](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L88)

When `true`, cells are re-rendered on column resize.

***

### resizable?

> `optional` **resizable**: `boolean`

Defined in: [src/core/column.ts:90](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L90)

Whether the column can be resized by dragging its header border.

***

### selectable?

> `optional` **selectable**: `boolean`

Defined in: [src/core/column.ts:92](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L92)

Whether cells in this column can be selected.

***

### skipGroupCell?

> `optional` **skipGroupCell**: `boolean`

Defined in: [src/core/column.ts:42](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L42)

Whether the column is skipped when finding the column a group cell starts at, which is also
the column the data rows of a group are indented in. Set it for the columns that are not part
of the data, like a checkbox (row selection) or a row number column, so that they stay visible
in the group rows and in front of the indented data rows, instead of being covered by the group
cell. Summary columns are skipped as well, see `GroupItemMetadataProvider.hasSummaryType`.

***

### sortable?

> `optional` **sortable**: `boolean`

Defined in: [src/core/column.ts:96](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L96)

Whether clicking the header sorts by this column.

***

### sortOrder?

> `optional` **sortOrder**: `number`

Defined in: [src/core/column.ts:98](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L98)

Sort priority when multiple columns are sorted; lower numbers sort first.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Defined in: [src/core/column.ts:94](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L94)

Whether cells in this column participate in tab navigation.

***

### toolTip?

> `optional` **toolTip**: `string`

Defined in: [src/core/column.ts:100](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L100)

Tooltip text for the header cell.

***

### validator()?

> `optional` **validator**: (`value`, `editorArgs?`) => [`ValidationResult`](ValidationResult.md)

Defined in: [src/core/column.ts:107](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L107)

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

Defined in: [src/core/column.ts:109](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L109)

Whether the column is currently visible. Columns with `visible: false` are hidden but retained.

***

### width?

> `optional` **width**: `number`

Defined in: [src/core/column.ts:111](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L111)

Current pixel width of the column.
