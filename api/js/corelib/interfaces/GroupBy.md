[@serenity-is/corelib](../README.md) / GroupBy

# Interface: GroupBy

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

A field the rows a list request matches are grouped by, for the aggregates of each group.

## Properties

### Descending?

> `optional` **Descending**: `boolean`

Whether the groups are in descending order of the field.

***

### Field?

> `optional` **Field**: `string`

The field name.

***

### Interval?

> `optional` **Interval**: [`DateGroupInterval`](../enumerations/DateGroupInterval.md)

The interval the values of a date field are grouped by, e.g. the months. The key of a group is then the start
of its interval. It can only be used with a date field, and the rows are not grouped at all otherwise.
