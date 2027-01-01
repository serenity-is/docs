[@serenity-is/corelib](../README.md) / EditorFiltering

# Class: EditorFiltering

Defined in: [src/ui/filtering/editorfiltering.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/editorfiltering.ts)

A filtering handler that uses an editor type resolved from the editor type registry.

## Extends

- [`BaseEditorFiltering`](BaseEditorFiltering.md)\<[`Widget`](Widget.md)\<`any`\>\>

## Constructors

### Constructor

> **new EditorFiltering**(`props`): `EditorFiltering`

Creates an editor filtering handler.

#### Parameters

##### props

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

### editor

> `protected` **editor**: [`Widget`](Widget.md)

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`editor`](BaseEditorFiltering.md#editor)

***

### editorTypeRef

> **editorTypeRef**: `any`

Constructor of the editor widget type.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`editorTypeRef`](BaseEditorFiltering.md#editortyperef)

***

### props

> `readonly` **props**: `object` = `{}`

Options including the editor type and operator flags.

#### editorType?

> `optional` **editorType**: `string`

#### useLike?

> `optional` **useLike**: `boolean`

#### useRelative?

> `optional` **useRelative**: `boolean`

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`[typeInfo]`](BaseEditorFiltering.md#typeinfo)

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

##### Returns

`void`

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

##### Returns

`void`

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

##### Returns

`void`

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`appendComparisonOperators`](BaseEditorFiltering.md#appendcomparisonoperators)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`appendNullableOperators`](BaseEditorFiltering.md#appendnullableoperators)

***

### argumentNull()

> `protected` **argumentNull**(): `Error`

Returns the error thrown when a required value is missing.

#### Returns

`Error`

The error.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`argumentNull`](BaseEditorFiltering.md#argumentnull)

***

### createEditor()

> **createEditor**(): `void`

Creates the editor for the current operator. If its type has to be loaded, it is created when the
type is loaded, and until then the state methods work with the state that will be applied to it.

#### Returns

`void`

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`createEditor`](BaseEditorFiltering.md#createeditor)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`displayText`](BaseEditorFiltering.md#displaytext)

***

### get\_container()

> **get\_container**(): `HTMLElement`

Returns the container element for the editor.

#### Returns

`HTMLElement`

The container element.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`get_container`](BaseEditorFiltering.md#get_container)

***

### get\_field()

> **get\_field**(): [`PropertyItem`](../interfaces/PropertyItem.md)

Returns the field being filtered.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The field.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`get_field`](BaseEditorFiltering.md#get_field)

***

### get\_operator()

> **get\_operator**(): [`FilterOperator`](../interfaces/FilterOperator.md)

Returns the current operator.

#### Returns

[`FilterOperator`](../interfaces/FilterOperator.md)

The operator.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`get_operator`](BaseEditorFiltering.md#get_operator)

***

### getCriteria()

> **getCriteria**(): `CriteriaWithText`

Returns the criteria and display text for the current operator.

#### Returns

`CriteriaWithText`

The criteria with display text.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getCriteria`](BaseEditorFiltering.md#getcriteria)

***

### getCriteriaField()

> **getCriteriaField**(): `string`

Returns the criteria field name, using the filtering id field when applicable.

#### Returns

`string`

The criteria field name.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getCriteriaField`](BaseEditorFiltering.md#getcriteriafield)

***

### getEditorOptions()

> **getEditorOptions**(): `any`

Returns the options for the editor widget.

#### Returns

`any`

The editor options.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getEditorOptions`](BaseEditorFiltering.md#geteditoroptions)

***

### getEditorText()

> **getEditorText**(): `string`

Returns the display text of the current editor value, which is the state while the editor is loading.

#### Returns

`string`

The editor text.

#### Overrides

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getEditorText`](BaseEditorFiltering.md#geteditortext)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getOperators`](BaseEditorFiltering.md#getoperators)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`getTitle`](BaseEditorFiltering.md#gettitle)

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

### isNullable()

> `protected` **isNullable**(): `boolean`

Whether the field is nullable.

#### Returns

`boolean`

True when the field is not required.

#### Inherited from

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`isNullable`](BaseEditorFiltering.md#isnullable)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`operatorFormat`](BaseEditorFiltering.md#operatorformat)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`set_container`](BaseEditorFiltering.md#set_container)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`set_field`](BaseEditorFiltering.md#set_field)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`set_operator`](BaseEditorFiltering.md#set_operator)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`validateEditorValue`](BaseEditorFiltering.md#validateeditorvalue)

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

[`BaseEditorFiltering`](BaseEditorFiltering.md).[`registerClass`](BaseEditorFiltering.md#registerclass)
