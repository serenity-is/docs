[@serenity-is/corelib](../README.md) / MultipleImageUploadEditor

# Class: MultipleImageUploadEditor\<P\>

Defined in: [src/ui/editors/uploadeditors.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx)

An editor that uploads and displays multiple images.

## Extends

- [`MultipleFileUploadEditor`](MultipleFileUploadEditor.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`ImageUploadEditorOptions`](../interfaces/ImageUploadEditorOptions.md) = [`ImageUploadEditorOptions`](../interfaces/ImageUploadEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new MultipleImageUploadEditor**\<`P`\>(`props`): `MultipleImageUploadEditor`\<`P`\>

Creates a multiple image upload editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`MultipleImageUploadEditor`\<`P`\>

#### Overrides

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`constructor`](MultipleFileUploadEditor.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`[Symbol.typeInfo]`](MultipleFileUploadEditor.md#symboltypeinfo)

## Methods

### getDefaultAllowNonImage()

> `protected` **getDefaultAllowNonImage**(): `boolean`

Whether non-image files are allowed.

#### Returns

`boolean`

False for multiple image editors.

#### Overrides

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getDefaultAllowNonImage`](MultipleFileUploadEditor.md#getdefaultallownonimage)

## Inherited Members

From [`MultipleFileUploadEditor`](MultipleFileUploadEditor.md): [`addFileButtonText`](MultipleFileUploadEditor.md#addfilebuttontext), [`chooseFile`](MultipleFileUploadEditor.md#choosefile), [`dropHint`](MultipleFileUploadEditor.md#drophint), [`dropHintDetail`](MultipleFileUploadEditor.md#drophintdetail), [`dropHintText`](MultipleFileUploadEditor.md#drophinttext), [`get_readOnly`](MultipleFileUploadEditor.md#get_readonly), [`get_required`](MultipleFileUploadEditor.md#get_required), [`get_value`](MultipleFileUploadEditor.md#get_value), [`getEditValue`](MultipleFileUploadEditor.md#geteditvalue), [`getToolButtons`](MultipleFileUploadEditor.md#gettoolbuttons), [`getUploadInputOptions`](MultipleFileUploadEditor.md#getuploadinputoptions), [`hiddenInput`](MultipleFileUploadEditor.md#hiddeninput), [`jsonEncodeValue`](MultipleFileUploadEditor.md#jsonencodevalue), [`populate`](MultipleFileUploadEditor.md#populate), [`progress`](MultipleFileUploadEditor.md#progress), [`removeFile`](MultipleFileUploadEditor.md#removefile), [`renderFileMenu`](MultipleFileUploadEditor.md#renderfilemenu), [`replaceFile`](MultipleFileUploadEditor.md#replacefile), [`set_readOnly`](MultipleFileUploadEditor.md#set_readonly), [`set_required`](MultipleFileUploadEditor.md#set_required), [`set_value`](MultipleFileUploadEditor.md#set_value), [`setEditValue`](MultipleFileUploadEditor.md#seteditvalue), [`updateInterface`](MultipleFileUploadEditor.md#updateinterface), [`useToolbar`](MultipleFileUploadEditor.md#usetoolbar), [`value`](MultipleFileUploadEditor.md#value), [`defaults`](MultipleFileUploadEditor.md#defaults)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
