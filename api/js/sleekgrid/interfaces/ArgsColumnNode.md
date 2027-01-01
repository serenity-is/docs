[@serenity-is/sleekgrid](../README.md) / ArgsColumnNode

# Interface: ArgsColumnNode

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for events that reference both a column and its DOM node.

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

### node

> **node**: `HTMLElement`

Header/footer cell node for the column.
