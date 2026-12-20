[@serenity-is/sleekgrid](../README.md) / ArgsCellChange

# Interface: ArgsCellChange

Defined in: [src/core/eventargs.ts:111](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L111)

Payload for cell-change events where the row item is known.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Extended by

- [`ArgsCellEdit`](ArgsCellEdit.md)

## Properties

### cell

> **cell**: `number`

Defined in: [src/core/eventargs.ts:107](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L107)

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

Defined in: [src/core/eventargs.ts:113](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L113)

Data item at `row`.

***

### row

> **row**: `number`

Defined in: [src/core/eventargs.ts:105](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L105)

Row index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`row`](ArgsCell.md#row)
