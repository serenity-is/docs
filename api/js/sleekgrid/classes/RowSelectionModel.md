[@serenity-is/sleekgrid](../README.md) / RowSelectionModel

# Class: RowSelectionModel

Defined in: [src/plugins/rowselectionmodel.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts)

Selection model that treats selection as whole rows (full-width ranges).
Supports ActiveCell-driven selection, Shift+Up/Down range extension and
Ctrl/Meta/Shift-click row toggling. Implements [SelectionModel](../interfaces/SelectionModel.md).

## Implements

- [`GridPlugin`](../interfaces/GridPlugin.md)
- [`SelectionModel`](../interfaces/SelectionModel.md)

## Constructors

### Constructor

> **new RowSelectionModel**(`options?`): `RowSelectionModel`

Creates the selection model.

#### Parameters

##### options?

[`RowSelectionModelOptions`](../interfaces/RowSelectionModelOptions.md)

Partial options merged with [RowSelectionModel.defaults](#defaults).

#### Returns

`RowSelectionModel`

## Properties

### onSelectedRangesChanged

> **onSelectedRangesChanged**: [`EventEmitter`](EventEmitter.md)\<[`CellRange`](CellRange.md)[]\>

Emits when selected ranges change; used by the grid to update UI state.

#### Implementation of

[`SelectionModel`](../interfaces/SelectionModel.md).[`onSelectedRangesChanged`](../interfaces/SelectionModel.md#onselectedrangeschanged)

***

### defaults

> `readonly` `static` **defaults**: [`RowSelectionModelOptions`](../interfaces/RowSelectionModelOptions.md)

Default option values.

## Methods

### destroy()

> **destroy**(): `void`

Unsubscribes handlers installed by [RowSelectionModel.init](#init).

#### Returns

`void`

#### Implementation of

[`SelectionModel`](../interfaces/SelectionModel.md).[`destroy`](../interfaces/SelectionModel.md#destroy)

***

### getSelectedRanges()

> **getSelectedRanges**(): [`CellRange`](CellRange.md)[]

Returns the current selection as full-width [CellRange](CellRange.md) objects.

#### Returns

[`CellRange`](CellRange.md)[]

Current selected ranges.

***

### getSelectedRows()

> **getSelectedRows**(): `number`[]

Returns selected view row indices derived from the internal ranges.

#### Returns

`number`[]

Array of selected row indices.

***

### init()

> **init**(`grid`): `void`

Attaches to `onActiveCellChanged`, `onKeyDown` and `onClick` on `grid`.

#### Parameters

##### grid

[`ISleekGrid`](../interfaces/ISleekGrid.md)

Host grid instance.

#### Returns

`void`

#### Implementation of

[`SelectionModel`](../interfaces/SelectionModel.md).[`init`](../interfaces/SelectionModel.md#init)

***

### setSelectedRanges()

> **setSelectedRanges**(`ranges`): `void`

Sets selection from explicit ranges (each range should span the full row width).

#### Parameters

##### ranges

[`CellRange`](CellRange.md)[]

Cell ranges representing row selection.

#### Returns

`void`

#### Implementation of

[`SelectionModel`](../interfaces/SelectionModel.md).[`setSelectedRanges`](../interfaces/SelectionModel.md#setselectedranges)

***

### setSelectedRows()

> **setSelectedRows**(`rows`): `void`

Sets selection from a list of row indices.

#### Parameters

##### rows

`number`[]

Row indices to select.

#### Returns

`void`
