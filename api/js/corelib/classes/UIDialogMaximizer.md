[@serenity-is/corelib](../README.md) / UIDialogMaximizer

# Class: UIDialogMaximizer

Defined in: [src/ui/dialogs/dialogextensions.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogextensions.ts)

Adds maximize / restore functionality to a jQuery UI dialog.
Ported from the jquery.dialogextend plugin, converted from a jQuery UI widget
into a plain class. Requires jQuery UI dialogs; it throws an error without them.

## Extends

- [`Widget`](Widget.md)\<[`UIDialogMaximizerProps`](../interfaces/UIDialogMaximizerProps.md)\>

## Constructors

### Constructor

> **new UIDialogMaximizer**(`props`): `UIDialogMaximizer`

Creates a maximizer for the dialog containing the given element.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<[`UIDialogMaximizerProps`](../interfaces/UIDialogMaximizerProps.md)\>

Widget props including the dialog element.

#### Returns

`UIDialogMaximizer`

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

***

### defaults

> `readonly` `static` **defaults**: [`UIDialogMaximizerProps`](../interfaces/UIDialogMaximizerProps.md)

Default options for the maximizer.

## Accessors

### isMaximized

#### Get Signature

> **get** **isMaximized**(): `boolean`

Returns the current state, e.g. "normal" or "maximized".

##### Returns

`boolean`

True when the dialog is maximized.

## Methods

### maximize()

> **maximize**(): `void`

Maximizes the dialog to fill the window.

#### Returns

`void`

***

### restore()

> **restore**(): `void`

Restores the dialog to its previous size and position.

#### Returns

`void`

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
