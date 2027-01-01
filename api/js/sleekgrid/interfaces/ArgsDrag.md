[@serenity-is/sleekgrid](../README.md) / ArgsDrag

# Interface: ArgsDrag

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for drag lifecycle events (drag init/start/drag/end).

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### cancelled?

> `optional` **cancelled**: `boolean`

For `onDragEnd`, whether the drag ended without a drop, so there is only something to clean up.

***

### cell

> **cell**: `number`

Cell/column index where the drag originated.

***

### dragHandle?

> `optional` **dragHandle**: `HTMLElement`

Element that was pressed, while the target of the events is the one under the pointer now.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### helper

> **helper**: `HTMLElement`

Visual helper element following the pointer during the drag.

***

### item

> **item**: `any`

Data item at `row`.

***

### mode

> **mode**: `string`

Drag mode/category (e.g. `"cell"`, `"column"`).

***

### row

> **row**: `number`

Row index where the drag originated.
