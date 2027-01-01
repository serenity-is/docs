[@serenity-is/corelib](../README.md) / HtmlContentEditor

# Class: HtmlContentEditor\<P\>

Defined in: [src/ui/editors/htmlcontenteditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/htmlcontenteditor.tsx)

An editor that renders rich HTML content using CKEditor or Tiptap.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Extended by

- [`HtmlNoteContentEditor`](HtmlNoteContentEditor.md)
- [`HtmlReportContentEditor`](HtmlReportContentEditor.md)

## Implements

- [`IStringValue`](IStringValue.md)
- [`IReadOnly`](IReadOnly.md)

## Type Parameters

### P

`P` *extends* [`HtmlContentEditorOptions`](../interfaces/HtmlContentEditorOptions.md) = [`HtmlContentEditorOptions`](../interfaces/HtmlContentEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new HtmlContentEditor**\<`P`\>(`props`): `HtmlContentEditor`\<`P`\>

Creates an HTML content editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`HtmlContentEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLTextAreaElement`

The DOM node this widget is bound to.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IStringValue`](IStringValue.md).[`[Symbol.typeInfo]`](IStringValue.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

***

### CKEditorBasePath

> `static` **CKEditorBasePath**: `string`

Base path for CKEditor assets.

***

### CKEditorVer

> `static` **CKEditorVer**: `string` = `"4.22.1"`

CKEditor version to load.

***

### defaultEditorProvider

> `static` **defaultEditorProvider**: [`HtmlContentEditorProvider`](../type-aliases/HtmlContentEditorProvider.md)

Default editor provider.

***

### defaultOptions

> `readonly` `static` **defaultOptions**: `Partial`\<[`HtmlContentEditorOptions`](../interfaces/HtmlContentEditorOptions.md)\> = `{}`

Default options for the editor.

***

### tiptapModule

> `static` **tiptapModule**: [`TiptapModule`](../interfaces/TiptapModule.md) \| (() => [`TiptapModule`](../interfaces/TiptapModule.md) \| `Promise`\<[`TiptapModule`](../interfaces/TiptapModule.md)\>)

The Tiptap module loader.

## Accessors

### editorProvider

#### Get Signature

> **get** **editorProvider**(): [`HtmlContentEditorProvider`](../type-aliases/HtmlContentEditorProvider.md)

Returns the active editor provider.

##### Returns

[`HtmlContentEditorProvider`](../type-aliases/HtmlContentEditorProvider.md)

The editor provider.

***

### value

#### Get Signature

> **get** **value**(): `string`

Returns the current HTML value.

##### Returns

`string`

The HTML value.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the HTML value.

##### Parameters

###### v

`string`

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

***

### createTiptapToolbar()

> `protected` **createTiptapToolbar**(`editor`, `hidden`): `HTMLElement`

Creates the Tiptap toolbar.

#### Parameters

##### editor

`any`

The Tiptap editor.

##### hidden

[`TiptapToolbarHiddenOption`](../interfaces/TiptapToolbarHiddenOption.md)

Hidden toolbar options.

#### Returns

`HTMLElement`

The toolbar element.

***

### destroy()

> **destroy**(): `void`

Cleans up the editor instance.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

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

### get\_value()

> **get\_value**(): `string`

Returns the current HTML value. It is the value that was set, and not the one the rich text editor makes of it,
until the content is edited, so that a form that is only opened has no changes.

#### Returns

`string`

The HTML value.

#### Implementation of

[`IStringValue`](IStringValue.md).[`get_value`](IStringValue.md#get_value)

***

### getCKEditorConfig()

> `protected` **getCKEditorConfig**(): [`CKEditorConfig`](../interfaces/CKEditorConfig.md)

Returns the CKEditor configuration.

#### Returns

[`CKEditorConfig`](../interfaces/CKEditorConfig.md)

The CKEditor config.

***

### getCKEditorInstance()

> `protected` **getCKEditorInstance**(): `any`

Returns the CKEditor instance for this editor.

#### Returns

`any`

The CKEditor instance.

***

### getCKEditorLanguage()

> `protected` **getCKEditorLanguage**(): `string`

Returns the CKEditor language code.

#### Returns

`string`

The language code.

***

### getConfig()

> `protected` **getConfig**(): [`CKEditorConfig`](../interfaces/CKEditorConfig.md)

[DEPRECATED] Override and use getCKEditorConfig()

#### Returns

[`CKEditorConfig`](../interfaces/CKEditorConfig.md)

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

***

### getTiptapToolbarHidden()

> `protected` **getTiptapToolbarHidden**(`editor`): [`TiptapToolbarHiddenOption`](../interfaces/TiptapToolbarHiddenOption.md)

Returns the hidden Tiptap toolbar options.

#### Parameters

##### editor

`any`

The Tiptap editor.

#### Returns

[`TiptapToolbarHiddenOption`](../interfaces/TiptapToolbarHiddenOption.md)

The hidden options.

***

### handleCKEditorChange()

> `protected` **handleCKEditorChange**(`e`): `void`

Handles the CKEditor change event.

#### Parameters

##### e

`any`

The CKEditor event.

#### Returns

`void`

***

### handleCKInstanceReady()

> `protected` **handleCKInstanceReady**(`x`): `void`

Handles the CKEditor instance-ready event.

#### Parameters

##### x

`any`

The CKEditor event.

#### Returns

`void`

***

### handleCKKey()

> `protected` **handleCKKey**(`e`): `void`

Handles the CKEditor key event.

#### Parameters

##### e

`any`

The CKEditor event.

#### Returns

`void`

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

### set\_value()

> **set\_value**(`value`): `void`

Sets the HTML value.

#### Parameters

##### value

`string`

The HTML value to set.

#### Returns

`void`

#### Implementation of

[`IStringValue`](IStringValue.md).[`set_value`](IStringValue.md#set_value)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLTextAreaElement`

Creates the default DOM element for a widget.

#### Returns

`HTMLTextAreaElement`

A new `div` element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

***

### getCKEditorBasePath()

> `static` **getCKEditorBasePath**(): `string`

Returns the base path for CKEditor assets.

#### Returns

`string`

The base path.

***

### includeCKEditor()

> `static` **includeCKEditor**(`then`): `void`

Includes the CKEditor script and invokes the callback when loaded.

#### Parameters

##### then

() => `void`

Callback invoked when CKEditor is available.

#### Returns

`void`

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
