[@serenity-is/sleekgrid](../README.md) / SelectionModel

# Interface: SelectionModel

Defined in: [src/core/selection-model.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/selection-model.ts)

Contract for a grid selection model (e.g. `CellSelectionModel`, `RowSelectionModel`).
Implements [GridPlugin](GridPlugin.md) so it can be registered via `grid.setSelectionModel()`.

## Extends

- [`GridPlugin`](GridPlugin.md)

## Properties

### onSelectedRangesChanged

> **onSelectedRangesChanged**: [`EventEmitter`](../classes/EventEmitter.md)\<[`CellRange`](../classes/CellRange.md)[]\>

Emits when the selected ranges change; payload is the new `CellRange[]`.

## Methods

### refreshSelections()?

> `optional` **refreshSelections**(): `void`

Optional hook invoked when the grid re-renders rows; selection models can
re-apply visual selection state here.

#### Returns

`void`

***

### setSelectedRanges()

> **setSelectedRanges**(`ranges`): `void`

Sets the current selection to the given cell ranges.

#### Parameters

##### ranges

[`CellRange`](../classes/CellRange.md)[]

New selected ranges; implementations should normalize/clamp them.

#### Returns

`void`

## Inherited Members

From [`GridPlugin`](GridPlugin.md): [`destroy`](GridPlugin.md#destroy), [`init`](GridPlugin.md#init), [`pluginName`](GridPlugin.md#pluginname)
