[@serenity-is/sleekgrid](../README.md) / ArgsHeaderGroupNode

# Interface: ArgsHeaderGroupNode

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for the header cell of a group of columns.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### columns

> **columns**: [`Column`](Column.md)\<`any`\>[]

The columns under the header.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### group

> **group**: [`ColumnGroup`](ColumnGroup.md)

The group.

***

### level

> **level**: `number`

The level of the header, 0 for the top one.

***

### node

> **node**: `HTMLElement`

The header cell of the group.
