[@serenity-is/corelib](../README.md) / ImageUploadEditor

# Class: ImageUploadEditor\<P\>

Defined in: [src/ui/editors/uploadeditors.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx)

An editor that uploads and displays a single image.

## Extends

- [`FileUploadEditor`](FileUploadEditor.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`ImageUploadEditorOptions`](../interfaces/ImageUploadEditorOptions.md) = [`ImageUploadEditorOptions`](../interfaces/ImageUploadEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new ImageUploadEditor**\<`P`\>(`props`): `ImageUploadEditor`\<`P`\>

Creates an image upload editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`ImageUploadEditor`\<`P`\>

#### Overrides

[`FileUploadEditor`](FileUploadEditor.md).[`constructor`](FileUploadEditor.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`FileUploadEditor`](FileUploadEditor.md).[`[Symbol.typeInfo]`](FileUploadEditor.md#symboltypeinfo)

## Methods

### getDefaultAllowNonImage()

> `protected` **getDefaultAllowNonImage**(): `boolean`

Whether non-image files are allowed.

#### Returns

`boolean`

False for image editors.

#### Overrides

[`FileUploadEditor`](FileUploadEditor.md).[`getDefaultAllowNonImage`](FileUploadEditor.md#getdefaultallownonimage)

## Inherited Members

From [`FileUploadEditor`](FileUploadEditor.md): [`addFileButtonText`](FileUploadEditor.md#addfilebuttontext), [`chooseFile`](FileUploadEditor.md#choosefile), [`compact`](FileUploadEditor.md#compact), [`dropHint`](FileUploadEditor.md#drophint), [`dropHintDetail`](FileUploadEditor.md#drophintdetail), [`dropHintText`](FileUploadEditor.md#drophinttext), [`entity`](FileUploadEditor.md#entity), [`fileSymbols`](FileUploadEditor.md#filesymbols), [`get_readOnly`](FileUploadEditor.md#get_readonly), [`get_required`](FileUploadEditor.md#get_required), [`get_value`](FileUploadEditor.md#get_value), [`getEditValue`](FileUploadEditor.md#geteditvalue), [`getToolButtons`](FileUploadEditor.md#gettoolbuttons), [`getUploadInputOptions`](FileUploadEditor.md#getuploadinputoptions), [`hiddenInput`](FileUploadEditor.md#hiddeninput), [`populate`](FileUploadEditor.md#populate), [`progress`](FileUploadEditor.md#progress), [`removeFile`](FileUploadEditor.md#removefile), [`renderFileMenu`](FileUploadEditor.md#renderfilemenu), [`set_readOnly`](FileUploadEditor.md#set_readonly), [`set_required`](FileUploadEditor.md#set_required), [`set_value`](FileUploadEditor.md#set_value), [`setEditValue`](FileUploadEditor.md#seteditvalue), [`toolbar`](FileUploadEditor.md#toolbar), [`updateInterface`](FileUploadEditor.md#updateinterface), [`uploadInput`](FileUploadEditor.md#uploadinput), [`useToolbar`](FileUploadEditor.md#usetoolbar), [`value`](FileUploadEditor.md#value), [`defaults`](FileUploadEditor.md#defaults)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
