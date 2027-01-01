[@serenity-is/corelib](../README.md) / ArgsGroupToggle

# Interface: ArgsGroupToggle

Defined in: [src/slick/remoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts)

Arguments for group expand/collapse events.

## Extends

- [`ArgsRemoteView`](ArgsRemoteView.md)

## Properties

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)

The data view that raised the event.

#### Inherited from

[`ArgsRemoteView`](ArgsRemoteView.md).[`dataView`](ArgsRemoteView.md#dataview)

***

### groupingKey

> **groupingKey**: `string`

The grouping key of the toggled group.

***

### level

> **level**: `number`

The grouping level of the toggled group (0-based).
