[@serenity-is/corelib](../README.md) / EnumFiltering

# Class: EnumFiltering

Defined in: [src/ui/filtering/enumfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/enumfiltering.ts)

Filtering handler for enum fields using an enum editor.

## Extends

- [`BaseEditorFiltering`](BaseEditorFiltering.md)\<[`EnumEditor`](EnumEditor.md)\>

## Constructors

### Constructor

> **new EnumFiltering**(): `EnumFiltering`

Creates an enum filtering handler.

#### Returns

`EnumFiltering`

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`constructor`](BaseEditorFiltering.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`[Symbol.typeInfo]`](BaseEditorFiltering.md#symboltypeinfo)

## Methods

### getEditorText()

> **getEditorText**(): `string`

Returns the display text of the current editor value.

#### Returns

`string`

The editor text.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getEditorText`](BaseFiltering.md#geteditortext)

***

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

From [`BaseFiltering`](BaseFiltering.md): [`appendComparisonOperators`](BaseFiltering.md#appendcomparisonoperators), [`appendNullableOperators`](BaseFiltering.md#appendnullableoperators), [`argumentNull`](BaseFiltering.md#argumentnull), [`displayText`](BaseFiltering.md#displaytext), [`get_container`](BaseFiltering.md#get_container), [`get_field`](BaseFiltering.md#get_field), [`get_operator`](BaseFiltering.md#get_operator), [`getCriteria`](BaseFiltering.md#getcriteria), [`getTitle`](BaseFiltering.md#gettitle), [`isNullable`](BaseFiltering.md#isnullable), [`operatorFormat`](BaseFiltering.md#operatorformat), [`set_container`](BaseFiltering.md#set_container), [`set_field`](BaseFiltering.md#set_field), [`set_operator`](BaseFiltering.md#set_operator), [`validateEditorValue`](BaseFiltering.md#validateeditorvalue), [`registerClass`](BaseFiltering.md#registerclass)
