[@serenity-is/sleekgrid](../README.md) / ArgsCssStyle

# Interface: ArgsCssStyle

Defined in: [src/core/eventargs.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/eventargs.ts)

Payload for `onCellCssStylesChanged` / cell-style setter events.

## Extends

- [`ArgsGrid`](ArgsGrid.md)

## Properties

### grid

> **grid**: [`ISleekGrid`](ISleekGrid.md)

Grid instance that emitted the event.

#### Inherited from

[`ArgsGrid`](ArgsGrid.md).[`grid`](ArgsGrid.md#grid)

***

### hash

> **hash**: [`CellStylesHash`](../type-aliases/CellStylesHash.md)

Hash of `row -> columnId -> cssClass` describing the new styles.

***

### key

> **key**: `string`

Style key/bucket name.
