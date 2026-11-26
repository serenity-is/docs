[@serenity-is/sleekgrid](../README.md) / GridOptions

# Interface: GridOptions\<TItem\>

Defined in: [src/core/gridoptions.ts:13](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L13)

Configuration options for the SleekGrid component.

## Type Parameters

### TItem

`TItem` = `any`

The type of items in the grid.

## Properties

### addNewRowCssClass?

> `optional` **addNewRowCssClass**: `string`

Defined in: [src/core/gridoptions.ts:17](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L17)

CSS class applied to newly added rows for custom styling. Default is `"new-row"`.

***

### alwaysAllowHorizontalScroll?

> `optional` **alwaysAllowHorizontalScroll**: `boolean`

Defined in: [src/core/gridoptions.ts:22](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L22)

Defaults to `false`. If `true`, a horizontal scrollbar is always visible regardless of content width.

***

### alwaysShowVerticalScroll?

> `optional` **alwaysShowVerticalScroll**: `boolean`

Defined in: [src/core/gridoptions.ts:27](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L27)

Defaults to `false`. If `true`, a vertical scrollbar is always visible, useful for fixed-height grids or menus.

***

### asyncEditorLoadDelay?

> `optional` **asyncEditorLoadDelay**: `number`

Defined in: [src/core/gridoptions.ts:48](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L48)

Defaults to `100`. Delay in milliseconds before asynchronous loading of editors.

***

### asyncEditorLoading?

> `optional` **asyncEditorLoading**: `boolean`

Defined in: [src/core/gridoptions.ts:53](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L53)

Defaults to `false`. If `true`, editors are loaded asynchronously, reducing initial rendering load.

***

### asyncPostCleanupDelay?

> `optional` **asyncPostCleanupDelay**: `number`

Defined in: [src/core/gridoptions.ts:58](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L58)

Defaults to `40`. Delay in milliseconds before cleaning up post-rendered elements.

***

### asyncPostRenderDelay?

> `optional` **asyncPostRenderDelay**: `number`

Defined in: [src/core/gridoptions.ts:63](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L63)

Defaults to `-1` which means immediate execution. Delay in milliseconds before starting asynchronous post-rendering.

***

### autoEdit?

> `optional` **autoEdit**: `boolean`

Defined in: [src/core/gridoptions.ts:68](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L68)

Defaults to `true`. If `true`, automatically opens the cell editor when a cell gains focus.

***

### autoHeight?

> `optional` **autoHeight**: `boolean`

Defined in: [src/core/gridoptions.ts:73](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L73)

Defaults to `false`. If `true`, automatically adjusts the grid's height to fit the entire content without scrolling.

***

### cellFlashingCssClass?

> `optional` **cellFlashingCssClass**: `string`

Defined in: [src/core/gridoptions.ts:78](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L78)

CSS class applied to cells with a flashing effect. Default is `"flashing"`.

***

### columns?

> `optional` **columns**: [`Column`](Column.md)\<`TItem`\>[]

Defined in: [src/core/gridoptions.ts:88](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L88)

Array of column definitions for the grid.

***

### ~~createPreHeaderPanel?~~

> `optional` **createPreHeaderPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:93](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L93)

#### Deprecated

Use showGroupingPanel option instead.

***

### dataItemColumnValueExtractor()?

> `optional` **dataItemColumnValueExtractor**: (`item`, `column`) => `void`

Defined in: [src/core/gridoptions.ts:98](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L98)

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

Defined in: [src/core/gridoptions.ts:103](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L103)

Defaults to `80`. Default width of columns in pixels.

***

### defaultFormat?

> `optional` **defaultFormat**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/gridoptions.ts:108](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L108)

Default formatting options for columns. Default is `defaultColumnFormat`.

***

### defaultFormatter?

> `optional` **defaultFormatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/gridoptions.ts:113](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L113)

Default formatter function for cells.

***

### editable?

> `optional` **editable**: `boolean`

Defined in: [src/core/gridoptions.ts:118](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L118)

Defaults to `false`. If `true`, cells can be edited inline.

***

### editCommandHandler()?

> `optional` **editCommandHandler**: (`item`, `column`, `command`) => `void`

Defined in: [src/core/gridoptions.ts:123](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L123)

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

Defined in: [src/core/gridoptions.ts:128](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L128)

Defaults to `false`. If `true`, enables navigation between cells using left and right arrow keys within the editor.

***

### editorFactory?

> `optional` **editorFactory**: [`EditorFactory`](EditorFactory.md)

Defined in: [src/core/gridoptions.ts:133](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L133)

Factory function for creating custom editors. Default is `null`.

***

### editorLock?

> `optional` **editorLock**: [`EditorLock`](../classes/EditorLock.md)

Defined in: [src/core/gridoptions.ts:138](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L138)

Global editor lock instance, used for managing concurrent editor access. Default is `GlobalEditorLock`.

***

### emptyNode()?

> `optional` **emptyNode**: (`node`) => `void`

Defined in: [src/core/gridoptions.ts:83](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L83)

Function to handle clearing a DOM node, used for custom cleanup logic. Default is `null`.

#### Parameters

##### node

`Element`

#### Returns

`void`

***

### enableAddRow?

> `optional` **enableAddRow**: `boolean`

Defined in: [src/core/gridoptions.ts:143](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L143)

Defaults to `false`. If `true`, enables the ability to add new rows to the grid.

***

### enableAsyncPostRender?

> `optional` **enableAsyncPostRender**: `boolean`

Defined in: [src/core/gridoptions.ts:148](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L148)

Defaults to `false`. If `true`, enables asynchronous post-rendering.

***

### enableAsyncPostRenderCleanup?

> `optional` **enableAsyncPostRenderCleanup**: `boolean`

Defined in: [src/core/gridoptions.ts:153](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L153)

Defaults to `false`. If `true`, enables cleanup after asynchronous post-rendering.

***

### enableCellNavigation?

> `optional` **enableCellNavigation**: `boolean` \| `"row"`

Defined in: [src/core/gridoptions.ts:165](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L165)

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

Defined in: [src/core/gridoptions.ts:170](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L170)

Defaults to `false`. If `true`, allows selection of cell ranges.

***

### enableColumnReorder?

> `optional` **enableColumnReorder**: `boolean`

Defined in: [src/core/gridoptions.ts:175](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L175)

Defaults to `true`. If `true`, enables column reordering.

***

### enableHtmlRendering?

> `optional` **enableHtmlRendering**: `boolean`

Defined in: [src/core/gridoptions.ts:181](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L181)

Allow returning raw HTML strings from formatters and use `innerHTML` to render them. Defaults to `false` for tighter security.
It is recommended to leave this as `false` for better security and to avoid XSS vulnerabilities. In that case, formatters should return plain text or DOM elements.

***

### enableRowReordering?

> `optional` **enableRowReordering**: `boolean`

Defined in: [src/core/gridoptions.ts:186](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L186)

Defaults to `false`. If `true`, enables row reordering.

***

### enableTabKeyNavigation?

> `optional` **enableTabKeyNavigation**: `boolean`

Defined in: [src/core/gridoptions.ts:191](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L191)

Defaults to `true`. If `true`, enables navigation between cells using the Tab key.

***

### enableTextSelectionOnCells?

> `optional` **enableTextSelectionOnCells**: `boolean`

Defined in: [src/core/gridoptions.ts:196](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L196)

Defaults to `false`. If `true`, enables text selection within cells.

***

### endPaneScrollbar?

> `optional` **endPaneScrollbar**: `boolean`

Defined in: [src/core/gridoptions.ts:36](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L36)

Defaults to `true`. Whether the vertical scrollbar is shown at the far end of the grid, after the columns that are
pinned to the end, instead of between them and the scrolling columns. The pane of the pinned columns then has the
scrollbar, and the main pane reaches under it, so that its own scrollbar is covered. It only applies to a grid that
has columns pinned to the end, and not to one with `autoHeight`. The container of the grid gets the `sg-vbar-end`
class while it applies.

***

### explicitInitialization?

> `optional` **explicitInitialization**: `boolean`

Defined in: [src/core/gridoptions.ts:201](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L201)

Defaults to `false`. If `true`, requires explicit initialization of the grid.

***

### fillRows?

> `optional` **fillRows**: `boolean`

Defined in: [src/core/gridoptions.ts:43](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L43)

Defaults to `true`. Whether the rows fill the width of the main pane when the columns are narrower than it, with an
empty `slick-cell sg-fill` cell after the last column, so that the lines, the stripes and the fills of the rows reach
the columns that are pinned to the end, or the end of the grid. The container gets the `sg-fill-rows` class.

***

### footerRowHeight?

> `optional` **footerRowHeight**: `number`

Defined in: [src/core/gridoptions.ts:206](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L206)

Defaults to null which means the footer row height is calculated based on CSS rules.

***

### forceFitColumns?

> `optional` **forceFitColumns**: `boolean`

Defined in: [src/core/gridoptions.ts:211](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L211)

Defaults to `false`. If `true`, forces columns to fit the grid width.

***

### forceSyncScrolling?

> `optional` **forceSyncScrolling**: `boolean`

Defined in: [src/core/gridoptions.ts:216](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L216)

Defaults to `false`. If `true`, synchronizes scrolling between the grid and its container.

***

### forceSyncScrollInterval?

> `optional` **forceSyncScrollInterval**: `number`

Defined in: [src/core/gridoptions.ts:221](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L221)

Defaults to `250`. Interval in milliseconds for synchronizing scrolling when `forceSyncScrolling` is enabled.

***

### formatterFactory?

> `optional` **formatterFactory**: [`FormatterFactory`](FormatterFactory.md)

Defined in: [src/core/gridoptions.ts:226](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L226)

Factory function for creating custom formatters. Default is `null`.

***

### frozenBottom?

> `optional` **frozenBottom**: `number` \| `boolean`

Defined in: [src/core/gridoptions.ts:232](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L232)

Defaults to `false`. If `true`, requests frozen rows at the bottom edge of the grid.
Layouts without bottom-frozen row support leave `frozenRows` unfrozen.

***

### frozenColumns?

> `optional` **frozenColumns**: `number`

Defined in: [src/core/gridoptions.ts:238](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L238)

Defaults to `undefined`. If specified, freezes the given number of columns on the left edge of the grid.
Prefer setting column.frozen = 'true' for individual columns as this is only for compatibility.

***

### frozenRows?

> `optional` **frozenRows**: `number`

Defined in: [src/core/gridoptions.ts:245](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L245)

Defaults to `undefined`. If specified, freezes the given number of rows at the top, or at the
bottom when `frozenBottom` is `true` and the layout supports bottom-frozen rows. Otherwise,
those rows are left unfrozen when `frozenBottom` is `true`.

***

### fullWidthRows?

> `optional` **fullWidthRows**: `boolean`

Defined in: [src/core/gridoptions.ts:250](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L250)

Defaults to `false`. If `true`, makes rows take the full width of the grid.

***

### groupingPanel?

> `optional` **groupingPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:255](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L255)

Defaults to `false`. If `true`, shows the grouping panel for grouping columns.

***

### groupingPanelHeight?

> `optional` **groupingPanelHeight**: `number`

Defined in: [src/core/gridoptions.ts:260](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L260)

Defaults to null, e.g. calculated based on CSS. Height of the grouping panel in pixels.

***

### groupTotalsFormat()?

> `optional` **groupTotalsFormat**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Defined in: [src/core/gridoptions.ts:265](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L265)

Function to format group totals for display in the grouping panel.

#### Parameters

##### ctx

[`FormatterContext`](FormatterContext.md)\<[`IGroupTotals`](IGroupTotals.md)\<`TItem`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### ~~groupTotalsFormatter()?~~

> `optional` **groupTotalsFormatter**: (`totals?`, `column?`, `grid?`) => `string`

Defined in: [src/core/gridoptions.ts:271](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L271)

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

Defined in: [src/core/gridoptions.ts:276](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L276)

Defaults to null, e.g. calculated based on CSS. Height of the header row in pixels.

***

### highlightActiveRow?

> `optional` **highlightActiveRow**: `boolean`

Defined in: [src/core/gridoptions.ts:363](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L363)

Defaults to `false`. If `true`, the row of the active cell is highlighted as well as the cell, e.g.
for a grid that is edited a row at a time, where the row that has the cursor is the one being edited.
It only shows when a style tells what the highlight is, e.g. through the `slick-highlight-active-row`
class of the container, which this option sets.

***

### jQuery?

> `optional` **jQuery**: `object`

Defined in: [src/core/gridoptions.ts:281](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L281)

jQuery object for compatibility or custom integration purposes. Default is `undefined` unless jQuery is available in the global object (e.g. window).

#### fn

> **fn**: `any`

#### ready

> **ready**: `any`

***

### layoutEngine?

> `optional` **layoutEngine**: [`LayoutEngine`](LayoutEngine.md) \| () => [`LayoutEngine`](LayoutEngine.md)

Defined in: [src/core/gridoptions.ts:291](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L291)

Layout engine for custom grid layouts. Default is `BasicLayout`. Use FrozenLayout to enable frozen columns / rows.

***

### leaveSpaceForNewRows?

> `optional` **leaveSpaceForNewRows**: `boolean`

Defined in: [src/core/gridoptions.ts:286](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L286)

Defaults to `false`. If `true`, leaves space for new rows in the DOM visible buffer.

***

### minBuffer?

> `optional` **minBuffer**: `number`

Defined in: [src/core/gridoptions.ts:296](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L296)

Defaults to `3`. Minimum number of rows to keep in the buffer.

***

### multiColumnSort?

> `optional` **multiColumnSort**: `boolean`

Defined in: [src/core/gridoptions.ts:301](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L301)

Defaults to `false`. If `true`, allows sorting by multiple columns simultaneously.

***

### multiSelect?

> `optional` **multiSelect**: `boolean`

Defined in: [src/core/gridoptions.ts:306](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L306)

Defaults to `true`. If `true`, enables multiple cell selection.

***

### ~~preHeaderPanelHeight?~~

> `optional` **preHeaderPanelHeight**: `number`

Defined in: [src/core/gridoptions.ts:311](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L311)

#### Deprecated

Use groupingPanelHeight option instead.

***

### removeNode()?

> `optional` **removeNode**: (`node`) => `void`

Defined in: [src/core/gridoptions.ts:329](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L329)

Function to handle removing a DOM node, used for custom cleanup logic. Default is `null` or jQuery.remove if available.

#### Parameters

##### node

`Element`

#### Returns

`void`

***

### renderAllCells?

> `optional` **renderAllCells**: `boolean`

Defined in: [src/core/gridoptions.ts:316](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L316)

Defaults to `false`. If `true`, renders all cells (row columns) in the viewport, at the cost of higher memory usage and reduced performance.

***

### renderAllRows?

> `optional` **renderAllRows**: `boolean`

Defined in: [src/core/gridoptions.ts:324](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L324)

Defaults to `false`. If `true`, renders all rows in the viewport, at the cost of higher memory usage and reduced performance.
When both renderAllCells and renderAllRows are true, all cells in the grid are rendered (e.g. virtualization is disabled),
which can be very slow for large datasets, but may be desired to keep all rows and cells in the DOM for accessibility purposes,
proper tabbing and screen reader support.

***

### rowHeight?

> `optional` **rowHeight**: `number`

Defined in: [src/core/gridoptions.ts:334](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L334)

Defaults to `30`. Height of rows in pixels.

***

### rtl?

> `optional` **rtl**: `boolean`

Defined in: [src/core/gridoptions.ts:339](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L339)

Default is based on document element's (`<html/>`) `dir` property.. If `true`, enables right-to-left text direction.

***

### sanitizer()?

> `optional` **sanitizer**: (`dirtyHtml`) => `string`

Defined in: [src/core/gridoptions.ts:345](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L345)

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

Defined in: [src/core/gridoptions.ts:350](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L350)

CSS class applied to selected cells. Default is `"selected"`.

***

### showCellSelection?

> `optional` **showCellSelection**: `boolean`

Defined in: [src/core/gridoptions.ts:355](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L355)

Defaults to `true`. If `true`, shows cell selection indicators.

***

### showColumnHeader?

> `optional` **showColumnHeader**: `boolean`

Defined in: [src/core/gridoptions.ts:368](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L368)

Defaults to `true`. If `true`, displays the column header.

***

### showFooterRow?

> `optional` **showFooterRow**: `boolean`

Defined in: [src/core/gridoptions.ts:373](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L373)

Defaults to `false`. If `true`, displays the footer row.

***

### showGroupingPanel?

> `optional` **showGroupingPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:378](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L378)

Defaults to `false`. If `true`, displays the grouping panel.

***

### showHeaderRow?

> `optional` **showHeaderRow**: `boolean`

Defined in: [src/core/gridoptions.ts:383](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L383)

Defaults to `false`. If `true`, displays the header row.

***

### ~~showPreHeaderPanel?~~

> `optional` **showPreHeaderPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:388](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L388)

#### Deprecated

Use showGroupingPanel option instead.

***

### showTopPanel?

> `optional` **showTopPanel**: `boolean`

Defined in: [src/core/gridoptions.ts:393](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L393)

Defaults to `false`. If `true`, displays the post-header panel for additional controls or information.

***

### styleNonce?

> `optional` **styleNonce**: `string`

Defined in: [src/core/gridoptions.ts:405](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L405)

Nonce value for CSP (Content Security Policy) when `useCssVars` is `false`. Applied to the dynamically
created `<style>` element to allow inline CSS injection without violating CSP rules.
If not provided, the grid will attempt to detect a nonce from a meta element with `csp-nonce` name or from existing `<style>` or `<script>` elements on the page.

***

### suppressActiveCellChangeOnEdit?

> `optional` **suppressActiveCellChangeOnEdit**: `boolean`

Defined in: [src/core/gridoptions.ts:398](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L398)

Defaults to `false`. If `true`, suppresses the activation of cells when they contain an editor and are clicked.

***

### syncColumnCellResize?

> `optional` **syncColumnCellResize**: `boolean`

Defined in: [src/core/gridoptions.ts:410](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L410)

Defaults to `false`. If `true`, synchronizes column resizing with cell resizing.

***

### topPanelHeight?

> `optional` **topPanelHeight**: `number`

Defined in: [src/core/gridoptions.ts:415](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L415)

Defaults to null which means the top panel height is calculated based on CSS rules.

***

### useCssVars?

> `optional` **useCssVars**: `number` \| `boolean`

Defined in: [src/core/gridoptions.ts:432](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L432)

Defaults to `true` which is equivalent to 100. If `true`, uses CSS variables for styling (for up to 100 cols).
If set to a number, enables CSS variables only if column count is less than or equal to that number.
This is dependent on the stylesheet which only supports up to 100 columns by default.
But if you defined your own stylesheet with more columns, you can set this to a higher number.

If set to `false`, uses a dynamic `<style>` element (with optional `styleNonce` for CSP) to inject CSS rules
for positioning, avoiding inline styles entirely.

***

### ~~useLegacyUI?~~

> `optional` **useLegacyUI**: `boolean`

Defined in: [src/core/gridoptions.ts:420](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L420)

#### Deprecated

This option has no effect.

***

### viewportClass?

> `optional` **viewportClass**: `string`

Defined in: [src/core/gridoptions.ts:437](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/gridoptions.ts#L437)

CSS class applied to the viewport container. Default is `undefined`.
