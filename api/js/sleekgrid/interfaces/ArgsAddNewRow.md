[@serenity-is/sleekgrid](../README.md) / ArgsAddNewRow

# Interface: ArgsAddNewRow

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for `onAddNewRow`.

## Extends

- [`ArgsColumn`](ArgsColumn.md)

## Properties

### column

> **column**: [`Column`](Column.md)

Column related to the event.

#### Inherited from

[`ArgsColumn`](ArgsColumn.md).[`column`](ArgsColumn.md#column)

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsColumn`](ArgsColumn.md).[`grid`](ArgsColumn.md#grid)

***

### item

> **item**: `any`

Provisional new data item being added.
