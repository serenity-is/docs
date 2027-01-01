[@serenity-is/corelib](../README.md) / RecordPosition

# Interface: RecordPosition

Defined in: [src/ui/helpers/recordnavigationsource.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/recordnavigationsource.ts)

Where a record is in a list that can be stepped through, see [RecordNavigationSource](RecordNavigationSource.md).

## Properties

### hasNext

> **hasNext**: `boolean`

Whether there is a record after it.

***

### hasPrevious

> **hasPrevious**: `boolean`

Whether there is a record before it.

***

### index

> **index**: `number`

The index of the record among all the records of the list, the first one being 0, also when the list has pages.

***

### total

> **total**: `number` \| `null`

The number of records in the list, in all its pages; null when it is not known.
