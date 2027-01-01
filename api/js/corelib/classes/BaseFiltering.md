[@serenity-is/corelib](../README.md) / BaseFiltering

# Abstract Class: BaseFiltering

Defined in: [src/ui/filtering/basefiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/basefiltering.ts)

Base class for filtering handlers that build criteria and editors for a field.

## Extended by

- [`BaseEditorFiltering`](BaseEditorFiltering.md)
- [`BooleanFiltering`](BooleanFiltering.md)
- [`StringFiltering`](StringFiltering.md)

## Implements

- [`IFiltering`](IFiltering.md)
- [`IQuickFiltering`](IQuickFiltering.md)

## Constructors

### Constructor

> **new BaseFiltering**(): `BaseFiltering`

#### Returns

`BaseFiltering`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IQuickFiltering`](IQuickFiltering.md).[`[typeInfo]`](IQuickFiltering.md#typeinfo)

## Methods

### appendComparisonOperators()

> `protected` **appendComparisonOperators**(`list`): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Appends the comparison operators (eq, ne, lt, le, gt, ge).

#### Parameters

##### list

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operator list.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operator list.

***

### appendNullableOperators()

> `protected` **appendNullableOperators**(`list`): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Appends the is-null and is-not-null operators when the field is nullable.

#### Parameters

##### list

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operator list.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operator list.

***

### argumentNull()

> `protected` **argumentNull**(): `Error`

Returns the error thrown when a required value is missing.

#### Returns

`Error`

The error.

***

### createEditor()

> **createEditor**(): `void`

Creates the editor for the current operator.

#### Returns

`void`

#### Implementation of

[`IFiltering`](IFiltering.md).[`createEditor`](IFiltering.md#createeditor)

***

### displayText()

> `protected` **displayText**(`op`, `values?`): `string`

Builds the display text for an operator and its values.

#### Parameters

##### op

[`FilterOperator`](../interfaces/FilterOperator.md)

The operator.

##### values?

`any`[]

The filter values.

#### Returns

`string`

The display text.

***

### get\_container()

> **get\_container**(): `HTMLElement`

Returns the container element for the editor.

#### Returns

`HTMLElement`

The container element.

#### Implementation of

[`IFiltering`](IFiltering.md).[`get_container`](IFiltering.md#get_container)

***

### get\_field()

> **get\_field**(): [`PropertyItem`](../interfaces/PropertyItem.md)

Returns the field being filtered.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The field.

#### Implementation of

[`IFiltering`](IFiltering.md).[`get_field`](IFiltering.md#get_field)

***

### get\_operator()

> **get\_operator**(): [`FilterOperator`](../interfaces/FilterOperator.md)

Returns the current operator.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)

The operator.

#### Implementation of

[`IFiltering`](IFiltering.md).[`get_operator`](IFiltering.md#get_operator)

***

### getCriteria()

> **getCriteria**(): `CriteriaWithText`

Returns the criteria and display text for the current operator.

#### Returns

`CriteriaWithText`

The criteria with display text.

#### Implementation of

[`IFiltering`](IFiltering.md).[`getCriteria`](IFiltering.md#getcriteria)

***

### getCriteriaField()

> `protected` **getCriteriaField**(): `string`

Returns the criteria field name.

#### Returns

`string`

The field name.

***

### getEditorText()

> **getEditorText**(): `string`

Returns the display text of the current editor value.

#### Returns

`string`

The editor text.

***

### getEditorValue()

> **getEditorValue**(): `string`

Returns the current editor value.

#### Returns

`string`

The editor value.

***

### getOperators()

> `abstract` **getOperators**(): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Returns the operators supported by this filtering handler.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operators.

#### Implementation of

[`IFiltering`](IFiltering.md).[`getOperators`](IFiltering.md#getoperators)

***

### getTitle()

> `protected` **getTitle**(`field`): `string`

Returns the localized title of a field.

#### Parameters

##### field

[`PropertyItem`](../interfaces/PropertyItem.md)

The field.

#### Returns

`string`

The title.

***

### initQuickFilter()

> **initQuickFilter**(`filter`): `void`

Initializes a quick filter for this field.

#### Parameters

##### filter

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>

The quick filter to initialize.

#### Returns

`void`

#### Implementation of

[`IQuickFiltering`](IQuickFiltering.md).[`initQuickFilter`](IQuickFiltering.md#initquickfilter)

***

### isNullable()

> `protected` **isNullable**(): `boolean`

Whether the field is nullable.

#### Returns

`boolean`

True when the field is not required.

***

### loadState()

> **loadState**(`state`): `void`

Loads persisted state into the editor.

#### Parameters

##### state

`any`

The persisted state.

#### Returns

`void`

#### Implementation of

[`IFiltering`](IFiltering.md).[`loadState`](IFiltering.md#loadstate)

***

### operatorFormat()

> `protected` **operatorFormat**(`op`): `string`

Returns the format string for an operator.

#### Parameters

##### op

[`FilterOperator`](../interfaces/FilterOperator.md)

The operator.

#### Returns

`string`

The format string.

***

### saveState()

> **saveState**(): `string`

Saves the editor state for persistence.

#### Returns

`string`

The saved state.

#### Implementation of

[`IFiltering`](IFiltering.md).[`saveState`](IFiltering.md#savestate)

***

### set\_container()

> **set\_container**(`value`): `void`

Sets the container element for the editor.

#### Parameters

##### value

`HTMLElement`

The container element.

#### Returns

`void`

#### Implementation of

[`IFiltering`](IFiltering.md).[`set_container`](IFiltering.md#set_container)

***

### set\_field()

> **set\_field**(`value`): `void`

Sets the field being filtered.

#### Parameters

##### value

[`PropertyItem`](../interfaces/PropertyItem.md)

The field.

#### Returns

`void`

#### Implementation of

[`IFiltering`](IFiltering.md).[`set_field`](IFiltering.md#set_field)

***

### set\_operator()

> **set\_operator**(`value`): `void`

Sets the current operator.

#### Parameters

##### value

[`FilterOperator`](../interfaces/FilterOperator.md)

The operator.

#### Returns

`void`

#### Implementation of

[`IFiltering`](IFiltering.md).[`set_operator`](IFiltering.md#set_operator)

***

### validateEditorValue()

> **validateEditorValue**(`value`): `string`

Validates the editor value.

#### Parameters

##### value

`string`

The value to validate.

#### Returns

`string`

The validated value.

***

### registerClass()

> `protected` `static` **registerClass**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

#### Returns

[`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>
