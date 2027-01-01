[@serenity-is/corelib](../README.md) / ArgsRecalcRows

# Interface: ArgsRecalcRows

Defined in: [src/slick/remoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts)

Arguments for the recalc rows event.

## Extends

- [`ArgsRemoteView`](ArgsRemoteView.md)

## Properties

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)

The data view that raised the event.

#### Inherited from

[`ArgsRemoteView`](ArgsRemoteView.md).[`dataView`](ArgsRemoteView.md#dataview)

***

### newRows

> **newRows**: `any`[]

Rows after recalculation.

***

### oldRows

> **oldRows**: `any`[]

Rows before recalculation.
