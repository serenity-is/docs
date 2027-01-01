[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Min

# Class: Min

Defined in: [src/slick/aggregators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts)

Minimum of a field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Min**(`field`): `Min`

Creates a new minimum aggregator.

#### Parameters

##### field

`string`

The field to aggregate.

#### Returns

`Min`

## Properties

### field

> `readonly` **field**: `string`

The field to aggregate.

***

### min

> **min**: `any`

Current minimum value.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"min"` = `"min"`

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`SummaryType.Min`](../../../../enumerations/SummaryType.md#min) = `SummaryType.Min`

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

Accumulates a single row item by updating the tracked minimum when the field value is smaller.

#### Parameters

##### item

`any`

Row item to accumulate; numeric field values are compared against the current minimum.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`accumulate`](../../../../interfaces/IAggregator.md#accumulate)

***

### init()

> **init**(): `void`

Initializes the minimum aggregator state for a new group by resetting the tracked minimum value to null so the next group can determine its own minimum.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Stores the computed minimum value into the group totals container for the configured field.

#### Parameters

##### groupTotals

`any`

Totals container to write the computed minimum into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
