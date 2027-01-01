[@serenity-is/corelib](../README.md) / BaseEditorFiltering

# Abstract Class: BaseEditorFiltering\<TEditor\>

Defined in: [src/ui/filtering/baseeditorfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/baseeditorfiltering.ts)

Base filtering handler that uses an editor widget for comparison operators.

## Extends

- [`BaseFiltering`](BaseFiltering.md)

## Extended by

- [`DateFiltering`](DateFiltering.md)
- [`DateTimeFiltering`](DateTimeFiltering.md)
- [`DecimalFiltering`](DecimalFiltering.md)
- [`EditorFiltering`](EditorFiltering.md)
- [`EnumFiltering`](EnumFiltering.md)
- [`Int64Filtering`](Int64Filtering.md)
- [`IntegerFiltering`](IntegerFiltering.md)
- [`LookupFiltering`](LookupFiltering.md)
- [`ServiceLookupFiltering`](ServiceLookupFiltering.md)

## Type Parameters

### TEditor

`TEditor` *extends* [`Widget`](Widget.md)\<`any`\>

The editor widget type.

## Constructors

### Constructor

> **new BaseEditorFiltering**\<`TEditor`\>(`editorTypeRef`): `BaseEditorFiltering`\<`TEditor`\>

Creates a base editor filtering handler.

#### Parameters

##### editorTypeRef

`any`

Constructor of the editor widget type.

#### Returns

`BaseEditorFiltering`\<`TEditor`\>

## Properties

### editor

> `protected` **editor**: `TEditor`

***

### editorTypeRef

> **editorTypeRef**: `any`

Constructor of the editor widget type.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`[Symbol.typeInfo]`](BaseFiltering.md#symboltypeinfo)

## Methods

### createEditor()

> **createEditor**(): `void`

Creates the editor for the current operator.

#### Returns

`void`

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`createEditor`](BaseFiltering.md#createeditor)

***

### getCriteriaField()

> **getCriteriaField**(): `string`

Returns the criteria field name, using the filtering id field when applicable.

#### Returns

`string`

The criteria field name.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getCriteriaField`](BaseFiltering.md#getcriteriafield)

***

### getEditorOptions()

> **getEditorOptions**(): `any`

Returns the options for the editor widget.

#### Returns

`any`

The editor options.

***

### getEditorValue()

> **getEditorValue**(): `any`

Returns the current editor value.

#### Returns

`any`

The editor value.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getEditorValue`](BaseFiltering.md#geteditorvalue)

***

### initQuickFilter()

> **initQuickFilter**(`filter`): `void`

Initializes a quick filter using the editor type.

#### Parameters

##### filter

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>

The quick filter to initialize.

#### Returns

`void`

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`initQuickFilter`](BaseFiltering.md#initquickfilter)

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

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`loadState`](BaseFiltering.md#loadstate)

***

### saveState()

> **saveState**(): `any`

Saves the editor state for persistence.

#### Returns

`any`

The saved state.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`saveState`](BaseFiltering.md#savestate)

***

### useEditor()

> `protected` **useEditor**(): `boolean`

Whether the current operator uses an editor.

#### Returns

`boolean`

True when an editor is used.

***

### useIdField()

> `protected` **useIdField**(): `boolean`

Whether to use the id field for the criteria.

#### Returns

`boolean`

True when the id field is used.

## Inherited Members

From [`BaseFiltering`](BaseFiltering.md): [`appendComparisonOperators`](BaseFiltering.md#appendcomparisonoperators), [`appendNullableOperators`](BaseFiltering.md#appendnullableoperators), [`argumentNull`](BaseFiltering.md#argumentnull), [`displayText`](BaseFiltering.md#displaytext), [`get_container`](BaseFiltering.md#get_container), [`get_field`](BaseFiltering.md#get_field), [`get_operator`](BaseFiltering.md#get_operator), [`getCriteria`](BaseFiltering.md#getcriteria), [`getEditorText`](BaseFiltering.md#geteditortext), [`getOperators`](BaseFiltering.md#getoperators), [`getTitle`](BaseFiltering.md#gettitle), [`isNullable`](BaseFiltering.md#isnullable), [`operatorFormat`](BaseFiltering.md#operatorformat), [`set_container`](BaseFiltering.md#set_container), [`set_field`](BaseFiltering.md#set_field), [`set_operator`](BaseFiltering.md#set_operator), [`validateEditorValue`](BaseFiltering.md#validateeditorvalue), [`registerClass`](BaseFiltering.md#registerclass)
