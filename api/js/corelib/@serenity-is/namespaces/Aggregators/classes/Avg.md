[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Avg

# Class: Avg

Defined in: [src/slick/aggregators.ts:57](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L57)

Average of a numeric field (ignores non-numeric / empty values).

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Avg**(`field`): `Avg`

Defined in: [src/slick/aggregators.ts:69](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L69)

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

Defined in: [src/slick/aggregators.ts:59](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L59)

Number of items processed.

***

### field

> `readonly` **field**: `string`

Defined in: [src/slick/aggregators.ts:69](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L69)

The field to average.

***

### nonNullCount

> **nonNullCount**: `number`

Defined in: [src/slick/aggregators.ts:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L61)

Number of non-null numeric values.

***

### sum

> **sum**: `number`

Defined in: [src/slick/aggregators.ts:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L63)

Running sum of valid values.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"avg"` = `"avg"`

Defined in: [src/slick/aggregators.ts:101](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L101)

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`Avg`](../../../../enumerations/SummaryType.md#avg) = `SummaryType.Avg`

Defined in: [src/slick/aggregators.ts:99](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L99)

Summary type for this aggregator.

## Accessors

### displayName

#### Get Signature

> **get** `static` **displayName**(): `string`

Defined in: [src/slick/aggregators.ts:103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L103)

Localized display name for this aggregator.

##### Returns

`string`

## Methods

### accumulate()

> **accumulate**(`item`): `void`

Defined in: [src/slick/aggregators.ts:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L80)

Accumulates a single item into the aggregator state.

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

Defined in: [src/slick/aggregators.ts:73](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L73)

Initializes state before a new group is processed.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Defined in: [src/slick/aggregators.ts:91](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L91)

Writes computed totals into the group totals object.

#### Parameters

##### groupTotals

`IGroupTotals`

Totals container to write the computed average into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
