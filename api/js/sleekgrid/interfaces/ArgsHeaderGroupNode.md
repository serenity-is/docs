[@serenity-is/sleekgrid](../README.md) / ArgsHeaderGroupNode

# Interface: ArgsHeaderGroupNode

Defined in: [src/core/eventargs.ts:45](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L45)

Payload for the header cell of a group of columns.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### columns

> **columns**: [`Column`](Column.md)\<`any`\>[]

Defined in: [src/core/eventargs.ts:51](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L51)

The columns under the header.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Defined in: [src/core/eventargs.ts:7](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L7)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### group

> **group**: [`ColumnGroup`](ColumnGroup.md)

Defined in: [src/core/eventargs.ts:47](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L47)

The group.

***

### level

> **level**: `number`

Defined in: [src/core/eventargs.ts:49](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L49)

The level of the header, 0 for the top one.

***

### node

> **node**: `HTMLElement`

Defined in: [src/core/eventargs.ts:53](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L53)

The header cell of the group.
