[@serenity-is/sleekgrid](../README.md) / ArgsCell

# Interface: ArgsCell

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for events scoped to a specific cell.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Extended by

- [`ArgsCellChange`](ArgsCellChange.md)
- [`ArgsValidationError`](ArgsValidationError.md)

## Properties

### cell

> **cell**: `number`

Cell/column index of the event cell.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### row

> **row**: `number`

Row index of the event cell.
