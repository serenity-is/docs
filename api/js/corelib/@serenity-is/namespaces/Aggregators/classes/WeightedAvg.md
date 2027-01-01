[@serenity-is/corelib](../../../../README.md) / [Aggregators](../README.md) / WeightedAvg

# Class: WeightedAvg

Defined in: [src/slick/aggregators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts)

Weighted average given a value field and a weight field.

## Implements

- [`IAggregator`](../../../../interfaces/IAggregator.md)

## Constructors

### Constructor

> **new WeightedAvg**(`field`, `weightedField`): `WeightedAvg`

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

The value field name.

***

### sum

> **sum**: `number`

Weighted sum of values.

***

### weightedField

> `readonly` **weightedField**: `string`

The weight field name.

***

### weightedSum

> **weightedSum**: `number`

Sum of weights.

***

### aggregateKey

> `readonly` `static` **aggregateKey**: `"weightedAvg"` = `"weightedAvg"`

Key used to store/lookup this aggregator in totals.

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

Row item to accumulate; both value and weight fields must contain valid numeric values.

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

Totals container to write the computed weighted average into, keyed by field name.

#### Returns

`void`

#### Implementation of

[`IAggregator`](../../../../interfaces/IAggregator.md).[`storeResult`](../../../../interfaces/IAggregator.md#storeresult)

***

### isValid()

> `static` **isValid**(`val`): `boolean`

Checks if a value is valid for aggregation.

#### Parameters

##### val

`any`

The value to check.

#### Returns

`boolean`

True if valid.
