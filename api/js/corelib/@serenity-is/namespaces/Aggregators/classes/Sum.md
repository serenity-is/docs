[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / Sum

# Class: Sum

Defined in: [src/slick/aggregators.ts:267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L267)

Sum of a numeric field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new Sum**(`field`): `Sum`

Defined in: [src/slick/aggregators.ts:277](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L277)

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

Defined in: [src/slick/aggregators.ts:269](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L269)

The field to aggregate.

***

### sum

> **sum**: `number`

Defined in: [src/slick/aggregators.ts:271](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L271)

Running sum of valid values.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"sum"` = `"sum"`

Defined in: [src/slick/aggregators.ts:305](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L305)

Key used to store/lookup this aggregator in totals.

***

### summaryType

> `readonly` `static` **summaryType**: [`Sum`](../../../../enumerations/SummaryType.md#sum) = `SummaryType.Sum`

Defined in: [src/slick/aggregators.ts:303](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L303)

Summary type for this aggregator.

## Accessors

### displayName

#### Get Signature

> **get** `static` **displayName**(): `string`

Defined in: [src/slick/aggregators.ts:307](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L307)

Localized display name for this aggregator.

##### Returns

`string`

## Methods

### accumulate()

> **accumulate**(`item`): `void`

Defined in: [src/slick/aggregators.ts:287](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L287)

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

Defined in: [src/slick/aggregators.ts:282](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L282)

Initializes state before a new group is processed.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Defined in: [src/slick/aggregators.ts:295](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L295)

Writes computed totals into the group totals object.

#### Parameters

##### groupTotals

`any`

Totals container to write the computed sum into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)
