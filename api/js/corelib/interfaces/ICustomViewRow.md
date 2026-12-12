[@serenity-is/corelib](../README.md) / ICustomViewRow

# Interface: ICustomViewRow

Defined in: [src/slick/remoteview.ts:116](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L116)

A row that a handler of [RemoteView.onRecalcRows](../classes/RemoteView.md#onrecalcrows) adds to the rows of a view, e.g. the details of an
expanded record under its row. It is not a record: it has no id, no stripe, and is left out of the items.
The view compares such rows by reference, so a handler that returns the same object for a row that did
not change keeps the grid from rendering it again.

## Properties

### \_\_customViewRow

> **\_\_customViewRow**: `true`

Defined in: [src/slick/remoteview.ts:120](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L120)

Marks the row as a custom one, which is not a group or a totals row either.

***

### \_\_nonDataRow

> **\_\_nonDataRow**: `true`

Defined in: [src/slick/remoteview.ts:118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L118)

Marks the row as one that is not a record, like the group and totals rows.

## Methods

### getItemMetadata()?

> `optional` **getItemMetadata**(`row`): `ItemMetadata`

Defined in: [src/slick/remoteview.ts:122](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/remoteview.ts#L122)

Returns the metadata of the row, e.g. its css classes, column spans and format, instead of the one of the view.

#### Parameters

##### row

`number`

#### Returns

`ItemMetadata`
