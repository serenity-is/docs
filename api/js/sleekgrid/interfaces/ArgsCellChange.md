[@serenity-is/sleekgrid](../README.md) / ArgsCellChange

# Interface: ArgsCellChange

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for cell-change events where the row item is known.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Extended by

- [`ArgsCellEdit`](ArgsCellEdit.md)

## Properties

### cell

> **cell**: `number`

Cell/column index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`cell`](ArgsCell.md#cell)

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`grid`](ArgsCell.md#grid)

***

### item

> **item**: `any`

Data item at `row`.

***

### row

> **row**: `number`

Row index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`row`](ArgsCell.md#row)
