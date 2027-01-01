[@serenity-is/corelib](../README.md) / Int64Filtering

# Class: Int64Filtering

Defined in: [src/ui/filtering/int64filtering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/int64filtering.ts)

Filtering handler for Int64 (64-bit integer) fields using an Int64 editor.

## Extends

- [`BaseEditorFiltering`](BaseEditorFiltering.md)\<[`Int64Editor`](Int64Editor.md)\>

## Constructors

### Constructor

> **new Int64Filtering**(): `Int64Filtering`

Creates an Int64 filtering handler.

#### Returns

`Int64Filtering`

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`constructor`](BaseEditorFiltering.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`[Symbol.typeInfo]`](BaseEditorFiltering.md#symboltypeinfo)

## Methods

### getOperators()

> **getOperators**(): [`FilterOperator`](../interfaces/FilterOperator.md)[]

Returns the operators supported by this filtering handler.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)[]

The operators.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getOperators`](BaseFiltering.md#getoperators)

## Inherited Members

From [`BaseEditorFiltering`](BaseEditorFiltering.md): [`createEditor`](BaseEditorFiltering.md#createeditor), [`editor`](BaseEditorFiltering.md#editor), [`editorTypeRef`](BaseEditorFiltering.md#editortyperef), [`getCriteriaField`](BaseEditorFiltering.md#getcriteriafield), [`getEditorOptions`](BaseEditorFiltering.md#geteditoroptions), [`getEditorValue`](BaseEditorFiltering.md#geteditorvalue), [`initQuickFilter`](BaseEditorFiltering.md#initquickfilter), [`loadState`](BaseEditorFiltering.md#loadstate), [`saveState`](BaseEditorFiltering.md#savestate), [`useEditor`](BaseEditorFiltering.md#useeditor), [`useIdField`](BaseEditorFiltering.md#useidfield)

From [`BaseFiltering`](BaseFiltering.md): [`appendComparisonOperators`](BaseFiltering.md#appendcomparisonoperators), [`appendNullableOperators`](BaseFiltering.md#appendnullableoperators), [`argumentNull`](BaseFiltering.md#argumentnull), [`displayText`](BaseFiltering.md#displaytext), [`get_container`](BaseFiltering.md#get_container), [`get_field`](BaseFiltering.md#get_field), [`get_operator`](BaseFiltering.md#get_operator), [`getCriteria`](BaseFiltering.md#getcriteria), [`getEditorText`](BaseFiltering.md#geteditortext), [`getTitle`](BaseFiltering.md#gettitle), [`isNullable`](BaseFiltering.md#isnullable), [`operatorFormat`](BaseFiltering.md#operatorformat), [`set_container`](BaseFiltering.md#set_container), [`set_field`](BaseFiltering.md#set_field), [`set_operator`](BaseFiltering.md#set_operator), [`validateEditorValue`](BaseFiltering.md#validateeditorvalue), [`registerClass`](BaseFiltering.md#registerclass)
