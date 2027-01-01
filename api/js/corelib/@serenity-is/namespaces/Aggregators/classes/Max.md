[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Max

# Class: Max

Defined in: [src/slick/aggregators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts)

Maximum of a field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Max**(`field`): `Max`

Creates a new maximum aggregator.

#### Parameters

##### field

`string`

The field to aggregate.

#### Returns

`Max`

## Properties

### field

> `readonly` **field**: `string`

The field to aggregate.

***

### max

> **max**: `any`

Current maximum value.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"max"` = `"max"`

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`Max`](../../../../enumerations/SummaryType.md#max) = `SummaryType.Max`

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

Accumulates a single item into the aggregator state.

#### Parameters

##### item

`any`

Row item to accumulate; numeric field values are compared against the current maximum.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`accumulate`](../../../../interfaces/IAggregator.md#accumulate)

***

### init()

> **init**(): `void`

Initializes state before a new group is processed.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Writes computed totals into the group totals object.

#### Parameters

##### groupTotals

`any`

Totals container to write the computed maximum into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
