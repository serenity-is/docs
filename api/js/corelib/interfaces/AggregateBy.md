[@serenity-is/corelib](../README.md) / AggregateBy

# Interface: AggregateBy

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

A value to calculate from all the rows a list request matches, and from the rows of each of its groups.

## Properties

### Field?

> `optional` **Field**: `string`

The field name, which is only optional for `Count`.

***

### Type?

> `optional` **Type**: [`AggregateType`](../enumerations/AggregateType.md)

The type of the aggregate.
