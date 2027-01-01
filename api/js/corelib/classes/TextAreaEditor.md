[@serenity-is/corelib](../README.md) / TextAreaEditor

# Class: TextAreaEditor\<P\>

Defined in: [src/ui/editors/textareaeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/textareaeditor.ts)

An editor that renders a textarea for multi-line string values.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`TextAreaEditorOptions`](../interfaces/TextAreaEditorOptions.md) = [`TextAreaEditorOptions`](../interfaces/TextAreaEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new TextAreaEditor**\<`P`\>(`props`): `TextAreaEditor`\<`P`\>

Creates a textarea editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`TextAreaEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `string`

Returns the current textarea value.

##### Returns

`string`

The value.

#### Set Signature

> **set** **value**(`value`): `void`

Sets the textarea value.

##### Parameters

###### value

`string`

The textarea value to set.

## Methods

### get\_value()

> `protected` **get\_value**(): `string`

Returns the current textarea value.

#### Returns

`string`

The value.

***

### set\_value()

> `protected` **set\_value**(`value`): `void`

Sets the textarea value.

#### Parameters

##### value

`string`

The textarea value to set.

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLTextAreaElement`

Creates the default textarea element.

#### Returns

`HTMLTextAreaElement`

The textarea element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
