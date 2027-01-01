[@serenity-is/corelib](../README.md) / RadioButtonEditor

# Class: RadioButtonEditor\<P\>

Defined in: [src/ui/editors/radiobuttoneditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/radiobuttoneditor.tsx)

An editor that renders a set of radio buttons for enum or lookup values.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Implements

- [`IReadOnly`](IReadOnly.md)
- [`IValidateRequired`](IValidateRequired.md)

## Type Parameters

### P

`P` *extends* [`RadioButtonEditorOptions`](../interfaces/RadioButtonEditorOptions.md) = [`RadioButtonEditorOptions`](../interfaces/RadioButtonEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new RadioButtonEditor**\<`P`\>(`props`): `RadioButtonEditor`\<`P`\>

Creates a radio button editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`RadioButtonEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`[Symbol.typeInfo]`](IReadOnly.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `string`

Returns the currently selected radio value.

##### Returns

`string`

The selected value.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the selected radio value.

##### Parameters

###### v

`string`

## Methods

### addRadio()

> `protected` **addRadio**(`value`, `text`): `void`

Adds a radio button for the given value and text.

#### Parameters

##### value

`string`

The radio value.

##### text

`string`

The display text.

#### Returns

`void`

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### get\_required()

> **get\_required**(): `boolean`

Gets whether one of the radios must be selected.

#### Returns

`boolean`

True if it is required.

#### Implementation of

[`IValidateRequired`](IValidateRequired.md).[`get_required`](IValidateRequired.md#get_required)

***

### get\_value()

> **get\_value**(): `string`

Returns the currently selected radio value.

#### Returns

`string`

The selected value.

***

### getEnumValues()

> `protected` **getEnumValues**(`enumType`): `any`[]

Returns the enum values for the given enum type.

#### Parameters

##### enumType

`any`

The enum type.

#### Returns

`any`[]

The enum values.

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`set_readOnly`](IReadOnly.md#set_readonly)

***

### set\_required()

> **set\_required**(`value`): `void`

Sets whether one of the radios must be selected.

#### Parameters

##### value

`boolean`

True if it is required.

#### Returns

`void`

#### Implementation of

[`IValidateRequired`](IValidateRequired.md).[`set_required`](IValidateRequired.md#set_required)

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the selected radio value.

#### Parameters

##### value

`string`

The value to select.

#### Returns

`void`

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
