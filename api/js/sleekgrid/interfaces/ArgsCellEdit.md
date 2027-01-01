[@serenity-is/sleekgrid](../README.md) / ArgsCellEdit

# Interface: ArgsCellEdit

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for cell-edit lifecycle events.

## Extends

- [`ArgsCellChange`](ArgsCellChange.md)

## Properties

### cell

> **cell**: `number`

Cell/column index of the event cell.

#### Inherited from

[`ArgsCellChange`](ArgsCellChange.md).[`cell`](ArgsCellChange.md#cell)

***

### column

> **column**: [`Column`](Column.md)

Column definition for `cell`.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsCellChange`](ArgsCellChange.md).[`grid`](ArgsCellChange.md#grid)

***

### item

> **item**: `any`

Data item at `row`.

#### Inherited from

[`ArgsCellChange`](ArgsCellChange.md).[`item`](ArgsCellChange.md#item)

***

### row

> **row**: `number`

Row index of the event cell.

#### Inherited from

[`ArgsCellChange`](ArgsCellChange.md).[`row`](ArgsCellChange.md#row)
