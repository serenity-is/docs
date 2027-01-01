[@serenity-is/corelib](../README.md) / IAggregator

# Interface: IAggregator

Defined in: [src/slick/aggregators.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/aggregators.ts)

Contract for group/total aggregators (avg/min/max/sum etc.).

## Methods

### accumulate()

> **accumulate**(`item`): `void`

Accumulates a single item into the aggregator state.

#### Parameters

##### item

`any`

Row item.

#### Returns

`void`

***

### init()

> **init**(): `void`

Initializes state before a new group is processed.

#### Returns

`void`

***

### storeResult()

> **storeResult**(`totals`): `void`

Writes computed totals into the group totals object.

#### Parameters

##### totals

`IGroupTotals`

Totals container keyed by aggregateKey.

#### Returns

`void`
