[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Sum

# Class: Sum

Defined in: [src/slick/aggregators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts)

Sum of a numeric field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Sum**(`field`): `Sum`

Creates a new sum aggregator.

#### Parameters

##### field

`string`

The field to aggregate.

#### Returns

`Sum`

## Properties

### field

> `readonly` **field**: `string`

The field to aggregate.

***

### sum

> **sum**: `number`

Running sum of valid values.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"sum"` = `"sum"`

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`SummaryType.Sum`](../../../../enumerations/SummaryType.md#sum) = `SummaryType.Sum`

Summary type for this aggregator.

## Accessors

### displayName

#### Get Signature

> **get** `static` **displayName**(): `string`

Localized display name for this aggregator.

##### Returns

`string`

## Methods

### accumulate()

> **accumulate**(`item`): `void`

Accumulates a single row item into the running sum for the configured field.

#### Parameters

##### item

`any`

Row item to accumulate; the configured field value is parsed as a number when valid.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`accumulate`](../../../../interfaces/IAggregator.md#accumulate)

***

### init()

> **init**(): `void`

Initializes the sum aggregator state for a new group by resetting the running sum to zero so aggregation starts fresh for the next group.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Stores the computed sum into the group totals container for the configured field.

#### Parameters

##### groupTotals

`any`

Totals container to write the computed sum into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
