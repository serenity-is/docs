[@serenity-is/corelib](../README.md) / HtmlNoteContentEditor

# Class: HtmlNoteContentEditor\<P\>

Defined in: [src/ui/editors/htmlcontenteditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/htmlcontenteditor.tsx)

Html content editor variant for notes with limited toolbar options, e.g. undo redo and bold / italic / underline for now

## Extends

- [`HtmlContentEditor`](HtmlContentEditor.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`HtmlContentEditorOptions`](../interfaces/HtmlContentEditorOptions.md) = [`HtmlContentEditorOptions`](../interfaces/HtmlContentEditorOptions.md)

## Constructors

### Constructor

> **new HtmlNoteContentEditor**\<`P`\>(`props`): `HtmlNoteContentEditor`\<`P`\>

Creates an HTML content editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`HtmlNoteContentEditor`\<`P`\>

#### Overrides

[`HtmlContentEditor`](HtmlContentEditor.md).[`constructor`](HtmlContentEditor.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`HtmlContentEditor`](HtmlContentEditor.md).[`[Symbol.typeInfo]`](HtmlContentEditor.md#symboltypeinfo)

## Methods

### configureTiptapExtension()

> `protected` **configureTiptapExtension**(`extension`): `any`

Configures a Tiptap extension.

#### Parameters

##### extension

`any`

The extension to configure.

#### Returns

`any`

The configured extension.

#### Overrides

[`HtmlContentEditor`](HtmlContentEditor.md).[`configureTiptapExtension`](HtmlContentEditor.md#configuretiptapextension)

***

### getCKEditorConfig()

> `protected` **getCKEditorConfig**(): [`CKEditorConfig`](../interfaces/CKEditorConfig.md)

Returns the CKEditor configuration.

#### Returns

[`CKEditorConfig`](../interfaces/CKEditorConfig.md)

The CKEditor config.

#### Overrides

[`HtmlContentEditor`](HtmlContentEditor.md).[`getCKEditorConfig`](HtmlContentEditor.md#getckeditorconfig)

***

### getTiptapExtensions()

> `protected` **getTiptapExtensions**(`tiptap`): `any`[]

Returns the Tiptap extensions for this editor.

#### Parameters

##### tiptap

[`TiptapModule`](../interfaces/TiptapModule.md)

The Tiptap module.

#### Returns

`any`[]

The extensions.

#### Overrides

[`HtmlContentEditor`](HtmlContentEditor.md).[`getTiptapExtensions`](HtmlContentEditor.md#gettiptapextensions)

## Inherited Members

From [`HtmlContentEditor`](HtmlContentEditor.md): [`createTiptapToolbar`](HtmlContentEditor.md#createtiptaptoolbar), [`destroy`](HtmlContentEditor.md#destroy), [`domNode`](HtmlContentEditor.md#domnode), [`editorProvider`](HtmlContentEditor.md#editorprovider), [`get_readOnly`](HtmlContentEditor.md#get_readonly), [`get_value`](HtmlContentEditor.md#get_value), [`getCKEditorInstance`](HtmlContentEditor.md#getckeditorinstance), [`getCKEditorLanguage`](HtmlContentEditor.md#getckeditorlanguage), [`getConfig`](HtmlContentEditor.md#getconfig), [`getTiptapToolbarHidden`](HtmlContentEditor.md#gettiptaptoolbarhidden), [`handleCKEditorChange`](HtmlContentEditor.md#handleckeditorchange), [`handleCKInstanceReady`](HtmlContentEditor.md#handleckinstanceready), [`handleCKKey`](HtmlContentEditor.md#handleckkey), [`set_readOnly`](HtmlContentEditor.md#set_readonly), [`set_value`](HtmlContentEditor.md#set_value), [`value`](HtmlContentEditor.md#value), [`CKEditorBasePath`](HtmlContentEditor.md#ckeditorbasepath), [`CKEditorVer`](HtmlContentEditor.md#ckeditorver), [`createDefaultElement`](HtmlContentEditor.md#createdefaultelement), [`defaultEditorProvider`](HtmlContentEditor.md#defaulteditorprovider), [`defaultOptions`](HtmlContentEditor.md#defaultoptions), [`getCKEditorBasePath`](HtmlContentEditor.md#getckeditorbasepath), [`includeCKEditor`](HtmlContentEditor.md#includeckeditor), [`tiptapModule`](HtmlContentEditor.md#tiptapmodule)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
