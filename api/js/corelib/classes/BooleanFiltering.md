[@serenity-is/corelib](../README.md) / BooleanFiltering

# Class: BooleanFiltering

Defined in: [src/ui/filtering/booleanfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/booleanfiltering.ts)

Filtering handler for boolean fields, supporting is-true and is-false operators.

## Extends

- [`BaseFiltering`](BaseFiltering.md)

## Constructors

### Constructor

> **new BooleanFiltering**(): `BooleanFiltering`

#### Returns

`BooleanFiltering`

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`constructor`](BaseFiltering.md#constructor)

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`[typeInfo]`](BaseFiltering.md#typeinfo)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`appendComparisonOperators`](BaseFiltering.md#appendcomparisonoperators)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`appendNullableOperators`](BaseFiltering.md#appendnullableoperators)

***

### argumentNull()

> `protected` **argumentNull**(): `Error`

Returns the error thrown when a required value is missing.

#### Returns

`Error`

The error.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`argumentNull`](BaseFiltering.md#argumentnull)

***

### createEditor()

> **createEditor**(): `void`

Creates the editor for the current operator.

#### Returns

`void`

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`createEditor`](BaseFiltering.md#createeditor)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`displayText`](BaseFiltering.md#displaytext)

***

### get\_container()

> **get\_container**(): `HTMLElement`

Returns the container element for the editor.

#### Returns

`HTMLElement`

The container element.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`get_container`](BaseFiltering.md#get_container)

***

### get\_field()

> **get\_field**(): [`PropertyItem`](../interfaces/PropertyItem.md)

Returns the field being filtered.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The field.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`get_field`](BaseFiltering.md#get_field)

***

### get\_operator()

> **get\_operator**(): [`FilterOperator`](../interfaces/FilterOperator.md)

Returns the current operator.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)

The operator.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`get_operator`](BaseFiltering.md#get_operator)

***

### getCriteria()

> **getCriteria**(): `CriteriaWithText`

Returns the criteria and display text for the current operator.

#### Returns

`CriteriaWithText`

The criteria with display text.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`getCriteria`](BaseFiltering.md#getcriteria)

***

### getCriteriaField()

> `protected` **getCriteriaField**(): `string`

Returns the criteria field name.

#### Returns

`string`

The field name.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`getCriteriaField`](BaseFiltering.md#getcriteriafield)

***

### getEditorText()

> **getEditorText**(): `string`

Returns the display text of the current editor value.

#### Returns

`string`

The editor text.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`getEditorText`](BaseFiltering.md#geteditortext)

***

### getEditorValue()

> **getEditorValue**(): `string`

Returns the current editor value.

#### Returns

`string`

The editor value.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`getEditorValue`](BaseFiltering.md#geteditorvalue)

***

### getOperators()

> **getOperators**(): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Returns the operators supported by this filtering handler.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operators.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getOperators`](BaseFiltering.md#getoperators)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`getTitle`](BaseFiltering.md#gettitle)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`initQuickFilter`](BaseFiltering.md#initquickfilter)

***

### isNullable()

> `protected` **isNullable**(): `boolean`

Whether the field is nullable.

#### Returns

`boolean`

True when the field is not required.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`isNullable`](BaseFiltering.md#isnullable)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`loadState`](BaseFiltering.md#loadstate)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`operatorFormat`](BaseFiltering.md#operatorformat)

***

### saveState()

> **saveState**(): `string`

Saves the editor state for persistence.

#### Returns

`string`

The saved state.

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`saveState`](BaseFiltering.md#savestate)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`set_container`](BaseFiltering.md#set_container)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`set_field`](BaseFiltering.md#set_field)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`set_operator`](BaseFiltering.md#set_operator)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`validateEditorValue`](BaseFiltering.md#validateeditorvalue)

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

#### Inherited from

[`BaseFiltering`](BaseFiltering.md).[`registerClass`](BaseFiltering.md#registerclass)
