[@serenity-is/sleekgrid](../README.md) / ArgsValidationError

# Interface: ArgsValidationError

Defined in: [src/core/eventargs.ts:135](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L135)

Payload for `onValidationError`.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Properties

### cell

> **cell**: `number`

Defined in: [src/core/eventargs.ts:107](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L107)

Cell/column index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`cell`](ArgsCell.md#cell)

***

### cellNode

> **cellNode**: `HTMLElement`

Defined in: [src/core/eventargs.ts:141](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L141)

DOM node of the failing cell.

***

### column

> **column**: [`Column`](Column.md)

Defined in: [src/core/eventargs.ts:139](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L139)

Column being validated.

***

### editor

> **editor**: [`Editor`](Editor.md)

Defined in: [src/core/eventargs.ts:137](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L137)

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

Defined in: [src/core/eventargs.ts:105](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L105)

Row index of the event cell.

#### Inherited from

[`ArgsCell`](ArgsCell.md).[`row`](ArgsCell.md#row)

***

### validationResults

> **validationResults**: [`ValidationResult`](ValidationResult.md)

Defined in: [src/core/eventargs.ts:143](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L143)

Validation result containing `valid` flag and message.
