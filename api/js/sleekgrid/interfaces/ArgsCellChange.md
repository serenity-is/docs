[@serenity-is/sleekgrid](../README.md) / ArgsCellChange

# Interface: ArgsCellChange

Defined in: [src/core/eventargs.ts:115](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L115)

Payload for cell-change events where the row item is known.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Extended by

- [`ArgsCellEdit`](ArgsCellEdit.md)

## Properties

### cell

> **cell**: `number`

Defined in: [src/core/eventargs.ts:111](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L111)

Cell/column index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`cell`](ArgsCell.md#cell)

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Defined in: [src/core/eventargs.ts:7](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L7)

Grid instance that emitted the event.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`grid`](ArgsCell.md#grid)

***

### item

> **item**: `any`

Defined in: [src/core/eventargs.ts:117](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L117)

Data item at `row`.

***

### row

> **row**: `number`

Defined in: [src/core/eventargs.ts:109](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L109)

Row index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`row`](ArgsCell.md#row)
