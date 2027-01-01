[@serenity-is/corelib](../README.md) / FilterStore

# Class: FilterStore

Defined in: [src/ui/filtering/filterstore.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterstore.ts)

Stores filter lines for a grid and builds criteria and display text from them.

## Constructors

### Constructor

> **new FilterStore**(`fields`): `FilterStore`

Creates a filter store.

#### Parameters

##### fields

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The filterable fields.

#### Returns

`FilterStore`

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

## Methods

### add\_changed()

> **add\_changed**(`listener`): `void`

Subscribes a listener to store changes.

#### Parameters

##### listener

(`store`) => `void`

The listener.

#### Returns

`void`

***

### get\_activeCriteria()

> **get\_activeCriteria**(): `any`[]

Returns the active criteria for the current filter lines.

#### Returns

`any`[]

The criteria expression.

***

### get\_displayText()

> **get\_displayText**(): `string`

Returns the display text for the current filter lines.

#### Returns

`string`

The display text.

***

### get\_fieldByName()

> **get\_fieldByName**(): \{ \[`key`: `string`\]: [`PropertyItem`](../interfaces/PropertyItem.md); \}

Returns the fields by name.

#### Returns

\{ \[`key`: `string`\]: [`PropertyItem`](../interfaces/PropertyItem.md); \}

The field map.

***

### get\_fields()

> **get\_fields**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Returns the filterable fields.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The fields.

***

### get\_items()

> **get\_items**(): [`FilterLine`](../interfaces/FilterLine.md)[]

Returns the filter lines.

#### Returns

[`FilterLine`](../interfaces/FilterLine.md)[]

The filter lines.

***

### raiseChanged()

> **raiseChanged**(): `void`

Notifies listeners that the store changed.

#### Returns

`void`

***

### remove\_changed()

> **remove\_changed**(`listener`): `void`

Unsubscribes a listener from store changes.

#### Parameters

##### listener

(`store`) => `void`

The listener.

#### Returns

`void`

***

### getCriteriaFor()

> `static` **getCriteriaFor**(`items`): `any`[]

Builds a criteria expression from a list of filter lines.

#### Parameters

##### items

[`FilterLine`](../interfaces/FilterLine.md)[]

The filter lines.

#### Returns

`any`[]

The criteria expression.

***

### getDisplayTextFor()

> `static` **getDisplayTextFor**(`items`): `string`

Builds the display text for a list of filter lines.

#### Parameters

##### items

[`FilterLine`](../interfaces/FilterLine.md)[]

The filter lines.

#### Returns

`string`

The display text.
