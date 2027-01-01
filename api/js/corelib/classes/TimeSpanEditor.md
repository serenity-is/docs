[@serenity-is/corelib](../README.md) / TimeSpanEditor

# Class: TimeSpanEditor\<P\>

Defined in: [src/ui/editors/timeeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts)

This editor is for TimeSpan fields. It uses a string value in the format "HH:mm".

## Extends

- [`TimeEditorBase`](TimeEditorBase.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`TimeSpanEditorOptions`](../interfaces/TimeSpanEditorOptions.md) = [`TimeSpanEditorOptions`](../interfaces/TimeSpanEditorOptions.md)

## Constructors

### Constructor

> **new TimeSpanEditor**\<`P`\>(`props`): `TimeSpanEditor`\<`P`\>

Creates a time span editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`TimeSpanEditor`\<`P`\>

#### Overrides

[`TimeEditorBase`](TimeEditorBase.md).[`constructor`](TimeEditorBase.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`TimeEditorBase`](TimeEditorBase.md).[`[Symbol.typeInfo]`](TimeEditorBase.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `string`

Returns the current time span value.

##### Returns

`string`

The value in "HH:mm" format.

#### Set Signature

> **set** **value**(`value`): `void`

Sets the time span value.

##### Parameters

###### value

`string`

The time span string to set.

## Methods

### get\_value()

> `protected` **get\_value**(): `string`

Returns the current time span value.

#### Returns

`string`

The value in "HH:mm" format.

***

### set\_value()

> `protected` **set\_value**(`value`): `void`

Sets the time span value.

#### Parameters

##### value

`string`

The time span value to set.

#### Returns

`void`

## Inherited Members

From [`TimeEditorBase`](TimeEditorBase.md): [`clearTime`](TimeEditorBase.md#cleartime), [`domNode`](TimeEditorBase.md#domnode), [`get_readOnly`](TimeEditorBase.md#get_readonly), [`getShownValue`](TimeEditorBase.md#getshownvalue), [`hour`](TimeEditorBase.md#hour), [`hourAndMin`](TimeEditorBase.md#hourandmin), [`minute`](TimeEditorBase.md#minute), [`minutes`](TimeEditorBase.md#minutes), [`set_readOnly`](TimeEditorBase.md#set_readonly), [`setShownValue`](TimeEditorBase.md#setshownvalue), [`showTime`](TimeEditorBase.md#showtime), [`createDefaultElement`](TimeEditorBase.md#createdefaultelement)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
