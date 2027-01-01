[@serenity-is/corelib](../README.md) / StringFiltering

# Class: StringFiltering

Defined in: [src/ui/filtering/stringfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/stringfiltering.ts)

Filtering handler for string fields.

## Extends

- [`BaseFiltering`](BaseFiltering.md)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`[Symbol.typeInfo]`](BaseFiltering.md#symboltypeinfo)

## Methods

### getOperators()

> **getOperators**(): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Returns the operators supported by this filtering handler.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operators.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getOperators`](BaseFiltering.md#getoperators)

***

### validateEditorValue()

> **validateEditorValue**(`value`): `string`

Validates the editor value, allowing empty values.

#### Parameters

##### value

`string`

The value to validate.

#### Returns

`string`

The validated value.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`validateEditorValue`](BaseFiltering.md#validateeditorvalue)

## Inherited Members

From [`BaseFiltering`](BaseFiltering.md): [`appendComparisonOperators`](BaseFiltering.md#appendcomparisonoperators), [`appendNullableOperators`](BaseFiltering.md#appendnullableoperators), [`argumentNull`](BaseFiltering.md#argumentnull), [`createEditor`](BaseFiltering.md#createeditor), [`displayText`](BaseFiltering.md#displaytext), [`get_container`](BaseFiltering.md#get_container), [`get_field`](BaseFiltering.md#get_field), [`get_operator`](BaseFiltering.md#get_operator), [`getCriteria`](BaseFiltering.md#getcriteria), [`getCriteriaField`](BaseFiltering.md#getcriteriafield), [`getEditorText`](BaseFiltering.md#geteditortext), [`getEditorValue`](BaseFiltering.md#geteditorvalue), [`getTitle`](BaseFiltering.md#gettitle), [`initQuickFilter`](BaseFiltering.md#initquickfilter), [`isNullable`](BaseFiltering.md#isnullable), [`loadState`](BaseFiltering.md#loadstate), [`operatorFormat`](BaseFiltering.md#operatorformat), [`saveState`](BaseFiltering.md#savestate), [`set_container`](BaseFiltering.md#set_container), [`set_field`](BaseFiltering.md#set_field), [`set_operator`](BaseFiltering.md#set_operator), [`registerClass`](BaseFiltering.md#registerclass)
