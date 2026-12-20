[@serenity-is/sleekgrid](../README.md) / ArgsSelectedRowsChange

# Interface: ArgsSelectedRowsChange

Defined in: [src/core/eventargs.ts:73](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L73)

Payload for `onSelectedRowsChanged`.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### caller

> **caller**: `any`

Defined in: [src/core/eventargs.ts:83](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L83)

Caller token provided by the code that triggered the selection change.

***

### changedSelectedRows

> **changedSelectedRows**: `number`[]

Defined in: [src/core/eventargs.ts:77](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L77)

Rows that became selected in this change.

***

### changedUnselectedRows

> **changedUnselectedRows**: `number`[]

Defined in: [src/core/eventargs.ts:79](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L79)

Rows that became unselected in this change.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Defined in: [src/core/eventargs.ts:7](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L7)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### previousSelectedRows

> **previousSelectedRows**: `number`[]

Defined in: [src/core/eventargs.ts:81](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L81)

Selected rows before the change.

***

### rows

> **rows**: `number`[]

Defined in: [src/core/eventargs.ts:75](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L75)

Currently selected row indices after the change.
