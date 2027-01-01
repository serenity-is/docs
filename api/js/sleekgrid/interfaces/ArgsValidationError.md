[@serenity-is/sleekgrid](../README.md) / ArgsValidationError

# Interface: ArgsValidationError

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for `onValidationError`.

## Extends

- [`ArgsCell`](ArgsCell.md)

## Properties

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

### validationResults

> **validationResults**: [`ValidationResult`](ValidationResult.md)

Validation result containing `valid` flag and message.

## Inherited Members

From [`ArgsCell`](ArgsCell.md): [`cell`](ArgsCell.md#cell), [`row`](ArgsCell.md#row)

From [`ArgsGrid`](ArgsGrid.md): [`grid`](ArgsGrid.md#grid)
