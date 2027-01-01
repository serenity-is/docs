[@serenity-is/corelib](../../../../README.md) / [AggregatorTypeRegistry](../README.md) / tryGet

# Function: tryGet()

> **tryGet**(`aggKey`): [`IAggregatorConstructor`](../../../../interfaces/IAggregatorConstructor.md) \| `undefined`

Defined in: [src/slick/aggregatortyperegistry.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregatortyperegistry.ts)

Tries to get an aggregator constructor by its SummaryType or unique key.

## Parameters

### aggKey

`string` \| [`SummaryType`](../../../../enumerations/SummaryType.md)

The SummaryType enum value or the unique key of the aggregator (like 'sum', 'avg', etc.)

## Returns

[`IAggregatorConstructor`](../../../../interfaces/IAggregatorConstructor.md) \| `undefined`

The corresponding aggregator constructor, or undefined if not found.
