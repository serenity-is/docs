[@serenity-is/corelib](../README.md) / EditorFiltering

# Class: EditorFiltering

Defined in: [src/ui/filtering/editorfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/editorfiltering.ts)

A filtering handler that uses an editor type resolved from the editor type registry.

## Extends

- [`BaseEditorFiltering`](BaseEditorFiltering.md)\<[`Widget`](Widget.md)\<`any`\>\>

## Constructors

### Constructor

> **new EditorFiltering**(`props?`): `EditorFiltering`

Creates an editor filtering handler.

#### Parameters

##### props?

`object` = `{}`

Options including the editor type and operator flags.

###### editorType?

`string`

###### useLike?

`boolean`

###### useRelative?

`boolean`

#### Returns

`EditorFiltering`

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`constructor`](BaseEditorFiltering.md#constructor)

## Properties

### props

> `readonly` **props**: `object` = `{}`

Options including the editor type and operator flags.

#### Type Declaration

##### editorType?

`string`

##### useLike?

`boolean`

##### useRelative?

`boolean`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`[Symbol.typeInfo]`](BaseEditorFiltering.md#symboltypeinfo)

## Accessors

### editorType

#### Get Signature

> **get** **editorType**(): `string`

The editor type key.

##### Returns

`string`

#### Set Signature

> **set** **editorType**(`value`): `void`

Sets the editor type key.

##### Parameters

###### value

`string`

***

### useLike

#### Get Signature

> **get** **useLike**(): `boolean`

Whether like operators (contains, startsWith) are used.

##### Returns

`boolean`

#### Set Signature

> **set** **useLike**(`value`): `void`

Sets whether like operators are used.

##### Parameters

###### value

`boolean`

***

### useRelative

#### Get Signature

> **get** **useRelative**(): `boolean`

Whether relative comparison operators are used.

##### Returns

`boolean`

#### Set Signature

> **set** **useRelative**(`value`): `void`

Sets whether relative comparison operators are used.

##### Parameters

###### value

`boolean`

## Methods

### createEditor()

> **createEditor**(): `void`

Creates the editor for the current operator. If its type has to be loaded, it is created when the
type is loaded, and until then the state methods work with the state that will be applied to it.

#### Returns

`void`

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`createEditor`](BaseEditorFiltering.md#createeditor)

***

### getEditorText()

> **getEditorText**(): `string`

Returns the display text of the current editor value, which is the state while the editor is loading.

#### Returns

`string`

The editor text.

#### Overrides

[`BaseFiltering`](BaseFiltering.md).[`getEditorText`](BaseFiltering.md#geteditortext)

***

### getEditorValue()

> **getEditorValue**(): `any`

Returns the current editor value.

#### Returns

`any`

The editor value.

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getEditorValue`](BaseEditorFiltering.md#geteditorvalue)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`initQuickFilter`](BaseEditorFiltering.md#initquickfilter)

***

### loadState()

> **loadState**(`state`): `void`

Loads persisted state into the editor, or keeps it until the editor is created.

#### Parameters

##### state

`any`

The persisted state.

#### Returns

`void`

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`loadState`](BaseEditorFiltering.md#loadstate)

***

### saveState()

> **saveState**(): `any`

Saves the editor state for persistence.

#### Returns

`any`

The saved state.

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`saveState`](BaseEditorFiltering.md#savestate)

***

### useEditor()

> `protected` **useEditor**(): `boolean`

Whether the current operator uses an editor.

#### Returns

`boolean`

True when an editor is used.

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`useEditor`](BaseEditorFiltering.md#useeditor)

***

### useIdField()

> `protected` **useIdField**(): `boolean`

Whether to use the id field for the criteria.

#### Returns

`boolean`

True when an editor is used.

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`useIdField`](BaseEditorFiltering.md#useidfield)

## Inherited Members

From [`BaseEditorFiltering`](BaseEditorFiltering.md): [`editor`](BaseEditorFiltering.md#editor), [`editorTypeRef`](BaseEditorFiltering.md#editortyperef), [`getCriteriaField`](BaseEditorFiltering.md#getcriteriafield), [`getEditorOptions`](BaseEditorFiltering.md#geteditoroptions)

From [`BaseFiltering`](BaseFiltering.md): [`appendComparisonOperators`](BaseFiltering.md#appendcomparisonoperators), [`appendNullableOperators`](BaseFiltering.md#appendnullableoperators), [`argumentNull`](BaseFiltering.md#argumentnull), [`displayText`](BaseFiltering.md#displaytext), [`get_container`](BaseFiltering.md#get_container), [`get_field`](BaseFiltering.md#get_field), [`get_operator`](BaseFiltering.md#get_operator), [`getCriteria`](BaseFiltering.md#getcriteria), [`getTitle`](BaseFiltering.md#gettitle), [`isNullable`](BaseFiltering.md#isnullable), [`operatorFormat`](BaseFiltering.md#operatorformat), [`set_container`](BaseFiltering.md#set_container), [`set_field`](BaseFiltering.md#set_field), [`set_operator`](BaseFiltering.md#set_operator), [`validateEditorValue`](BaseFiltering.md#validateeditorvalue), [`registerClass`](BaseFiltering.md#registerclass)
