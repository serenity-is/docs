[@serenity-is/sleekgrid](../README.md) / ArgsSelectedRowsChange

# Interface: ArgsSelectedRowsChange

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for `onSelectedRowsChanged`.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### caller

> **caller**: `any`

Caller token provided by the code that triggered the selection change.

***

### changedSelectedRows

> **changedSelectedRows**: `number`[]

Rows that became selected in this change.

***

### changedUnselectedRows

> **changedUnselectedRows**: `number`[]

Rows that became unselected in this change.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### previousSelectedRows

> **previousSelectedRows**: `number`[]

Selected rows before the change.

***

### rows

> **rows**: `number`[]

Currently selected row indices after the change.
