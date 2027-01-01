[@serenity-is/corelib](../README.md) / MaskedEditor

# Class: MaskedEditor\<P\>

Defined in: [src/ui/editors/maskededitor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/maskededitor.tsx)

An editor that applies a mask to the input using the jQuery masked input plugin.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`MaskedEditorOptions`](../interfaces/MaskedEditorOptions.md) = [`MaskedEditorOptions`](../interfaces/MaskedEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new MaskedEditor**\<`P`\>(`props`): `MaskedEditor`\<`P`\>

Creates a masked editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`MaskedEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLInputElement`

The text input element that backs the editor.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `string`

Returns the current masked value.

##### Returns

`string`

The input value.

#### Set Signature

> **set** **value**(`value`): `void`

Sets the masked value.

##### Parameters

###### value

`string`

The masked string to set.

## Methods

### get\_value()

> `protected` **get\_value**(): `string`

Returns the current masked value.

#### Returns

`string`

The input value.

***

### set\_value()

> `protected` **set\_value**(`value`): `void`

Sets the masked value.

#### Parameters

##### value

`string`

The masked string to set.

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default text input element.

#### Returns

`HTMLInputElement`

The text input element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
