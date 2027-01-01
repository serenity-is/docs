[@serenity-is/sleekgrid](../README.md) / ArgsColumn

# Interface: ArgsColumn

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for events associated with a specific column.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Extended by

- [`ArgsColumnNode`](ArgsColumnNode.md)
- [`ArgsAddNewRow`](ArgsAddNewRow.md)

## Properties

### column

> **column**: [`Column`](Column.md)

Column related to the event.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)
