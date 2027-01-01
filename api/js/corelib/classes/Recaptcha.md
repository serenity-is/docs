[@serenity-is/corelib](../README.md) / Recaptcha

# Class: Recaptcha\<P\>

Defined in: [src/ui/editors/recaptcha.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/recaptcha.ts)

An editor that renders a Google reCAPTCHA widget and validates its response.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Implements

- [`IStringValue`](IStringValue.md)

## Type Parameters

### P

`P` *extends* [`RecaptchaOptions`](../interfaces/RecaptchaOptions.md) = [`RecaptchaOptions`](../interfaces/RecaptchaOptions.md)

Widget props type.

## Constructors

### Constructor

> **new Recaptcha**\<`P`\>(`props`): `Recaptcha`\<`P`\>

Creates a reCAPTCHA editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`Recaptcha`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IStringValue`](IStringValue.md).[`[Symbol.typeInfo]`](IStringValue.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Methods

### get\_value()

> **get\_value**(): `string`

Returns the reCAPTCHA response token.

#### Returns

`string`

The response value.

#### Implementation of

[`IStringValue`](IStringValue.md).[`get_value`](IStringValue.md#get_value)

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the reCAPTCHA value; ignored as it is managed by the widget.

#### Parameters

##### value

`string`

The value to set.

#### Returns

`void`

#### Implementation of

[`IStringValue`](IStringValue.md).[`set_value`](IStringValue.md#set_value)

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
