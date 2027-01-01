[@serenity-is/corelib](../README.md) / IFiltering

# Abstract Class: IFiltering

Defined in: [src/ui/filtering/ifiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/ifiltering.ts)

Interface for filtering handlers that build criteria and editors for a field.

## Constructors

### Constructor

> **new IFiltering**(): `IFiltering`

#### Returns

`IFiltering`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### createEditor()

> **createEditor**(): `void`

Creates the editor for the current operator.

#### Returns

`void`

***

### get\_container()

> **get\_container**(): `HTMLElement`

Returns the container element for the editor.

#### Returns

`HTMLElement`

***

### get\_field()

> **get\_field**(): [`PropertyItem`](../interfaces/PropertyItem.md)

Returns the field being filtered.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

***

### get\_operator()

> **get\_operator**(): [`FilterOperator`](../interfaces/FilterOperator.md)

Returns the current operator.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)

***

### getCriteria()

> **getCriteria**(): `CriteriaWithText`

Returns the criteria and display text for the current operator.

#### Returns

`CriteriaWithText`

***

### getOperators()

> **getOperators**(): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Returns the operators supported by this filtering handler.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

***

### loadState()

> **loadState**(`state`): `void`

Loads persisted state into the editor.

#### Parameters

##### state

`any`

#### Returns

`void`

***

### saveState()

> **saveState**(): `any`

Saves the editor state for persistence.

#### Returns

`any`

***

### set\_container()

> **set\_container**(`value`): `void`

Sets the container element for the editor.

#### Parameters

##### value

`HTMLElement`

#### Returns

`void`

***

### set\_field()

> **set\_field**(`value`): `void`

Sets the field being filtered.

#### Parameters

##### value

[`PropertyItem`](../interfaces/PropertyItem.md)

#### Returns

`void`

***

### set\_operator()

> **set\_operator**(`value`): `void`

Sets the current operator.

#### Parameters

##### value

[`FilterOperator`](../interfaces/FilterOperator.md)

#### Returns

`void`
