[@serenity-is/sleekgrid](../README.md) / ISleekGrid

# Interface: ISleekGrid\<TItem\>

Defined in: [src/core/isleekgrid.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/isleekgrid.ts)

Full grid surface exposed to plugins, editors and external code.

## Extends

- [`CellNavigation`](CellNavigation.md).[`EditorHost`](EditorHost.md).[`GridPluginHost`](GridPluginHost.md)

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### onActiveCellChanged

> `readonly` **onActiveCellChanged**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCell`](ArgsCell.md)\>

Fired when the active cell changes. [ArgsCell](ArgsCell.md) payload.

***

### onActiveCellPositionChanged

> `readonly` **onActiveCellPositionChanged**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md)\>

Fired when the active cell's pixel position changes (e.g. after scrolling). [ArgsGrid](ArgsGrid.md) payload.

***

### onAddNewRow

> `readonly` **onAddNewRow**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsAddNewRow`](ArgsAddNewRow.md)\>

Fired when a new row is about to be added via the add-new-row row. [ArgsAddNewRow](ArgsAddNewRow.md) payload.

***

### onAfterInit

> `readonly` **onAfterInit**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md)\>

Fired once after `init()` completes. [ArgsGrid](ArgsGrid.md) payload.

***

### onBeforeCellEditorDestroy

> `readonly` **onBeforeCellEditorDestroy**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsEditorDestroy`](ArgsEditorDestroy.md)\>

Fired before a cell editor is destroyed; allows handlers to intercept. [ArgsEditorDestroy](ArgsEditorDestroy.md) payload.

***

### onBeforeDestroy

> `readonly` **onBeforeDestroy**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md)\>

Fired before the grid is destroyed. [ArgsGrid](ArgsGrid.md) payload.

***

### onBeforeEditCell

> `readonly` **onBeforeEditCell**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCellEdit`](ArgsCellEdit.md)\>

Fired before a cell enters edit mode; cancel with `e.preventDefault()`. [ArgsCellEdit](ArgsCellEdit.md) payload.

***

### onBeforeFooterRowCellDestroy

> `readonly` **onBeforeFooterRowCellDestroy**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumnNode`](ArgsColumnNode.md)\>

Fired before a footer row cell is destroyed. [ArgsColumnNode](ArgsColumnNode.md) payload.

***

### onBeforeHeaderCellDestroy

> `readonly` **onBeforeHeaderCellDestroy**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumnNode`](ArgsColumnNode.md)\>

Fired before a header cell is destroyed. [ArgsColumnNode](ArgsColumnNode.md) payload.

***

### onBeforeHeaderRowCellDestroy

> `readonly` **onBeforeHeaderRowCellDestroy**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumnNode`](ArgsColumnNode.md)\>

Fired before a header-row (filter) cell is destroyed. [ArgsColumnNode](ArgsColumnNode.md) payload.

***

### onCellChange

> `readonly` **onCellChange**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCellChange`](ArgsCellChange.md)\>

Fired after a cell value has changed and been committed. [ArgsCellChange](ArgsCellChange.md) payload.

***

### onCellCssStylesChanged

> `readonly` **onCellCssStylesChanged**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCssStyle`](ArgsCssStyle.md)\>

Fired when per-cell CSS styles change. [ArgsCssStyle](ArgsCssStyle.md) payload.

***

### onClick

> `readonly` **onClick**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCell`](ArgsCell.md), `MouseEvent`\>

Click on a body cell. [ArgsCell](ArgsCell.md), native `MouseEvent`.

***

### onColumnsReordered

> `readonly` **onColumnsReordered**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md)\>

Fired after columns are reordered. [ArgsGrid](ArgsGrid.md) payload.

***

### onColumnsResized

> `readonly` **onColumnsResized**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md)\>

Fired after columns are resized. [ArgsGrid](ArgsGrid.md) payload.

***

### onCompositeEditorChange

> **onCompositeEditorChange**: [`EventEmitter`](../classes/EventEmitter.md)\<`any`\>

Emits when a composite-editor field value changes; editors forward changes through this.

#### Inherited from

[`EditorHost`](EditorHost.md).[`onCompositeEditorChange`](EditorHost.md#oncompositeeditorchange)

***

### onContextMenu

> `readonly` **onContextMenu**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md), `UIEvent`\>

Context-menu event on the grid canvas. [ArgsGrid](ArgsGrid.md), native `UIEvent`.

***

### onDblClick

> `readonly` **onDblClick**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCell`](ArgsCell.md), `MouseEvent`\>

Double-click on a body cell. [ArgsCell](ArgsCell.md), native `MouseEvent`.

***

### onDrag

> `readonly` **onDrag**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsDrag`](ArgsDrag.md), `UIEvent`\>

Ongoing drag within the grid. [ArgsDrag](ArgsDrag.md), native `UIEvent`.

***

### onDragEnd

> `readonly` **onDragEnd**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsDrag`](ArgsDrag.md), `UIEvent`\>

Drag finished. [ArgsDrag](ArgsDrag.md), native `UIEvent`.

***

### onDragInit

> `readonly` **onDragInit**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsDrag`](ArgsDrag.md), `UIEvent`\>

Drag initialized (mousedown on a draggable surface). [ArgsDrag](ArgsDrag.md), native `UIEvent`.

***

### onDragStart

> `readonly` **onDragStart**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsDrag`](ArgsDrag.md), `UIEvent`\>

Drag started (after minimum movement threshold). [ArgsDrag](ArgsDrag.md), native `UIEvent`.

***

### onFooterRowCellRendered

> `readonly` **onFooterRowCellRendered**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumnNode`](ArgsColumnNode.md)\>

Fired after a footer row cell is rendered. [ArgsColumnNode](ArgsColumnNode.md) payload.

***

### onHeaderCellRendered

> `readonly` **onHeaderCellRendered**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumnNode`](ArgsColumnNode.md)\>

Fired after a header cell is rendered. [ArgsColumnNode](ArgsColumnNode.md) payload.

***

### onHeaderClick

> `readonly` **onHeaderClick**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumn`](ArgsColumn.md), `MouseEvent`\>

Click on a header cell. [ArgsColumn](ArgsColumn.md), native `MouseEvent`.

***

### onHeaderContextMenu

> `readonly` **onHeaderContextMenu**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumn`](ArgsColumn.md), `MouseEvent`\>

Context menu on a header cell. [ArgsColumn](ArgsColumn.md), native `MouseEvent`.

***

### onHeaderGroupRendered

> `readonly` **onHeaderGroupRendered**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsHeaderGroupNode`](ArgsHeaderGroupNode.md)\>

Fired after the header cell of a group of columns is rendered. [ArgsHeaderGroupNode](ArgsHeaderGroupNode.md) payload.

***

### onHeaderMouseEnter

> `readonly` **onHeaderMouseEnter**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumn`](ArgsColumn.md), `MouseEvent`\>

Pointer entered a header cell. [ArgsColumn](ArgsColumn.md), native `MouseEvent`.

***

### onHeaderMouseLeave

> `readonly` **onHeaderMouseLeave**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumn`](ArgsColumn.md), `MouseEvent`\>

Pointer left a header cell. [ArgsColumn](ArgsColumn.md), native `MouseEvent`.

***

### onHeaderRowCellRendered

> `readonly` **onHeaderRowCellRendered**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsColumnNode`](ArgsColumnNode.md)\>

Fired after a header-row (filter) cell is rendered. [ArgsColumnNode](ArgsColumnNode.md) payload.

***

### onKeyDown

> `readonly` **onKeyDown**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsCell`](ArgsCell.md), `KeyboardEvent`\>

Key down while a body cell is active. [ArgsCell](ArgsCell.md), native `KeyboardEvent`.

***

### onMouseEnter

> `readonly` **onMouseEnter**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md), `MouseEvent`\>

Pointer entered the grid. [ArgsGrid](ArgsGrid.md), native `MouseEvent`.

***

### onMouseLeave

> `readonly` **onMouseLeave**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md), `MouseEvent`\>

Pointer left the grid. [ArgsGrid](ArgsGrid.md), native `MouseEvent`.

***

### onScroll

> `readonly` **onScroll**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsScroll`](ArgsScroll.md)\>

Grid scrolled. [ArgsScroll](ArgsScroll.md) payload.

***

### onSelectedRowsChanged

> `readonly` **onSelectedRowsChanged**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsSelectedRowsChange`](ArgsSelectedRowsChange.md)\>

Selected rows changed. [ArgsSelectedRowsChange](ArgsSelectedRowsChange.md) payload.

***

### onSort

> `readonly` **onSort**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsSort`](ArgsSort.md)\>

Sorted columns changed. [ArgsSort](ArgsSort.md) payload.

***

### onValidationError

> `readonly` **onValidationError**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsValidationError`](ArgsValidationError.md)\>

Editor validation failed. [ArgsValidationError](ArgsValidationError.md) payload.

***

### onViewportChanged

> `readonly` **onViewportChanged**: [`EventEmitter`](../classes/EventEmitter.md)\<[`ArgsGrid`](ArgsGrid.md)\>

Visible viewport changed (scroll or resize). [ArgsGrid](ArgsGrid.md) payload.

***

### render()

> **render**: () => `void`

Immediately renders the grid (row/cell DOM), synchronizing canvases and headers.
Usually called internally via `invalidate()` + animation frame; call manually after batch updates.

#### Returns

`void`

***

### resizeCanvas()

> **resizeCanvas**: () => `void`

Recalculates canvas/viewport sizes and re-renders headers and rows. Call after external
container resize when `autoHeight` is off.

#### Returns

`void`

## Methods

### addCellCssStyles()

> **addCellCssStyles**(`key`, `hash`): `void`

Adds per-cell CSS styles under the given key; multiple callers can coexist via different keys.

#### Parameters

##### key

`string`

Bucket name to group styles so callers can later remove only their own styles.

##### hash

[`CellStylesHash`](../type-aliases/CellStylesHash.md)

Map of `row -> columnId -> cssClass`.

#### Returns

`void`

***

### autosizeColumns()

> **autosizeColumns**(): `void`

Auto-sizes columns to fit the container width, honouring `minWidth`/`maxWidth` and `forceFitColumns`.

#### Returns

`void`

***

### cancelCurrentEdit()

> **cancelCurrentEdit**(): `boolean`

Cancels the current cell edit without saving.

#### Returns

`boolean`

`true` if cancelled (or no edit was active).

***

### canCellBeActive()

> **canCellBeActive**(`row`, `cell`, `tab?`): `boolean`

Checks whether a cell can become the active cell (focusable and selectable).

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

##### tab?

`boolean`

Whether the check is for tab navigation (affects `tabbable` handling).

#### Returns

`boolean`

`true` if the cell may become active.

***

### canCellBeSelected()

> **canCellBeSelected**(`row`, `cell`): `boolean`

Checks whether a cell may be selected.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

#### Returns

`boolean`

`true` if the cell is selectable.

***

### clearTextSelection()

> **clearTextSelection**(): `void`

Clears any browser text selection within the grid.

#### Returns

`void`

***

### columnsResized()

> **columnsResized**(`invalidate?`): `void`

Notifies the grid that column sizes have changed externally.

#### Parameters

##### invalidate?

`boolean`

Whether to invalidate and re-render visible rows (default `true` behaviour).

#### Returns

`void`

***

### commitCurrentEdit()

> **commitCurrentEdit**(`opt?`): `boolean`

Commits the current edit, running validation.

#### Parameters

##### opt?

Options; set `{ forceValueChange: true }` to force `onCellChange` even when the value did not appear to change.

###### forceValueChange?

`boolean`

#### Returns

`boolean`

`true` if committed (or no edit was active), `false` if validation failed.

***

### destroy()

> **destroy**(): `void`

Destroys the grid, removing DOM and event listeners.

#### Returns

`void`

***

### editActiveCell()

> **editActiveCell**(`editor?`): `void`

Activates the editor on the currently active cell.

#### Parameters

##### editor?

[`EditorClass`](EditorClass.md)

Optional editor class override; defaults to the column's editor.

#### Returns

`void`

***

### flashCell()

> **flashCell**(`row`, `cell`, `speed?`): `void`

Flashes a cell briefly for visual feedback (e.g. successful update).

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

##### speed?

`number`

Flash duration in milliseconds; defaults to grid's configured speed.

#### Returns

`void`

***

### focus()

> **focus**(): `void`

Focuses the grid's viewport so keyboard navigation works.

#### Returns

`void`

***

### getAbsoluteColumnMinWidth()

> **getAbsoluteColumnMinWidth**(): `number`

Returns the minimum allowed column width, considering absolute minima.

#### Returns

`number`

***

### getActiveCanvasNode()

> **getActiveCanvasNode**(`e?`): `HTMLElement`

Gets the scrollable canvas node that is active for the given event target.

#### Parameters

##### e?

Optional event target hint for viewport disambiguation.

###### target

`EventTarget`

#### Returns

`HTMLElement`

***

### getActiveCell()

> **getActiveCell**(): [`RowCell`](RowCell.md)

Returns the currently active cell, or `null` when no cell is active.

#### Returns

[`RowCell`](RowCell.md)

#### Inherited from

[`EditorHost`](EditorHost.md).[`getActiveCell`](EditorHost.md#getactivecell)

***

### getActiveCellNode()

> **getActiveCellNode**(): `HTMLElement`

Gets the DOM node for the currently active cell, if any.

#### Returns

`HTMLElement`

***

### getActiveViewportNode()

> **getActiveViewportNode**(`e?`): `HTMLElement`

Gets the viewport node that is active for the given event target.

#### Parameters

##### e?

Optional event target hint for viewport disambiguation.

###### target

`EventTarget`

#### Returns

`HTMLElement`

***

### getAllColumns()

> **getAllColumns**(): [`Column`](Column.md)\<`TItem`\>[]

Returns all columns in the grid, including hidden ones; order may differ from visible columns due to pinning/reordering.

#### Returns

[`Column`](Column.md)\<`TItem`\>[]

***

### getCanvases()

> **getCanvases**(): `any`

Returns the grid's canvas elements (one per viewport when frozen rows/cols are used).

#### Returns

`any`

***

### getCanvasNode()

> **getCanvasNode**(`row?`, `cell?`): `HTMLElement`

Gets the canvas element for the given row/cell viewport.

#### Parameters

##### row?

`number`

Optional row hint for viewport selection.

##### cell?

`number`

Optional cell hint for viewport selection.

#### Returns

`HTMLElement`

***

### getCellCssStyles()

> **getCellCssStyles**(`key`): [`CellStylesHash`](../type-aliases/CellStylesHash.md)

Gets the cell CSS styles hash associated with the given key.

#### Parameters

##### key

`string`

Style bucket name.

#### Returns

[`CellStylesHash`](../type-aliases/CellStylesHash.md)

Hash of `row -> columnId -> cssClass`.

***

### getCellEditor()

> **getCellEditor**(): [`Editor`](Editor.md)

Returns the currently active editor instance, if any.

#### Returns

[`Editor`](Editor.md)

***

### getCellFromEvent()

> **getCellFromEvent**(`e`): `object`

Resolves a row/cell coordinate from a mouse or keyboard event.

#### Parameters

##### e

`any`

Native event with target coordinates.

#### Returns

`object`

Row/cell indexes.

##### cell

> **cell**: `number`

##### row

> **row**: `number`

***

### getCellFromNode()

> **getCellFromNode**(`cellNode`): `number`

Resolves the cell/column index from a cell DOM node.

#### Parameters

##### cellNode

`Element`

Cell element.

#### Returns

`number`

***

### getCellFromPoint()

> **getCellFromPoint**(`x`, `y`): `object`

Resolves a row/cell from pixel coordinates relative to the canvas.

#### Parameters

##### x

`number`

Horizontal pixel offset.

##### y

`number`

Vertical pixel offset.

#### Returns

`object`

Row/cell indexes.

##### cell

> **cell**: `number`

##### row

> **row**: `number`

***

### getCellNode()

> **getCellNode**(`row`, `cell`): `HTMLElement`

Gets the DOM node for a specific cell.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

#### Returns

`HTMLElement`

Cell element, or `null` when not rendered.

***

### getCellNodeBox()

> **getCellNodeBox**(`row`, `cell`): `object`

Gets the bounding rectangle for a specific cell.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

#### Returns

`object`

Box with `top`, `right`, `bottom`, `left` in pixels.

##### bottom

> **bottom**: `number`

##### left

> **left**: `number`

##### right

> **right**: `number`

##### top

> **top**: `number`

***

### getColspan()

> **getColspan**(`row`, `cell`): `number`

Gets the column span for the cell at the given row/col, taking `colspan` metadata into account.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

#### Returns

`number`

Number of columns spanned (at least `1`).

***

### getColumnById()

> **getColumnById**(`id`): [`Column`](Column.md)\<`TItem`\>

Gets a column by its id; may return hidden columns.

#### Parameters

##### id

`string`

Column id.

#### Returns

[`Column`](Column.md)\<`TItem`\>

Matching column definition or `undefined`.

***

### getColumnFromNode()

> **getColumnFromNode**(`cellNode`): [`Column`](Column.md)\<`TItem`\>

Resolves the column definition from a cell DOM node.

#### Parameters

##### cellNode

`Element`

Cell element.

#### Returns

[`Column`](Column.md)\<`TItem`\>

Corresponding column definition.

***

### getColumnIndex()

> **getColumnIndex**(`id`, `opt?`): `number`

Gets the index of a column by its id.

#### Parameters

##### id

`string`

Column id.

##### opt?

When `opt.inAll` is `true`, searches all columns; otherwise only visible columns.

###### inAll?

`boolean`

#### Returns

`number`

Column index or `-1` when not found.

***

### getColumns()

> **getColumns**(): [`Column`](Column.md)\<`TItem`\>[]

Returns only the visible columns in display order.

#### Returns

[`Column`](Column.md)\<`TItem`\>[]

***

### getContainerNode()

> **getContainerNode**(): `HTMLElement`

Returns the root container element of the grid.

#### Returns

`HTMLElement`

***

### getData()

> **getData**(): `any`

Returns the data source / `DataView` attached to the grid.

#### Returns

`any`

***

### getDataItem()

> **getDataItem**(`row`): `TItem`

Returns the data item at the given view row.

#### Parameters

##### row

`number`

View row index.

#### Returns

`TItem`

Data item for that row (or `Group`/`GroupTotals` for group rows).

***

### getDataItemValueForColumn()

> **getDataItemValueForColumn**(`item`, `columnDef`): `any`

Extracts the raw cell value for a given column and item.

#### Parameters

##### item

`TItem`

Row data item.

##### columnDef

[`Column`](Column.md)\<`TItem`\>

Column definition.

#### Returns

`any`

Cell value.

***

### getDataLength()

> **getDataLength**(): `number`

Returns the number of rows in the grid's data source/view.

#### Returns

`number`

***

### getDisplayedScrollbarDimensions()

> **getDisplayedScrollbarDimensions**(): `object`

Returns the currently displayed scrollbar dimensions (accounts for auto-hiding etc.).

#### Returns

`object`

##### height

> **height**: `number`

##### width

> **width**: `number`

***

### getEditController()

> **getEditController**(): [`EditController`](EditController.md)

Returns the edit controller that manages the active editor lock.

#### Returns

[`EditController`](EditController.md)

***

### getEditorFactory()

> **getEditorFactory**(): [`EditorFactory`](EditorFactory.md)

Resolves the editor factory for a given column/row.

#### Returns

[`EditorFactory`](EditorFactory.md)

#### Inherited from

[`EditorHost`](EditorHost.md).[`getEditorFactory`](EditorHost.md#geteditorfactory)

***

### getEditorLock()

> **getEditorLock**(): [`EditorLock`](../classes/EditorLock.md)

Returns the `EditorLock` instance controlling concurrent edits.

#### Returns

[`EditorLock`](../classes/EditorLock.md)

***

### getFooterRow()

> **getFooterRow**(): `HTMLElement`

Returns the footer row container element.

#### Returns

`HTMLElement`

***

### getFooterRowColumn()

> **getFooterRowColumn**(`columnIdOrIdx`): `HTMLElement`

Returns the footer row cell element for the given column.

#### Parameters

##### columnIdOrIdx

Column id or visible index.

`string` | `number`

#### Returns

`HTMLElement`

***

### getFormatter()

> **getFormatter**(`row`, `column`): [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Resolves the formatter to use for a body cell, considering column, row metadata and factory.

#### Parameters

##### row

`number`

Row index.

##### column

[`Column`](Column.md)\<`TItem`\>

Column definition.

#### Returns

[`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Formatter function for that cell.

***

### getFormatterContext()

> **getFormatterContext**(`row`, `cell`): [`FormatterContext`](FormatterContext.md)

Creates a formatter context for a body cell.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

#### Returns

[`FormatterContext`](FormatterContext.md)

Populated [FormatterContext](FormatterContext.md).

***

### getGridPosition()

> **getGridPosition**(): [`Position`](Position.md)

Returns the grid container's bounding position (as used for editor placement).

#### Returns

[`Position`](Position.md)

***

### getGroupingPanel()

> **getGroupingPanel**(): `HTMLElement`

Returns the grouping panel container, if enabled.

#### Returns

`HTMLElement`

***

### getHeader()

> **getHeader**(): `HTMLElement`

Returns the header row container element.

#### Returns

`HTMLElement`

***

### getHeaderColumn()

> **getHeaderColumn**(`columnIdOrIdx`): `HTMLElement`

Returns the header cell element for the given column.

#### Parameters

##### columnIdOrIdx

Column id or visible index.

`string` | `number`

#### Returns

`HTMLElement`

***

### getHeaderRow()

> **getHeaderRow**(): `HTMLElement`

Returns the header-row (filter row) container element.

#### Returns

`HTMLElement`

***

### getHeaderRowColumn()

> **getHeaderRowColumn**(`columnIdOrIdx`): `HTMLElement`

Returns the header-row cell element for the given column.

#### Parameters

##### columnIdOrIdx

Column id or visible index.

`string` | `number`

#### Returns

`HTMLElement`

***

### getLayoutInfo()

> **getLayoutInfo**(): [`GridLayoutInfo`](../type-aliases/GridLayoutInfo.md)

Returns summarized layout/pinning information for the current grid configuration.

#### Returns

[`GridLayoutInfo`](../type-aliases/GridLayoutInfo.md)

***

### getOptions()

> **getOptions**(): [`GridOptions`](GridOptions.md)\<`TItem`\>

Returns the current grid options.

#### Returns

[`GridOptions`](GridOptions.md)\<`TItem`\>

***

### getPluginByName()

> **getPluginByName**(`name`): [`GridPlugin`](GridPlugin.md)

Retrieves a plugin by its [GridPlugin.pluginName](GridPlugin.md#pluginname).

#### Parameters

##### name

`string`

Plugin name to look up.

#### Returns

[`GridPlugin`](GridPlugin.md)

The plugin instance, or `null`/`undefined` when not found.

#### Inherited from

[`GridPluginHost`](GridPluginHost.md).[`getPluginByName`](GridPluginHost.md#getpluginbyname)

***

### getPreHeaderPanel()

> **getPreHeaderPanel**(): `HTMLElement`

Returns the pre-header panel element (grouping panel alternative).

#### Returns

`HTMLElement`

***

### getRenderedRange()

> **getRenderedRange**(`viewportTop?`, `viewportLeft?`): [`ViewRange`](ViewRange.md)

Returns the currently rendered view range as managed by the render loop.

#### Parameters

##### viewportTop?

`number`

Optional scroll top override.

##### viewportLeft?

`number`

Optional scroll left override.

#### Returns

[`ViewRange`](ViewRange.md)

***

### getRowFromNode()

> **getRowFromNode**(`rowNode`): `number`

Resolves the view row index from a row DOM node.

#### Parameters

##### rowNode

`Element`

Row element.

#### Returns

`number`

***

### getRowTop()

> **getRowTop**(`row`): `number`

Returns the top of a row in pixels, where the grid places it in its canvas, which is not the row times the row height
when the grid has frozen rows, or is taller than a browser lets an element be and shows a part of its rows at a time.

#### Parameters

##### row

`number`

The index of the row.

#### Returns

`number`

***

### getScrollBarDimensions()

> **getScrollBarDimensions**(): `object`

Returns the native scrollbar width/height for the grid, measured from the layout.

#### Returns

`object`

##### height

> **height**: `number`

##### width

> **width**: `number`

***

### getSelectedRows()

> **getSelectedRows**(): `number`[]

Returns the currently selected row indices.

#### Returns

`number`[]

***

### getSelectionModel()

> **getSelectionModel**(): [`SelectionModel`](SelectionModel.md)

Returns the active selection model plugin, if any.

#### Returns

[`SelectionModel`](SelectionModel.md)

***

### getSortColumns()

> **getSortColumns**(): [`ColumnSort`](ColumnSort.md)[]

Returns the active sort column descriptors.

#### Returns

[`ColumnSort`](ColumnSort.md)[]

***

### getTopPanel()

> **getTopPanel**(): `HTMLElement`

Returns the top panel container element.

#### Returns

`HTMLElement`

***

### getTotalsFormatter()

> **getTotalsFormatter**(`column`): [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Resolves the group-totals formatter for a column.

#### Parameters

##### column

[`Column`](Column.md)\<`TItem`\>

Column to resolve a totals formatter for.

#### Returns

[`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Formatter for that column's totals row.

***

### getUID()

> **getUID**(): `string`

Returns the unique identifier assigned to this grid instance.

#### Returns

`string`

***

### getViewport()

> **getViewport**(`viewportTop?`, `viewportLeft?`): [`ViewRange`](ViewRange.md)

Gets the viewport range for the active viewports.

#### Parameters

##### viewportTop?

`number`

Optional scroll top override.

##### viewportLeft?

`number`

Optional scroll left override.

#### Returns

[`ViewRange`](ViewRange.md)

***

### getViewportNode()

> **getViewportNode**(`row?`, `cell?`): `HTMLElement`

Gets the viewport container node for the given row/cell.

#### Parameters

##### row?

`number`

Optional row hint for viewport selection.

##### cell?

`number`

Optional cell hint for viewport selection.

#### Returns

`HTMLElement`

***

### getVisibleRange()

> **getVisibleRange**(`viewportTop?`, `viewportLeft?`): [`ViewRange`](ViewRange.md)

Gets the visible (fully within viewport) row/cell range.

#### Parameters

##### viewportTop?

`number`

Optional scroll top override.

##### viewportLeft?

`number`

Optional scroll left override.

#### Returns

[`ViewRange`](ViewRange.md)

***

### gotoCell()

> **gotoCell**(`row`, `cell`, `forceEdit?`): `void`

Scrolls to and optionally edits the given cell.

#### Parameters

##### row

`number`

Row index to go to.

##### cell

`number`

Cell/column index to go to.

##### forceEdit?

`boolean`

Whether to immediately enter edit mode.

#### Returns

`void`

***

### init()

> **init**(): `void`

Initializes the grid DOM, binds events and performs the first render.
Called automatically on construction unless `explicitInitialization` is set.

#### Returns

`void`

***

### invalidate()

> **invalidate**(): `void`

Invalidates the entire grid, requiring a full re-render on the next frame.

#### Returns

`void`

***

### invalidateAllRows()

> **invalidateAllRows**(): `void`

Invalidates all rows, forcing them to be re-rendered.

#### Returns

`void`

***

### invalidateColumns()

> **invalidateColumns**(): `void`

Invalidates header/column chrome after column properties change without a full `setColumns()` call
(e.g. width, name, `visible` etc.). Forces header/footer re-rendering.

#### Returns

`void`

***

### invalidateRow()

> **invalidateRow**(`row`): `void`

Invalidates a single row so it is re-rendered on the next frame.

#### Parameters

##### row

`number`

View row index to invalidate.

#### Returns

`void`

***

### invalidateRows()

> **invalidateRows**(`rows`): `void`

Invalidates multiple rows so they are re-rendered on the next frame.

#### Parameters

##### rows

`number`[]

View row indices to invalidate.

#### Returns

`void`

***

### isCellEditable()

> **isCellEditable**(`row`, `cell`): `boolean`

Whether a cell can be edited now: the grid is `editable`, and there is an editor for the cell, which the editor factory may
only give for some rows. A handler of `onBeforeEditCell` can still cancel it. A formatter can use it to look different in a
cell that can't be edited.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Visible column index.

#### Returns

`boolean`

***

### navigate()

> **navigate**(`dir`): `boolean`

Navigate the active cell in the specified direction.

#### Parameters

##### dir

[`CellNavigationDirection`](../type-aliases/CellNavigationDirection.md)

Navigation direction.

#### Returns

`boolean`

Whether navigation resulted in a change of the active cell.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigate`](CellNavigation.md#navigate)

***

### navigateBottom()

> **navigateBottom**(): `void`

Moves the active cell to the last row of the data set.

#### Returns

`void`

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateBottom`](CellNavigation.md#navigatebottom)

***

### navigateDown()

> **navigateDown**(): `boolean`

Moves the active cell one row down.

#### Returns

`boolean`

`true` if the active cell changed, `false` if already at the bottom or blocked.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateDown`](CellNavigation.md#navigatedown)

***

### navigateLeft()

> **navigateLeft**(): `boolean`

Moves the active cell one column to the left.

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateLeft`](CellNavigation.md#navigateleft)

***

### navigateNext()

> **navigateNext**(): `boolean`

Moves the active cell to the next focusable cell (row-major order, wrapping rows).

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateNext`](CellNavigation.md#navigatenext)

***

### navigatePageDown()

> **navigatePageDown**(): `void`

Scrolls one page down and moves the active cell accordingly.

#### Returns

`void`

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigatePageDown`](CellNavigation.md#navigatepagedown)

***

### navigatePageUp()

> **navigatePageUp**(): `void`

Scrolls one page up and moves the active cell accordingly.

#### Returns

`void`

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigatePageUp`](CellNavigation.md#navigatepageup)

***

### navigatePrev()

> **navigatePrev**(): `boolean`

Moves the active cell to the previous focusable cell (reverse row-major order).

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigatePrev`](CellNavigation.md#navigateprev)

***

### navigateRight()

> **navigateRight**(): `boolean`

Moves the active cell one column to the right.

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateRight`](CellNavigation.md#navigateright)

***

### navigateRowEnd()

> **navigateRowEnd**(): `boolean`

Moves the active cell to the last cell of the current row.

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateRowEnd`](CellNavigation.md#navigaterowend)

***

### navigateRowStart()

> **navigateRowStart**(): `boolean`

Moves the active cell to the first cell of the current row.

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateRowStart`](CellNavigation.md#navigaterowstart)

***

### navigateTop()

> **navigateTop**(): `void`

Moves the active cell to the first row of the data set.

#### Returns

`void`

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateTop`](CellNavigation.md#navigatetop)

***

### navigateToRow()

> **navigateToRow**(`row`): `boolean`

Moves the active cell to the specified row, keeping the current column if possible.

#### Parameters

##### row

`number`

Zero-based row index to navigate to.

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateToRow`](CellNavigation.md#navigatetorow)

***

### navigateUp()

> **navigateUp**(): `boolean`

Moves the active cell one row up.

#### Returns

`boolean`

`true` if the active cell changed.

#### Inherited from

[`CellNavigation`](CellNavigation.md).[`navigateUp`](CellNavigation.md#navigateup)

***

### registerPlugin()

> **registerPlugin**(`plugin`): `void`

Registers a plugin and calls its [GridPlugin.init](GridPlugin.md#init).

#### Parameters

##### plugin

[`GridPlugin`](GridPlugin.md)

Plugin to register.

#### Returns

`void`

#### Inherited from

[`GridPluginHost`](GridPluginHost.md).[`registerPlugin`](GridPluginHost.md#registerplugin)

***

### removeCellCssStyles()

> **removeCellCssStyles**(`key`): `void`

Removes all cell CSS styles associated with the given key.

#### Parameters

##### key

`string`

Style bucket name.

#### Returns

`void`

***

### reorderColumns()

> **reorderColumns**(`columnIds`, `opt?`): `void`

Reorders columns based on their ids and optionally updates visibility.

#### Parameters

##### columnIds

`string`[]

Ordered list of column ids to become the new visible order.

##### opt?

When `opt.notify` is `false`, suppresses `onColumnsReordered`; when `opt.setVisible` is provided, visible columns are set to that list.

###### notify?

`boolean`

###### setVisible?

`string`[]

#### Returns

`void`

***

### resetActiveCell()

> **resetActiveCell**(): `void`

Clears the active cell without scrolling.

#### Returns

`void`

***

### scrollActiveCellIntoView()

> **scrollActiveCellIntoView**(): `void`

Scrolls the viewport so the active cell is visible.

#### Returns

`void`

***

### scrollCellIntoView()

> **scrollCellIntoView**(`row`, `cell`, `doPaging?`): `void`

Scrolls a specific cell into view.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

##### doPaging?

`boolean`

Whether to page the view when the row is far outside the viewport.

#### Returns

`void`

***

### scrollColumnIntoView()

> **scrollColumnIntoView**(`cell`): `void`

Scrolls a column into view without changing the active row.

#### Parameters

##### cell

`number`

Visible column index to bring into view.

#### Returns

`void`

***

### scrollRowIntoView()

> **scrollRowIntoView**(`row`, `doPaging?`): `void`

Scrolls a row into view.

#### Parameters

##### row

`number`

Row index.

##### doPaging?

`boolean`

Whether to page the view when the row is far outside the viewport.

#### Returns

`void`

***

### scrollRowToTop()

> **scrollRowToTop**(`row`): `void`

Scrolls so that the given row is at the top of the viewport.

#### Parameters

##### row

`number`

Row index to position at the top.

#### Returns

`void`

***

### setActiveCell()

> **setActiveCell**(`row`, `cell`): `void`

Sets the active cell, committing or cancelling any pending edit as needed.

#### Parameters

##### row

`number`

Row index to activate.

##### cell

`number`

Cell/column index to activate.

#### Returns

`void`

***

### setActiveRow()

> **setActiveRow**(`row`, `cell`, `suppressScrollIntoView?`): `void`

Sets the active row, optionally suppressing the automatic scroll into view.

#### Parameters

##### row

`number`

Row index to become active.

##### cell

`number`

Cell/column index to become active.

##### suppressScrollIntoView?

`boolean`

When `true`, the grid does not scroll to show the cell.

#### Returns

`void`

***

### setCellCssStyles()

> **setCellCssStyles**(`key`, `hash`): `void`

Sets per-cell CSS styles under the given key, replacing any previous styles for that key.

#### Parameters

##### key

`string`

Bucket name.

##### hash

[`CellStylesHash`](../type-aliases/CellStylesHash.md)

Map of `row -> columnId -> cssClass`.

#### Returns

`void`

***

### setColumnHeaderVisibility()

> **setColumnHeaderVisibility**(`visible`): `void`

Shows or hides the column header row.

#### Parameters

##### visible

`boolean`

`true` to show, `false` to hide.

#### Returns

`void`

***

### setColumns()

> **setColumns**(`columns`): `void`

Replaces the column set and re-renders headers/rows.

#### Parameters

##### columns

[`Column`](Column.md)\<`TItem`\>[]

New ordered list of column definitions.

#### Returns

`void`

***

### setData()

> **setData**(`newData`, `scrollToTop?`): `void`

Replaces the data source and refreshes the view.

#### Parameters

##### newData

`any`

New data array or `DataView`-like object.

##### scrollToTop?

`boolean`

Whether to scroll to the top after the replacement.

#### Returns

`void`

***

### setFooterRowVisibility()

> **setFooterRowVisibility**(`visible`): `void`

Shows or hides the footer row.

#### Parameters

##### visible

`boolean`

`true` to show, `false` to hide.

#### Returns

`void`

***

### setGroupingPanelVisibility()

> **setGroupingPanelVisibility**(`visible`): `void`

Shows or hides the grouping panel.

#### Parameters

##### visible

`boolean`

`true` to show, `false` to hide.

#### Returns

`void`

***

### setHeaderRowVisibility()

> **setHeaderRowVisibility**(`visible`): `void`

Shows or hides the header row (filter row).

#### Parameters

##### visible

`boolean`

`true` to show, `false` to hide.

#### Returns

`void`

***

### setOptions()

> **setOptions**(`args`, `suppressRender?`, `suppressColumnSet?`, `suppressSetOverflow?`): `void`

Merges the given options into the current options and optionally re-renders.

#### Parameters

##### args

[`GridOptions`](GridOptions.md)\<`TItem`\>

Options to merge.

##### suppressRender?

`boolean`

When `true`, no render is triggered.

##### suppressColumnSet?

`boolean`

When `true`, columns are not re-set from `args.columns`.

##### suppressSetOverflow?

`boolean`

When `true`, the canvas overflow recalculation is skipped.

#### Returns

`void`

***

### setPreHeaderPanelVisibility()

> **setPreHeaderPanelVisibility**(`visible`): `void`

Shows or hides the pre-header panel (deprecated grouping-panel variant).

#### Parameters

##### visible

`boolean`

`true` to show, `false` to hide.

#### Returns

`void`

***

### setSelectedRows()

> **setSelectedRows**(`rows`): `void`

Selects the given rows (used by legacy row-selection integration).

#### Parameters

##### rows

`number`[]

Row indices to select.

#### Returns

`void`

***

### setSelectionModel()

> **setSelectionModel**(`model`): `void`

Attaches a selection-model plugin.

#### Parameters

##### model

[`SelectionModel`](SelectionModel.md)

Selection model to activate.

#### Returns

`void`

***

### setSortColumn()

> **setSortColumn**(`columnId`, `ascending`): `void`

Sets single-column sort state.

#### Parameters

##### columnId

`string`

Column id to sort by.

##### ascending

`boolean`

`true` for ascending, `false` for descending.

#### Returns

`void`

***

### setSortColumns()

> **setSortColumns**(`cols`): `void`

Sets multi-column sort state.

#### Parameters

##### cols

[`ColumnSort`](ColumnSort.md)[]

Array of sort descriptors.

#### Returns

`void`

***

### setTopPanelVisibility()

> **setTopPanelVisibility**(`visible`): `void`

Shows or hides the top panel.

#### Parameters

##### visible

`boolean`

`true` to show, `false` to hide.

#### Returns

`void`

***

### setVisibleColumns()

> **setVisibleColumns**(`columnIds`, `opt?`): `void`

Sets the visible columns by id and optionally reorders them.

#### Parameters

##### columnIds

`string`[]

Ids of columns to make visible, in desired order.

##### opt?

When `opt.reorder` is `false`, current order is preserved; when `opt.notify` is `false`, `onColumnsReordered` is suppressed.

###### notify?

`boolean`

###### reorder?

`boolean`

#### Returns

`void`

***

### unregisterPlugin()

> **unregisterPlugin**(`plugin`): `void`

Unregisters a plugin, calling [GridPlugin.destroy](GridPlugin.md#destroy) if defined.

#### Parameters

##### plugin

[`GridPlugin`](GridPlugin.md)

Plugin to remove.

#### Returns

`void`

#### Inherited from

[`GridPluginHost`](GridPluginHost.md).[`unregisterPlugin`](GridPluginHost.md#unregisterplugin)

***

### updateCell()

> **updateCell**(`row`, `cell`): `void`

Invalidates and re-renders a single cell.

#### Parameters

##### row

`number`

Row index.

##### cell

`number`

Cell/column index.

#### Returns

`void`

***

### updateColumnHeader()

> **updateColumnHeader**(`columnId`, `title?`, `toolTip?`): `void`

Updates a header cell's title/tooltip in place without a full column reset.

#### Parameters

##### columnId

`string`

Column id whose header should be updated.

##### title?

New title text or header formatter.

`string` | [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`any`\>

##### toolTip?

`string`

New tooltip text.

#### Returns

`void`

***

### updatePagingStatusFromView()

> **updatePagingStatusFromView**(`pagingInfo`): `void`

Updates the grid's paging UI from a view/page change.

#### Parameters

##### pagingInfo

Paging descriptor with `pageSize`, `pageNum` and `totalPages`.

###### pageNum

`number`

###### pageSize

`number`

###### totalPages

`number`

#### Returns

`void`

***

### updateRow()

> **updateRow**(`row`): `void`

Invalidates and re-renders an entire row.

#### Parameters

##### row

`number`

View row index to update.

#### Returns

`void`

***

### updateRowCount()

> **updateRowCount**(): `void`

Recalculates row count after the data view changes and re-renders as needed.

#### Returns

`void`
