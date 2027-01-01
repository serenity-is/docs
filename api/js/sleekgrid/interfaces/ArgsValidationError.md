[@serenity-is/sleekgrid](../README.md) / ArgsValidationError

# Interface: ArgsValidationError

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for `onValidationError`.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Properties

### cell

> **cell**: `number`

Cell/column index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`cell`](ArgsCell.md#cell)

***

### cellNode

> **cellNode**: `HTMLElement`

DOM node of the failing cell.

***

### column

> **column**: [`Column`](Column.md)

Column being validated.

***

### editor

> **editor**: [`Editor`](Editor.md)

Editor that failed validation.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`grid`](ArgsCell.md#grid)

***

### row

> **row**: `number`

Row index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`row`](ArgsCell.md#row)

***

### validationResults

> **validationResults**: [`ValidationResult`](ValidationResult.md)

Validation result containing `valid` flag and message.
