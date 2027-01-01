[@serenity-is/sleekgrid](../README.md) / ArgsSort

# Interface: ArgsSort

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for `onSort` events.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### multiColumnSort

> **multiColumnSort**: `boolean`

Whether multiple columns are being sorted.

***

### sortAsc

> **sortAsc**: `boolean`

Primary sort direction (for single-column sort).

***

### sortCol

> **sortCol**: [`Column`](Column.md)

Primary sort column (for single-column sort).

***

### sortCols

> **sortCols**: [`ArgsSortCol`](../type-aliases/ArgsSortCol.md)[]

All active sort columns for multi-sort.

## Inherited Members

From [`ArgsGrid`](ArgsGrid.md): [`grid`](ArgsGrid.md#grid)
