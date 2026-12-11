[@serenity-is/corelib](../README.md) / RecordPosition

# Interface: RecordPosition

Defined in: [src/ui/helpers/recordnavigationsource.ts:2](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L2)

Where a record is in a list that can be stepped through, see [RecordNavigationSource](RecordNavigationSource.md).

## Properties

### hasNext

> **hasNext**: `boolean`

Defined in: [src/ui/helpers/recordnavigationsource.ts:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L10)

Whether there is a record after it.

***

### hasPrevious

> **hasPrevious**: `boolean`

Defined in: [src/ui/helpers/recordnavigationsource.ts:8](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L8)

Whether there is a record before it.

***

### index

> **index**: `number`

Defined in: [src/ui/helpers/recordnavigationsource.ts:4](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L4)

The index of the record among all the records of the list, the first one being 0, also when the list has pages.

***

### total

> **total**: `number`

Defined in: [src/ui/helpers/recordnavigationsource.ts:6](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts#L6)

The number of records in the list, in all its pages; null when it is not known.
