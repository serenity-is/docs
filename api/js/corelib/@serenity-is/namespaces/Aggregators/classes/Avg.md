[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Avg

# Class: Avg

Defined in: [src/slick/aggregators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts)

Average of a numeric field (ignores non-numeric / empty values).

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Avg**(`field`): `Avg`

Creates a new average aggregator.

#### Parameters

##### field

`string`

The field to average.

#### Returns

`Avg`

## Properties

### count

> **count**: `number`

Number of items processed.

***

### field

> `readonly` **field**: `string`

The field to average.

***

### nonNullCount

> **nonNullCount**: `number`

Number of non-null numeric values.

***

### sum

> **sum**: `number`

Running sum of valid values.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"avg"` = `"avg"`

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`SummaryType.Avg`](../../../../enumerations/SummaryType.md#avg) = `SummaryType.Avg`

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

Accumulates a single row item into the running average state for the configured field.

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

Initializes the aggregator state for a new group by resetting the item count, non-null count, and running sum to zero so the next group starts from a clean state.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Stores the computed average into the group totals container for the configured field.

#### Parameters

##### groupTotals

`IGroupTotals`

Totals container to write the computed average into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
