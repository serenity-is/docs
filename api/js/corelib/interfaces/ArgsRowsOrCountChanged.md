[@serenity-is/corelib](../README.md) / ArgsRowsOrCountChanged

# Interface: ArgsRowsOrCountChanged

Defined in: [src/slick/remoteview.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts)

Arguments for rows or row-count changed events.

## Extends

- [`ArgsRemoteView`](ArgsRemoteView.md)

## Properties

### currentRowCount

> **currentRowCount**: `number`

Current row count after the change.

***

### dataView

> **dataView**: [`IRemoteView`](IRemoteView.md)

The data view that raised the event.

#### Inherited from

[`ArgsRemoteView`](ArgsRemoteView.md).[`dataView`](ArgsRemoteView.md#dataview)

***

### previousRowCount

> **previousRowCount**: `number`

Previous row count before the change.

***

### rowCountChanged

> **rowCountChanged**: `boolean`

Whether the row count changed.

***

### rowsChanged

> **rowsChanged**: `boolean`

Whether any rows changed.

***

### rowsDiff

> **rowsDiff**: `number`[]

Indices of the rows that changed.
