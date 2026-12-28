[@serenity-is/sleekgrid](../README.md) / ArgsValidationError

# Interface: ArgsValidationError

Defined in: [src/core/eventargs.ts:139](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L139)

Payload for `onValidationError`.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Properties

### cell

> **cell**: `number`

Defined in: [src/core/eventargs.ts:111](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L111)

Cell/column index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`cell`](ArgsCell.md#cell)

***

### cellNode

> **cellNode**: `HTMLElement`

Defined in: [src/core/eventargs.ts:145](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L145)

DOM node of the failing cell.

***

### column

> **column**: [`Column`](Column.md)

Defined in: [src/core/eventargs.ts:143](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L143)

Column being validated.

***

### editor

> **editor**: [`Editor`](Editor.md)

Defined in: [src/core/eventargs.ts:141](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L141)

Editor that failed validation.

***

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Defined in: [src/core/eventargs.ts:7](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L7)

Grid instance that emitted the event.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`grid`](ArgsCell.md#grid)

***

### row

> **row**: `number`

Defined in: [src/core/eventargs.ts:109](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L109)

Row index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`row`](ArgsCell.md#row)

***

### validationResults

> **validationResults**: [`ValidationResult`](ValidationResult.md)

Defined in: [src/core/eventargs.ts:147](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L147)

Validation result containing `valid` flag and message.
