[@serenity-is/corelib](../README.md) / EditorWidget

# Class: EditorWidget\<P\>

Defined in: [src/ui/editors/editorwidget.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/editorwidget.ts)

Base class for editor widgets, providing read-only handling.

## Extends

- [`Widget`](Widget.md)\<[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>\>

## Extended by

- [`BooleanEditor`](BooleanEditor.md)
- [`ComboboxEditor`](ComboboxEditor.md)
- [`DateEditor`](DateEditor.md)
- [`DateTimeEditor`](DateTimeEditor.md)
- [`DecimalEditor`](DecimalEditor.md)
- [`EmailEditor`](EmailEditor.md)
- [`FileUploadEditor`](FileUploadEditor.md)
- [`HtmlContentEditor`](HtmlContentEditor.md)
- [`Int64Editor`](Int64Editor.md)
- [`IntegerEditor`](IntegerEditor.md)
- [`MaskedEditor`](MaskedEditor.md)
- [`MultipleFileUploadEditor`](MultipleFileUploadEditor.md)
- [`RadioButtonEditor`](RadioButtonEditor.md)
- [`Recaptcha`](Recaptcha.md)
- [`StringEditor`](StringEditor.md)
- [`TextAreaEditor`](TextAreaEditor.md)
- [`TimeEditorBase`](TimeEditorBase.md)

## Type Parameters

### P

`P`

Widget props type.

## Constructors

### Constructor

> **new EditorWidget**\<`P`\>(`props`): `EditorWidget`\<`P`\>

Creates an editor widget.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`EditorWidget`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

## Accessors

### readOnly

#### Get Signature

> **get** **readOnly**(): `boolean`

Returns whether the editor is read-only.

##### Returns

`boolean`

True when read-only.

#### Set Signature

> **set** **readOnly**(`value`): `void`

Sets whether the editor is read-only.

##### Parameters

###### value

`boolean`

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
