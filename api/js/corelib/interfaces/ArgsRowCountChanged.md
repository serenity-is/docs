[@serenity-is/corelib](../README.md) / ArgsRowCountChanged

# Interface: ArgsRowCountChanged

Defined in: [src/slick/remoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts)

Arguments for row count changed events.

## Extends

- [`ArgsRemoteView`](ArgsRemoteView.md)

## Properties

### current

> **current**: `number`

Current row count.

***

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)

The data view that raised the event.

#### Inherited from

[`ArgsRemoteView`](ArgsRemoteView.md).[`dataView`](ArgsRemoteView.md#dataview)

***

### previous

> **previous**: `number`

Previous row count.
