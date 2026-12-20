[@serenity-is/sleekgrid](../README.md) / ArgsSort

# Interface: ArgsSort

Defined in: [src/core/eventargs.ts:61](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L61)

Payload for `onSort` events.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Defined in: [src/core/eventargs.ts:7](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L7)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### multiColumnSort

> **multiColumnSort**: `boolean`

Defined in: [src/core/eventargs.ts:63](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L63)

Whether multiple columns are being sorted.

***

### sortAsc

> **sortAsc**: `boolean`

Defined in: [src/core/eventargs.ts:65](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L65)

Primary sort direction (for single-column sort).

***

### sortCol

> **sortCol**: [`Column`](Column.md)

Defined in: [src/core/eventargs.ts:67](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L67)

Primary sort column (for single-column sort).

***

### sortCols

> **sortCols**: [`ArgsSortCol`](../type-aliases/ArgsSortCol.md)[]

Defined in: [src/core/eventargs.ts:69](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts#L69)

All active sort columns for multi-sort.
