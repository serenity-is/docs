[@serenity-is/corelib](../README.md) / EmailAddressEditor

# Class: EmailAddressEditor\<P\>

Defined in: [src/ui/editors/emailaddresseditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/emailaddresseditor.tsx)

An editor that renders an email address input.

## Extends

- [`StringEditor`](StringEditor.md)\<`P`\>

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new EmailAddressEditor**\<`P`\>(`props`): `EmailAddressEditor`\<`P`\>

Creates an email address editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`EmailAddressEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`StringEditor`](StringEditor.md).[`[Symbol.typeInfo]`](StringEditor.md#symboltypeinfo)

## Methods

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default text input element.

#### Returns

`HTMLInputElement`

The text input element.

#### Overrides

[`StringEditor`](StringEditor.md).[`createDefaultElement`](StringEditor.md#createdefaultelement)

## Inherited Members

From [`StringEditor`](StringEditor.md): [`domNode`](StringEditor.md#domnode), [`get_value`](StringEditor.md#get_value), [`set_value`](StringEditor.md#set_value), [`value`](StringEditor.md#value)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
