[@serenity-is/sleekgrid](../README.md) / RowSelectionModel

# Class: RowSelectionModel

Defined in: [src/plugins/rowselectionmodel.ts:40](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L40)

Selection model that treats selection as whole rows (full-width ranges).
Supports ActiveCell-driven selection, Shift+Up/Down range extension and
Ctrl/Meta/Shift-click row toggling. Implements [SelectionModel](../interfaces/SelectionModel.md).

## Implements

- [`GridPlugin`](../interfaces/GridPlugin.md)
- [`SelectionModel`](../interfaces/SelectionModel.md)

## Constructors

### Constructor

> **new RowSelectionModel**(`options?`): `RowSelectionModel`

Defined in: [src/plugins/rowselectionmodel.ts:61](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L61)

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

Defined in: [src/plugins/rowselectionmodel.ts:55](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L55)

Emits when selected ranges change; used by the grid to update UI state.

#### Implementation of

[`SelectionModel`](../interfaces/SelectionModel.md).[`onSelectedRangesChanged`](../interfaces/SelectionModel.md#onselectedrangeschanged)

***

### defaults

> `readonly` `static` **defaults**: [`RowSelectionModelOptions`](../interfaces/RowSelectionModelOptions.md)

Defined in: [src/plugins/rowselectionmodel.ts:66](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L66)

Default option values.

## Methods

### destroy()

> **destroy**(): `void`

Defined in: [src/plugins/rowselectionmodel.ts:84](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L84)

Unsubscribes handlers installed by [RowSelectionModel.init](#init).

#### Returns

`void`

#### Implementation of

[`SelectionModel`](../interfaces/SelectionModel.md).[`destroy`](../interfaces/SelectionModel.md#destroy)

***

### getSelectedRanges()

> **getSelectedRanges**(): [`CellRange`](CellRange.md)[]

Defined in: [src/plugins/rowselectionmodel.ts:141](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L141)

Returns the current selection as full-width [CellRange](CellRange.md) objects.

#### Returns

[`CellRange`](CellRange.md)[]

Current selected ranges.

***

### getSelectedRows()

> **getSelectedRows**(): `number`[]

Defined in: [src/plugins/rowselectionmodel.ts:112](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L112)

Returns selected view row indices derived from the internal ranges.

#### Returns

`number`[]

Array of selected row indices.

***

### init()

> **init**(`grid`): `void`

Defined in: [src/plugins/rowselectionmodel.ts:74](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L74)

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

Defined in: [src/plugins/rowselectionmodel.ts:129](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L129)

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

Defined in: [src/plugins/rowselectionmodel.ts:120](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/rowselectionmodel.ts#L120)

Sets selection from a list of row indices.

#### Parameters

##### rows

`number`[]

Row indices to select.

#### Returns

`void`
