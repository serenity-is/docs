[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Min

# Class: Min

Defined in: [src/slick/aggregators.ts:168](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L168)

Minimum of a field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Min**(`field`): `Min`

Defined in: [src/slick/aggregators.ts:180](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L180)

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

Defined in: [src/slick/aggregators.ts:170](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L170)

The field to aggregate.

***

### min

> **min**: `any`

Defined in: [src/slick/aggregators.ts:172](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L172)

Current minimum value.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"min"` = `"min"`

Defined in: [src/slick/aggregators.ts:211](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L211)

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`Min`](../../../../enumerations/SummaryType.md#min) = `SummaryType.Min`

Defined in: [src/slick/aggregators.ts:209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L209)

Summary type for this aggregator.

## Accessors

### displayName

#### Get Signature

> **get** `static` **displayName**(): `string`

Defined in: [src/slick/aggregators.ts:213](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L213)

Localized display name for this aggregator.

##### Returns

`string`

## Methods

### accumulate()

> **accumulate**(`item`): `void`

Defined in: [src/slick/aggregators.ts:191](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L191)

Accumulates a single item into the aggregator state.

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

Defined in: [src/slick/aggregators.ts:185](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L185)

Initializes state before a new group is processed.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Defined in: [src/slick/aggregators.ts:201](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L201)

Writes computed totals into the group totals object.

#### Parameters

##### groupTotals

`any`

Totals container to write the computed minimum into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
