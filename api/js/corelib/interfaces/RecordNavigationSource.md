[@serenity-is/corelib](../README.md) / RecordNavigationSource

# Interface: RecordNavigationSource

Defined in: [src/ui/helpers/recordnavigationsource.ts:17](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L17)

A list of records that a dialog can step through with its previous and next record buttons, e.g. the grid or the
view the dialog was opened from, see `EntityDialog.navigationSource`. `DataGrid` is one.

## Methods

### getAdjacentRecordId()

> **getAdjacentRecordId**(`entityId`, `direction`, `lastIndex?`): `any`

Defined in: [src/ui/helpers/recordnavigationsource.ts:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L32)

Returns the ID of the record before or after the one with the ID; null when there is none. It can be a promise,
e.g. when the record is in another page of the list that has to be loaded first.

#### Parameters

##### entityId

`any`

The ID of the record.

##### direction

1 for the record before it, 1 for the one after it.

`-1` | `1`

##### lastIndex?

`number`

The index the record had when it was last in the list, see `RecordPosition.index`, to step
from when it is not in the list any more, e.g. as it was deleted, or does not match the filters after a save.

#### Returns

`any`

***

### getRecordPosition()

> **getRecordPosition**(`entityId`): [`RecordPosition`](RecordPosition.md)

Defined in: [src/ui/helpers/recordnavigationsource.ts:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L23)

Returns where the record with the ID is in the list, or null when it is not in the list, or the list can't be
stepped through now.

#### Parameters

##### entityId

`any`

The ID of the record.

#### Returns

[`RecordPosition`](RecordPosition.md)

***

### subscribeRecordsChanged()?

> `optional` **subscribeRecordsChanged**(`handler`): () => `void`

Defined in: [src/ui/helpers/recordnavigationsource.ts:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L39)

Calls the handler whenever the records of the list change, e.g. when it is loaded again, so that the dialog
shows where its record is now. Optional.

#### Parameters

##### handler

() => `void`

The handler.

#### Returns

A function that stops calling it.

> (): `void`

##### Returns

`void`
