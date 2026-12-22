[@serenity-is/sleekgrid](../README.md) / GridOptions

# Interface: GridOptions\<TItem\>

Defined in: [src/core/gridoptions.ts:53](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L53)

Configuration options for the SleekGrid component.

## Type Parameters

### TItem

`TItem` = `any`

The type of items in the grid.

## Properties

### addNewRowCssClass?

> `optional` **addNewRowCssClass**: `string`

Defined in: [src/core/gridoptions.ts:57](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L57)

CSS class applied to newly added rows for custom styling. Default is `"new-row"`.

***

### alwaysAllowHorizontalScroll?

> `optional` **alwaysAllowHorizontalScroll**: `boolean`

Defined in: [src/core/gridoptions.ts:62](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L62)

Defaults to `false`. If `true`, a horizontal scrollbar is always visible regardless of content width.

***

### alwaysShowVerticalScroll?

> `optional` **alwaysShowVerticalScroll**: `boolean`

Defined in: [src/core/gridoptions.ts:67](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L67)

Defaults to `false`. If `true`, a vertical scrollbar is always visible, useful for fixed-height grids or menus.

***

### asyncEditorLoadDelay?

> `optional` **asyncEditorLoadDelay**: `number`

Defined in: [src/core/gridoptions.ts:99](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L99)

Defaults to `100`. Delay in milliseconds before asynchronous loading of editors.

***

### asyncEditorLoading?

> `optional` **asyncEditorLoading**: `boolean`

Defined in: [src/core/gridoptions.ts:104](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L104)

Defaults to `false`. If `true`, editors are loaded asynchronously, reducing initial rendering load.

***

### asyncPostCleanupDelay?

> `optional` **asyncPostCleanupDelay**: `number`

Defined in: [src/core/gridoptions.ts:109](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L109)

Defaults to `40`. Delay in milliseconds before cleaning up post-rendered elements.

***

### asyncPostRenderDelay?

> `optional` **asyncPostRenderDelay**: `number`

Defined in: [src/core/gridoptions.ts:114](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L114)

Defaults to `-1` which means immediate execution. Delay in milliseconds before starting asynchronous post-rendering.

***

### autoEdit?

> `optional` **autoEdit**: `boolean`

Defined in: [src/core/gridoptions.ts:119](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L119)

Defaults to `true`. If `true`, automatically opens the cell editor when a cell gains focus.

***

### autoHeight?

> `optional` **autoHeight**: `boolean`

Defined in: [src/core/gridoptions.ts:124](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L124)

Defaults to `false`. If `true`, automatically adjusts the grid's height to fit the entire content without scrolling.

***

### bodyScroller?

> `optional` **bodyScroller**: `boolean`

Defined in: [src/core/gridoptions.ts:87](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L87)

Defaults to `false`. Experimental: whether the body panes of the grid, the ones of the pinned columns and the
main one, are inside one element that scrolls them vertically, `div.sg-body-scroller`, so that the browser
moves them together, instead of the pinned panes following the main one with a script, a frame late. The
main pane then only scrolls horizontally, with its own scrollbar hidden, and a scrollbar under the scroller,
`div.sg-hbar`, as wide as the main pane, scrolls it. The vertical scrollbar is at the far end of the grid, so
`endPaneScrollbar` does not apply. The container gets the `sg-body-scroll` class, and `sg-hscroll` while the
horizontal scrollbar is shown. It is read when the grid is created.

***

### cellFlashingCssClass?

> `optional` **cellFlashingCssClass**: `string`

Defined in: [src/core/gridoptions.ts:129](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L129)

CSS class applied to cells with a flashing effect. Default is `"flashing"`.

***

### columns?

> `optional` **columns**: [`Column`](Column.md)\<`TItem`\>[]

Defined in: [src/core/gridoptions.ts:139](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L139)

Array of column definitions for the grid.

***

### ~~createPreHeaderPanel?~~

> `optional` **createPreHeaderPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:144](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L144)

#### Deprecated

Use showGroupingPanel option instead.

***

### dataItemColumnValueExtractor()?

> `optional` **dataItemColumnValueExtractor**: (`item`, `column`) => `void`

Defined in: [src/core/gridoptions.ts:149](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L149)

Function to extract column values from data items, used for custom copy buffer operations. Default is `null`.

#### Parameters

##### item

`TItem`

##### column

[`Column`](Column.md)\<`TItem`\>

#### Returns

`void`

***

### defaultColumnWidth?

> `optional` **defaultColumnWidth**: `number`

Defined in: [src/core/gridoptions.ts:154](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L154)

Defaults to `80`. Default width of columns in pixels.

***

### defaultFormat?

> `optional` **defaultFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/gridoptions.ts:159](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L159)

Default formatting options for columns. Default is `defaultColumnFormat`.

***

### defaultFormatter?

> `optional` **defaultFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/gridoptions.ts:164](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L164)

Default formatter function for cells.

***

### editable?

> `optional` **editable**: `boolean`

Defined in: [src/core/gridoptions.ts:169](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L169)

Defaults to `false`. If `true`, cells can be edited inline.

***

### editCommandHandler()?

> `optional` **editCommandHandler**: (`item`, `column`, `command`) => `void`

Defined in: [src/core/gridoptions.ts:174](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L174)

Function to handle edit commands, useful for implementing custom undo support. Default is `null`.

#### Parameters

##### item

`TItem`

##### column

[`Column`](Column.md)\<`TItem`\>

##### command

[`EditCommand`](EditCommand.md)

#### Returns

`void`

***

### editorCellNavOnLRKeys?

> `optional` **editorCellNavOnLRKeys**: `boolean`

Defined in: [src/core/gridoptions.ts:179](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L179)

Defaults to `false`. If `true`, enables navigation between cells using left and right arrow keys within the editor.

***

### editorFactory?

> `optional` **editorFactory**: [`EditorFactory`](EditorFactory.md)

Defined in: [src/core/gridoptions.ts:184](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L184)

Factory function for creating custom editors. Default is `null`.

***

### editorLock?

> `optional` **editorLock**: [`EditorLock`](../classes/EditorLock.md)

Defined in: [src/core/gridoptions.ts:189](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L189)

Global editor lock instance, used for managing concurrent editor access. Default is `GlobalEditorLock`.

***

### emptyNode()?

> `optional` **emptyNode**: (`node`) => `void`

Defined in: [src/core/gridoptions.ts:134](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L134)

Function to handle clearing a DOM node, used for custom cleanup logic. Default is `null`.

#### Parameters

##### node

`Element`

#### Returns

`void`

***

### enableAddRow?

> `optional` **enableAddRow**: `boolean`

Defined in: [src/core/gridoptions.ts:194](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L194)

Defaults to `false`. If `true`, enables the ability to add new rows to the grid.

***

### enableAsyncPostRender?

> `optional` **enableAsyncPostRender**: `boolean`

Defined in: [src/core/gridoptions.ts:199](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L199)

Defaults to `false`. If `true`, enables asynchronous post-rendering.

***

### enableAsyncPostRenderCleanup?

> `optional` **enableAsyncPostRenderCleanup**: `boolean`

Defined in: [src/core/gridoptions.ts:204](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L204)

Defaults to `false`. If `true`, enables cleanup after asynchronous post-rendering.

***

### enableCellNavigation?

> `optional` **enableCellNavigation**: `boolean` \| `"row"`

Defined in: [src/core/gridoptions.ts:216](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L216)

Defaults to `true`. If `true`, enables cell navigation with arrow keys: the grid has an active cell, the
cursor, which the arrow keys, Tab, Home and End move between the cells.

`"row"` makes the cursor a row instead, e.g. for a list whose rows open a dialog: Up, Down, Page Up,
Page Down, Home and End move it between the rows, Left and Right scroll the columns, and Tab leaves the
grid. The grid still has an active cell, on the row of the cursor, so the active cell API, its events and
a selection model that follows it work the same, but its cell is not marked; the row is, through the
`slick-row-navigation` class of the container, which this value sets.

***

### enableCellRangeSelection?

> `optional` **enableCellRangeSelection**: `boolean`

Defined in: [src/core/gridoptions.ts:221](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L221)

Defaults to `false`. If `true`, allows selection of cell ranges.

***

### enableColumnReorder?

> `optional` **enableColumnReorder**: `boolean`

Defined in: [src/core/gridoptions.ts:226](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L226)

Defaults to `true`. If `true`, enables column reordering.

***

### enableHtmlRendering?

> `optional` **enableHtmlRendering**: `boolean`

Defined in: [src/core/gridoptions.ts:232](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L232)

Allow returning raw HTML strings from formatters and use `innerHTML` to render them. Defaults to `false` for tighter security.
It is recommended to leave this as `false` for better security and to avoid XSS vulnerabilities. In that case, formatters should return plain text or DOM elements.

***

### enableRowReordering?

> `optional` **enableRowReordering**: `boolean`

Defined in: [src/core/gridoptions.ts:237](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L237)

Defaults to `false`. If `true`, enables row reordering.

***

### enableTabKeyNavigation?

> `optional` **enableTabKeyNavigation**: `boolean`

Defined in: [src/core/gridoptions.ts:242](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L242)

Defaults to `true`. If `true`, enables navigation between cells using the Tab key.

***

### enableTextSelectionOnCells?

> `optional` **enableTextSelectionOnCells**: `boolean`

Defined in: [src/core/gridoptions.ts:247](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L247)

Defaults to `false`. If `true`, enables text selection within cells.

***

### endPaneScrollbar?

> `optional` **endPaneScrollbar**: `boolean`

Defined in: [src/core/gridoptions.ts:76](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L76)

Defaults to `true`. Whether the vertical scrollbar is shown at the far end of the grid, after the columns that are
pinned to the end, instead of between them and the scrolling columns. The pane of the pinned columns then has the
scrollbar, and the main pane reaches under it, so that its own scrollbar is covered. It only applies to a grid that
has columns pinned to the end, and not to one with `autoHeight`. The container of the grid gets the `sg-vbar-end`
class while it applies.

***

### explicitInitialization?

> `optional` **explicitInitialization**: `boolean`

Defined in: [src/core/gridoptions.ts:252](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L252)

Defaults to `false`. If `true`, requires explicit initialization of the grid.

***

### fillRows?

> `optional` **fillRows**: `boolean`

Defined in: [src/core/gridoptions.ts:94](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L94)

Defaults to `true`. Whether the rows fill the width of the main pane when the columns are narrower than it, with an
empty `slick-cell sg-fill` cell after the last column, so that the lines, the stripes and the fills of the rows reach
the columns that are pinned to the end, or the end of the grid. The container gets the `sg-fill-rows` class.

***

### footerRowHeight?

> `optional` **footerRowHeight**: `number`

Defined in: [src/core/gridoptions.ts:257](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L257)

Defaults to null which means the footer row height is calculated based on CSS rules.

***

### forceFitColumns?

> `optional` **forceFitColumns**: `boolean`

Defined in: [src/core/gridoptions.ts:263](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L263)

Defaults to `false`. If `true`, forces columns to fit the grid width.
Set `forceFitLimits` to bound how much the columns may shrink or grow while fitting.

***

### forceFitLimits?

> `optional` **forceFitLimits**: `"none"` \| [`ForceFitLimits`](ForceFitLimits.md)

Defined in: [src/core/gridoptions.ts:276](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L276)

Defaults to `null`, which, like `"none"`, fits the columns the classic way: they shrink down to their minimum
width and grow without limit, and the fitted widths replace the widths of the columns. Use `"none"` in a grid
that must be exactly as wide as its place, e.g. an editor in a dialog, to fit the classic way even when the
application sets limits for all grids with `gridDefaults.forceFitLimits`.

When set, fitting with `forceFitColumns` starts each time from the base width of every column, the width
the column had before fitting, and keeps each column between the floor and the cap these limits give.
When all columns reach their floor the grid scrolls, and when all reach their cap the space after the
last column stays empty. A column the user resizes keeps that width, and the other columns fit around it.

***

### forceSyncScrolling?

> `optional` **forceSyncScrolling**: `boolean`

Defined in: [src/core/gridoptions.ts:281](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L281)

Defaults to `false`. If `true`, synchronizes scrolling between the grid and its container.

***

### forceSyncScrollInterval?

> `optional` **forceSyncScrollInterval**: `number`

Defined in: [src/core/gridoptions.ts:286](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L286)

Defaults to `250`. Interval in milliseconds for synchronizing scrolling when `forceSyncScrolling` is enabled.

***

### formatterFactory?

> `optional` **formatterFactory**: [`FormatterFactory`](FormatterFactory.md)

Defined in: [src/core/gridoptions.ts:291](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L291)

Factory function for creating custom formatters. Default is `null`.

***

### frozenBottom?

> `optional` **frozenBottom**: `number` \| `boolean`

Defined in: [src/core/gridoptions.ts:297](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L297)

Defaults to `false`. If `true`, requests frozen rows at the bottom edge of the grid.
Layouts without bottom-frozen row support leave `frozenRows` unfrozen.

***

### frozenColumns?

> `optional` **frozenColumns**: `number`

Defined in: [src/core/gridoptions.ts:303](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L303)

Defaults to `undefined`. If specified, freezes the given number of columns on the left edge of the grid.
Prefer setting column.frozen = 'true' for individual columns as this is only for compatibility.

***

### frozenRows?

> `optional` **frozenRows**: `number`

Defined in: [src/core/gridoptions.ts:310](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L310)

Defaults to `undefined`. If specified, freezes the given number of rows at the top, or at the
bottom when `frozenBottom` is `true` and the layout supports bottom-frozen rows. Otherwise,
those rows are left unfrozen when `frozenBottom` is `true`.

***

### fullWidthRows?

> `optional` **fullWidthRows**: `boolean`

Defined in: [src/core/gridoptions.ts:315](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L315)

Defaults to `false`. If `true`, makes rows take the full width of the grid.

***

### groupingPanel?

> `optional` **groupingPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:320](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L320)

Defaults to `false`. If `true`, shows the grouping panel for grouping columns.

***

### groupingPanelHeight?

> `optional` **groupingPanelHeight**: `number`

Defined in: [src/core/gridoptions.ts:325](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L325)

Defaults to null, e.g. calculated based on CSS. Height of the grouping panel in pixels.

***

### groupTotalsFormat()?

> `optional` **groupTotalsFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Defined in: [src/core/gridoptions.ts:330](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L330)

Function to format group totals for display in the grouping panel.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### ~~groupTotalsFormatter()?~~

> `optional` **groupTotalsFormatter**: (`totals?`, `column?`, `grid?`) => `string`

Defined in: [src/core/gridoptions.ts:336](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L336)

Function to format group totals for display in the grouping panel.

#### Parameters

##### totals?

[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>

##### column?

[`Column`](Column.md)\<`TItem`\>

##### grid?

[`ISleekGrid`](ISleekGrid.md)

#### Returns

`string`

#### Deprecated

Use `groupTotalsFormat` with `FormatterContext<IGroupTotals>` signature instead.

***

### headerRowHeight?

> `optional` **headerRowHeight**: `number`

Defined in: [src/core/gridoptions.ts:341](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L341)

Defaults to null, e.g. calculated based on CSS. Height of the header row in pixels.

***

### highlightActiveRow?

> `optional` **highlightActiveRow**: `boolean`

Defined in: [src/core/gridoptions.ts:437](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L437)

Defaults to `false`. If `true`, the row of the active cell is highlighted as well as the cell, e.g.
for a grid that is edited a row at a time, where the row that has the cursor is the one being edited.
It only shows when a style tells what the highlight is, e.g. through the `slick-highlight-active-row`
class of the container, which this option sets.

***

### jQuery?

> `optional` **jQuery**: `object`

Defined in: [src/core/gridoptions.ts:346](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L346)

jQuery object for compatibility or custom integration purposes. Default is `undefined` unless jQuery is available in the global object (e.g. window).

#### fn

> **fn**: `any`

#### ready

> **ready**: `any`

***

### layoutEngine?

> `optional` **layoutEngine**: [`LayoutEngine`](LayoutEngine.md) \| () => [`LayoutEngine`](LayoutEngine.md)

Defined in: [src/core/gridoptions.ts:356](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L356)

Layout engine for custom grid layouts. Default is `BasicLayout`. Use FrozenLayout to enable frozen columns / rows.

***

### leaveSpaceForNewRows?

> `optional` **leaveSpaceForNewRows**: `boolean`

Defined in: [src/core/gridoptions.ts:351](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L351)

Defaults to `false`. If `true`, leaves space for new rows in the DOM visible buffer.

***

### minBuffer?

> `optional` **minBuffer**: `number`

Defined in: [src/core/gridoptions.ts:361](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L361)

Defaults to `3`. Minimum number of rows to keep in the buffer.

***

### multiColumnSort?

> `optional` **multiColumnSort**: `boolean`

Defined in: [src/core/gridoptions.ts:366](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L366)

Defaults to `false`. If `true`, allows sorting by multiple columns simultaneously.

***

### multiSelect?

> `optional` **multiSelect**: `boolean`

Defined in: [src/core/gridoptions.ts:371](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L371)

Defaults to `true`. If `true`, enables multiple cell selection.

***

### ~~preHeaderPanelHeight?~~

> `optional` **preHeaderPanelHeight**: `number`

Defined in: [src/core/gridoptions.ts:376](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L376)

#### Deprecated

Use groupingPanelHeight option instead.

***

### printRowLimit?

> `optional` **printRowLimit**: `number`

Defined in: [src/core/gridoptions.ts:390](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L390)

The most rows that the grid draws all of while the page is printed, so that the printout has them all and not only
the ones in the viewport, e.g. the rows of the current page of a pager. A grid with more rows, or with rows that are
not loaded yet, e.g. of a virtual scroll view, prints the ones that it shows. Default is `1000`, and `0` turns it
off. The print styles of the theme let the viewport grow to the rows while printing, see the `sg-printing` class
that the container has then.

***

### removeNode()?

> `optional` **removeNode**: (`node`) => `void`

Defined in: [src/core/gridoptions.ts:403](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L403)

Function to handle removing a DOM node, used for custom cleanup logic. Default is `null` or jQuery.remove if available.

#### Parameters

##### node

`Element`

#### Returns

`void`

***

### renderAllCells?

> `optional` **renderAllCells**: `boolean`

Defined in: [src/core/gridoptions.ts:381](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L381)

Defaults to `false`. If `true`, renders all cells (row columns) in the viewport, at the cost of higher memory usage and reduced performance.

***

### renderAllRows?

> `optional` **renderAllRows**: `boolean`

Defined in: [src/core/gridoptions.ts:398](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L398)

Defaults to `false`. If `true`, renders all rows in the viewport, at the cost of higher memory usage and reduced performance.
When both renderAllCells and renderAllRows are true, all cells in the grid are rendered (e.g. virtualization is disabled),
which can be very slow for large datasets, but may be desired to keep all rows and cells in the DOM for accessibility purposes,
proper tabbing and screen reader support.

***

### rowHeight?

> `optional` **rowHeight**: `number`

Defined in: [src/core/gridoptions.ts:408](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L408)

Defaults to `30`. Height of rows in pixels.

***

### rtl?

> `optional` **rtl**: `boolean`

Defined in: [src/core/gridoptions.ts:413](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L413)

Default is based on document element's (`<html/>`) `dir` property.. If `true`, enables right-to-left text direction.

***

### sanitizer()?

> `optional` **sanitizer**: (`dirtyHtml`) => `string`

Defined in: [src/core/gridoptions.ts:419](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L419)

Optional function for sanitizing HTML strings to avoid XSS attacks.
Default is `DOMPurify.sanitize` if available globally, otherwise falls back to `basicDOMSanitizer`.

#### Parameters

##### dirtyHtml

`string`

#### Returns

`string`

***

### selectedCellCssClass?

> `optional` **selectedCellCssClass**: `string`

Defined in: [src/core/gridoptions.ts:424](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L424)

CSS class applied to selected cells. Default is `"selected"`.

***

### showCellSelection?

> `optional` **showCellSelection**: `boolean`

Defined in: [src/core/gridoptions.ts:429](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L429)

Defaults to `true`. If `true`, shows cell selection indicators.

***

### showColumnHeader?

> `optional` **showColumnHeader**: `boolean`

Defined in: [src/core/gridoptions.ts:442](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L442)

Defaults to `true`. If `true`, displays the column header.

***

### showFooterRow?

> `optional` **showFooterRow**: `boolean`

Defined in: [src/core/gridoptions.ts:447](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L447)

Defaults to `false`. If `true`, displays the footer row.

***

### showGroupingPanel?

> `optional` **showGroupingPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:452](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L452)

Defaults to `false`. If `true`, displays the grouping panel.

***

### showHeaderRow?

> `optional` **showHeaderRow**: `boolean`

Defined in: [src/core/gridoptions.ts:457](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L457)

Defaults to `false`. If `true`, displays the header row.

***

### ~~showPreHeaderPanel?~~

> `optional` **showPreHeaderPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:462](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L462)

#### Deprecated

Use showGroupingPanel option instead.

***

### showTopPanel?

> `optional` **showTopPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:467](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L467)

Defaults to `false`. If `true`, displays the post-header panel for additional controls or information.

***

### styleNonce?

> `optional` **styleNonce**: `string`

Defined in: [src/core/gridoptions.ts:479](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L479)

Nonce value for CSP (Content Security Policy) when `useCssVars` is `false`. Applied to the dynamically
created `<style>` element to allow inline CSS injection without violating CSP rules.
If not provided, the grid will attempt to detect a nonce from a meta element with `csp-nonce` name or from existing `<style>` or `<script>` elements on the page.

***

### suppressActiveCellChangeOnEdit?

> `optional` **suppressActiveCellChangeOnEdit**: `boolean`

Defined in: [src/core/gridoptions.ts:472](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L472)

Defaults to `false`. If `true`, suppresses the activation of cells when they contain an editor and are clicked.

***

### syncColumnCellResize?

> `optional` **syncColumnCellResize**: `boolean`

Defined in: [src/core/gridoptions.ts:484](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L484)

Defaults to `false`. If `true`, synchronizes column resizing with cell resizing.

***

### topPanelHeight?

> `optional` **topPanelHeight**: `number`

Defined in: [src/core/gridoptions.ts:489](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L489)

Defaults to null which means the top panel height is calculated based on CSS rules.

***

### useCssVars?

> `optional` **useCssVars**: `number` \| `boolean`

Defined in: [src/core/gridoptions.ts:506](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L506)

Defaults to `true` which is equivalent to 100. If `true`, uses CSS variables for styling (for up to 100 cols).
If set to a number, enables CSS variables only if column count is less than or equal to that number.
This is dependent on the stylesheet which only supports up to 100 columns by default.
But if you defined your own stylesheet with more columns, you can set this to a higher number.

If set to `false`, uses a dynamic `<style>` element (with optional `styleNonce` for CSP) to inject CSS rules
for positioning, avoiding inline styles entirely.

***

### ~~useLegacyUI?~~

> `optional` **useLegacyUI**: `boolean`

Defined in: [src/core/gridoptions.ts:494](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L494)

#### Deprecated

This option has no effect.

***

### viewportClass?

> `optional` **viewportClass**: `string`

Defined in: [src/core/gridoptions.ts:511](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L511)

CSS class applied to the viewport container. Default is `undefined`.
