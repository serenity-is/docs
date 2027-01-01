[@serenity-is/sleekgrid](../README.md) / GridOptions

# Interface: GridOptions\<TItem\>

Defined in: [src/core/gridoptions.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts)

Configuration options for the SleekGrid component.

## Type Parameters

### TItem

`TItem` = `any`

The type of items in the grid.

## Properties

### addNewRowCssClass?

> `optional` **addNewRowCssClass**: `string`

CSS class applied to newly added rows for custom styling. Default is `"new-row"`.

***

### alwaysAllowHorizontalScroll?

> `optional` **alwaysAllowHorizontalScroll**: `boolean`

Defaults to `false`. If `true`, a horizontal scrollbar is always visible regardless of content width.

***

### alwaysShowVerticalScroll?

> `optional` **alwaysShowVerticalScroll**: `boolean`

Defaults to `false`. If `true`, a vertical scrollbar is always visible, useful for fixed-height grids or menus.

***

### asyncEditorLoadDelay?

> `optional` **asyncEditorLoadDelay**: `number`

Defaults to `100`. Delay in milliseconds before asynchronous loading of editors.

***

### asyncEditorLoading?

> `optional` **asyncEditorLoading**: `boolean`

Defaults to `false`. If `true`, editors are loaded asynchronously, reducing initial rendering load.

***

### asyncPostCleanupDelay?

> `optional` **asyncPostCleanupDelay**: `number`

Defaults to `40`. Delay in milliseconds before cleaning up post-rendered elements.

***

### asyncPostRenderDelay?

> `optional` **asyncPostRenderDelay**: `number`

Defaults to `-1` which means immediate execution. Delay in milliseconds before starting asynchronous post-rendering.

***

### autoEdit?

> `optional` **autoEdit**: `boolean`

Defaults to `true`. If `true`, automatically opens the cell editor when a cell gains focus.

***

### autoHeight?

> `optional` **autoHeight**: `boolean`

Defaults to `false`. If `true`, automatically adjusts the grid's height to fit the entire content without scrolling.

***

### bodyScroller?

> `optional` **bodyScroller**: `boolean`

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

CSS class applied to cells with a flashing effect. Default is `"flashing"`.

***

### columns?

> `optional` **columns**: [`Column`](Column.md)\<`TItem`\>[]

Array of column definitions for the grid.

***

### ~~createPreHeaderPanel?~~

> `optional` **createPreHeaderPanel**: `boolean`

#### Deprecated

Use showGroupingPanel option instead.

***

### dataItemColumnValueExtractor()?

> `optional` **dataItemColumnValueExtractor**: (`item`, `column`) => `void`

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

Defaults to `80`. Default width of columns in pixels.

***

### defaultFormat?

> `optional` **defaultFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Default formatting options for columns. Default is `defaultColumnFormat`.

***

### defaultFormatter?

> `optional` **defaultFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Default formatter function for cells.

***

### editable?

> `optional` **editable**: `boolean`

Defaults to `false`. If `true`, cells can be edited inline.

***

### editCommandHandler()?

> `optional` **editCommandHandler**: (`item`, `column`, `command`) => `void`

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

Defaults to `false`. If `true`, enables navigation between cells using left and right arrow keys within the editor.

***

### editorFactory?

> `optional` **editorFactory**: [`EditorFactory`](EditorFactory.md)

Factory function for creating custom editors. Default is `null`.

***

### editorLock?

> `optional` **editorLock**: [`EditorLock`](../classes/EditorLock.md)

Global editor lock instance, used for managing concurrent editor access. Default is `GlobalEditorLock`.

***

### emptyNode()?

> `optional` **emptyNode**: (`node`) => `void`

Function to handle clearing a DOM node, used for custom cleanup logic. Default is `null`.

#### Parameters

##### node

`Element`

#### Returns

`void`

***

### enableAddRow?

> `optional` **enableAddRow**: `boolean`

Defaults to `false`. If `true`, enables the ability to add new rows to the grid.

***

### enableAsyncPostRender?

> `optional` **enableAsyncPostRender**: `boolean`

Defaults to `false`. If `true`, enables asynchronous post-rendering.

***

### enableAsyncPostRenderCleanup?

> `optional` **enableAsyncPostRenderCleanup**: `boolean`

Defaults to `false`. If `true`, enables cleanup after asynchronous post-rendering.

***

### enableCellNavigation?

> `optional` **enableCellNavigation**: `boolean` \| `"row"`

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

Defaults to `false`. If `true`, allows selection of cell ranges.

***

### enableColumnReorder?

> `optional` **enableColumnReorder**: `boolean`

Defaults to `true`. If `true`, enables column reordering.

***

### enableHtmlRendering?

> `optional` **enableHtmlRendering**: `boolean`

Allow returning raw HTML strings from formatters and use `innerHTML` to render them. Defaults to `false` for tighter security.
It is recommended to leave this as `false` for better security and to avoid XSS vulnerabilities. In that case, formatters should return plain text or DOM elements.

***

### enableRowReordering?

> `optional` **enableRowReordering**: `boolean`

Defaults to `false`. If `true`, enables row reordering.

***

### enableTabKeyNavigation?

> `optional` **enableTabKeyNavigation**: `boolean`

Defaults to `true`. If `true`, enables navigation between cells using the Tab key.

***

### enableTextSelectionOnCells?

> `optional` **enableTextSelectionOnCells**: `boolean`

Defaults to `false`. If `true`, enables text selection within cells.

***

### endPaneScrollbar?

> `optional` **endPaneScrollbar**: `boolean`

Defaults to `true`. Whether the vertical scrollbar is shown at the far end of the grid, after the columns that are
pinned to the end, instead of between them and the scrolling columns. The pane of the pinned columns then has the
scrollbar, and the main pane reaches under it, so that its own scrollbar is covered. It only applies to a grid that
has columns pinned to the end, and not to one with `autoHeight`. The container of the grid gets the `sg-vbar-end`
class while it applies.

***

### explicitInitialization?

> `optional` **explicitInitialization**: `boolean`

Defaults to `false`. If `true`, requires explicit initialization of the grid.

***

### fillRows?

> `optional` **fillRows**: `boolean`

Defaults to `true`. Whether the rows fill the width of the main pane when the columns are narrower than it, with an
empty `slick-cell sg-fill` cell after the last column, so that the lines, the stripes and the fills of the rows reach
the columns that are pinned to the end, or the end of the grid. The container gets the `sg-fill-rows` class.

***

### footerRowHeight?

> `optional` **footerRowHeight**: `number`

Defaults to null which means the footer row height is calculated based on CSS rules.

***

### forceFitColumns?

> `optional` **forceFitColumns**: `boolean`

Defaults to `false`. If `true`, forces columns to fit the grid width.
Set `forceFitLimits` to bound how much the columns may shrink or grow while fitting.

***

### forceFitLimits?

> `optional` **forceFitLimits**: [`ForceFitLimits`](ForceFitLimits.md) \| `"none"`

Defaults to `null`, which, like `"none"`, fits the columns the classic way: they shrink down to their minimum
width and grow without limit, and the fitted widths replace the widths of the columns. Use `"none"` in a grid
that must be exactly as wide as its place, e.g. an editor in a dialog, to fit the classic way even when the
application sets limits for all grids with `gridDefaults.forceFitLimits`.

When set, fitting with `forceFitColumns` starts each time from the base width of every column, the width
the column had before fitting, and keeps each column between the floor and the cap these limits give.
The widest columns shrink first, and `Column.fit` tells which columns shrink or grow before the others.
When all columns reach their floor the grid scrolls, and when all reach their cap the space after the
last column stays empty. A column the user resizes keeps that width, and the other columns fit around it.

***

### forceSyncScrolling?

> `optional` **forceSyncScrolling**: `boolean`

Defaults to `false`. If `true`, synchronizes scrolling between the grid and its container.

***

### forceSyncScrollInterval?

> `optional` **forceSyncScrollInterval**: `number`

Defaults to `250`. Interval in milliseconds for synchronizing scrolling when `forceSyncScrolling` is enabled.

***

### formatterFactory?

> `optional` **formatterFactory**: [`FormatterFactory`](FormatterFactory.md)

Factory function for creating custom formatters. Default is `null`.

***

### frozenBottom?

> `optional` **frozenBottom**: `boolean` \| `number`

Defaults to `false`. If `true`, requests frozen rows at the bottom edge of the grid.
Layouts without bottom-frozen row support leave `frozenRows` unfrozen.

***

### frozenColumns?

> `optional` **frozenColumns**: `number`

Defaults to `undefined`. If specified, freezes the given number of columns on the left edge of the grid.
Prefer setting column.frozen = 'true' for individual columns as this is only for compatibility.

***

### frozenRows?

> `optional` **frozenRows**: `number`

Defaults to `undefined`. If specified, freezes the given number of rows at the top, or at the
bottom when `frozenBottom` is `true` and the layout supports bottom-frozen rows. Otherwise,
those rows are left unfrozen when `frozenBottom` is `true`.

***

### fullWidthRows?

> `optional` **fullWidthRows**: `boolean`

Defaults to `false`. If `true`, makes rows take the full width of the grid.

***

### groupingPanel?

> `optional` **groupingPanel**: `boolean`

Defaults to `false`. If `true`, shows the grouping panel for grouping columns.

***

### groupingPanelHeight?

> `optional` **groupingPanelHeight**: `number`

Defaults to null, e.g. calculated based on CSS. Height of the grouping panel in pixels.

***

### groupTotalsFormat()?

> `optional` **groupTotalsFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Function to format group totals for display in the grouping panel.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### ~~groupTotalsFormatter()?~~

> `optional` **groupTotalsFormatter**: (`totals?`, `column?`, `grid?`) => `string`

Function to format group totals for display in the grouping panel.

#### Deprecated

Use `groupTotalsFormat` with `FormatterContext<IGroupTotals>` signature instead.

#### Parameters

##### totals?

[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>

##### column?

[`Column`](Column.md)\<`TItem`\>

##### grid?

[`ISleekGrid`](ISleekGrid.md)

#### Returns

`string`

***

### headerRowHeight?

> `optional` **headerRowHeight**: `number`

Defaults to null, e.g. calculated based on CSS. Height of the header row in pixels.

***

### highlightActiveRow?

> `optional` **highlightActiveRow**: `boolean`

Defaults to `false`. If `true`, the row of the active cell is highlighted as well as the cell, e.g.
for a grid that is edited a row at a time, where the row that has the cursor is the one being edited.
It only shows when a style tells what the highlight is, e.g. through the `slick-highlight-active-row`
class of the container, which this option sets.

***

### jQuery?

> `optional` **jQuery**: `object`

jQuery object for compatibility or custom integration purposes. Default is `undefined` unless jQuery is available in the global object (e.g. window).

#### Type Declaration

##### fn

`any`

##### ready

`any`

***

### layoutEngine?

> `optional` **layoutEngine**: [`LayoutEngine`](LayoutEngine.md) \| (() => [`LayoutEngine`](LayoutEngine.md))

Layout engine for custom grid layouts. Default is `BasicLayout`. Use FrozenLayout to enable frozen columns / rows.

***

### leaveSpaceForNewRows?

> `optional` **leaveSpaceForNewRows**: `boolean`

Defaults to `false`. If `true`, leaves space for new rows in the DOM visible buffer.

***

### minBuffer?

> `optional` **minBuffer**: `number`

Defaults to `3`. Minimum number of rows to keep in the buffer.

***

### multiColumnSort?

> `optional` **multiColumnSort**: `boolean`

Defaults to `false`. If `true`, allows sorting by multiple columns simultaneously.

***

### multiSelect?

> `optional` **multiSelect**: `boolean`

Defaults to `true`. If `true`, enables multiple cell selection.

***

### ~~preHeaderPanelHeight?~~

> `optional` **preHeaderPanelHeight**: `number`

#### Deprecated

Use groupingPanelHeight option instead.

***

### printRowLimit?

> `optional` **printRowLimit**: `number`

The most rows that the grid draws all of while the page is printed, so that the printout has them all and not only
the ones in the viewport, e.g. the rows of the current page of a pager. A grid with more rows, or with rows that are
not loaded yet, e.g. of a virtual scroll view, prints the ones that it shows. Default is `1000`, and `0` turns it
off. The print styles of the theme let the viewport grow to the rows while printing, see the `sg-printing` class
that the container has then.

***

### removeNode()?

> `optional` **removeNode**: (`node`) => `void`

Function to handle removing a DOM node, used for custom cleanup logic. Default is `null` or jQuery.remove if available.

#### Parameters

##### node

`Element`

#### Returns

`void`

***

### renderAllCells?

> `optional` **renderAllCells**: `boolean`

Defaults to `false`. If `true`, renders all cells (row columns) in the viewport, at the cost of higher memory usage and reduced performance.

***

### renderAllRows?

> `optional` **renderAllRows**: `boolean`

Defaults to `false`. If `true`, renders all rows in the viewport, at the cost of higher memory usage and reduced performance.
When both renderAllCells and renderAllRows are true, all cells in the grid are rendered (e.g. virtualization is disabled),
which can be very slow for large datasets, but may be desired to keep all rows and cells in the DOM for accessibility purposes,
proper tabbing and screen reader support.

***

### rowHeight?

> `optional` **rowHeight**: `number`

Defaults to `30`. Height of rows in pixels.

***

### rtl?

> `optional` **rtl**: `boolean`

Default is based on document element's (`<html/>`) `dir` property.. If `true`, enables right-to-left text direction.

***

### sanitizer()?

> `optional` **sanitizer**: (`dirtyHtml`) => `string`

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

CSS class applied to selected cells. Default is `"selected"`.

***

### showCellSelection?

> `optional` **showCellSelection**: `boolean`

Defaults to `true`. If `true`, shows cell selection indicators.

***

### showColumnHeader?

> `optional` **showColumnHeader**: `boolean`

Defaults to `true`. If `true`, displays the column header.

***

### showFooterRow?

> `optional` **showFooterRow**: `boolean`

Defaults to `false`. If `true`, displays the footer row.

***

### showGroupingPanel?

> `optional` **showGroupingPanel**: `boolean`

Defaults to `false`. If `true`, displays the grouping panel.

***

### showHeaderRow?

> `optional` **showHeaderRow**: `boolean`

Defaults to `false`. If `true`, displays the header row.

***

### ~~showPreHeaderPanel?~~

> `optional` **showPreHeaderPanel**: `boolean`

#### Deprecated

Use showGroupingPanel option instead.

***

### showTopPanel?

> `optional` **showTopPanel**: `boolean`

Defaults to `false`. If `true`, displays the post-header panel for additional controls or information.

***

### styleNonce?

> `optional` **styleNonce**: `string`

Nonce value for CSP (Content Security Policy) when `useCssVars` is `false`. Applied to the dynamically
created `<style>` element to allow inline CSS injection without violating CSP rules.
If not provided, the grid will attempt to detect a nonce from a meta element with `csp-nonce` name or from existing `<style>` or `<script>` elements on the page.

***

### suppressActiveCellChangeOnEdit?

> `optional` **suppressActiveCellChangeOnEdit**: `boolean`

Defaults to `false`. If `true`, suppresses the activation of cells when they contain an editor and are clicked.

***

### syncColumnCellResize?

> `optional` **syncColumnCellResize**: `boolean`

Defaults to `false`. If `true`, synchronizes column resizing with cell resizing.

***

### topPanelHeight?

> `optional` **topPanelHeight**: `number`

Defaults to null which means the top panel height is calculated based on CSS rules.

***

### useCssVars?

> `optional` **useCssVars**: `boolean` \| `number`

Defaults to `true` which is equivalent to 100. If `true`, uses CSS variables for styling (for up to 100 cols).
If set to a number, enables CSS variables only if column count is less than or equal to that number.
This is dependent on the stylesheet which only supports up to 100 columns by default.
But if you defined your own stylesheet with more columns, you can set this to a higher number.

If set to `false`, uses a dynamic `<style>` element (with optional `styleNonce` for CSP) to inject CSS rules
for positioning, avoiding inline styles entirely.

***

### ~~useLegacyUI?~~

> `optional` **useLegacyUI**: `boolean`

#### Deprecated

This option has no effect.

***

### viewportClass?

> `optional` **viewportClass**: `string`

CSS class applied to the viewport container. Default is `undefined`.
