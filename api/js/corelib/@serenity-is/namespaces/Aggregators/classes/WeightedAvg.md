[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / WeightedAvg

# Class: WeightedAvg

Defined in: [src/slick/aggregators.ts:109](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L109)

Weighted average given a value field and a weight field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new WeightedAvg**(`field`, `weightedField`): `WeightedAvg`

Defined in: [src/slick/aggregators.ts:120](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L120)

Creates a new weighted average aggregator.

#### Parameters

##### field

`string`

The value field name.

##### weightedField

`string`

The weight field name.

#### Returns

`WeightedAvg`

## Properties

### field

> `readonly` **field**: `string`

Defined in: [src/slick/aggregators.ts:120](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L120)

The value field name.

***

### sum

> **sum**: `number`

Defined in: [src/slick/aggregators.ts:111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L111)

Weighted sum of values.

***

### weightedField

> `readonly` **weightedField**: `string`

Defined in: [src/slick/aggregators.ts:121](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L121)

The weight field name.

***

### weightedSum

> **weightedSum**: `number`

Defined in: [src/slick/aggregators.ts:113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L113)

Sum of weights.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"weightedAvg"` = `"weightedAvg"`

Defined in: [src/slick/aggregators.ts:160](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L160)

Key used to store/lookup this aggregator in totals.

## Accessors

### displayName

#### Get Signature

> **get** `static` **displayName**(): `string`

Defined in: [src/slick/aggregators.ts:162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L162)

Localized display name for this aggregator.

##### Returns

`string`

## Methods

### accumulate()

> **accumulate**(`item`): `void`

Defined in: [src/slick/aggregators.ts:131](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L131)

Accumulates a single item into the aggregator state.

#### Parameters

##### item

`any`

Row item to accumulate; both value and weight fields must contain valid numeric values.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`accumulate`](../../../../interfaces/IAggregator.md#accumulate)

***

### init()

> **init**(): `void`

Defined in: [src/slick/aggregators.ts:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L125)

Initializes state before a new group is processed.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`init`](../../../../interfaces/IAggregator.md#init)

***

### storeResult()

> **storeResult**(`groupTotals`): `void`

Defined in: [src/slick/aggregators.ts:141](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L141)

Writes computed totals into the group totals object.

#### Parameters

##### groupTotals

`any`

Totals container to write the computed weighted average into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)

***

### isValid()

> `static` **isValid**(`val`): `boolean`

Defined in: [src/slick/aggregators.ts:155](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts#L155)

Checks if a value is valid for aggregation.

#### Parameters

##### val

`any`

The value to check.

#### Returns

`boolean`

True if valid.
