[@serenity-is/corelib](../README.md) / FilterDisplayBar

# Class: FilterDisplayBar\<P\>

Defined in: [src/ui/filtering/filterdisplaybar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterdisplaybar.tsx)

A bar that displays the effective filter and lets users edit or reset it.

## Extends

- [`FilterWidgetBase`](FilterWidgetBase.md)\<`P`\>

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`[Symbol.typeInfo]`](FilterWidgetBase.md#symboltypeinfo)

## Methods

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Updates the display when the filter store changes.

#### Returns

`void`

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`filterStoreChanged`](FilterWidgetBase.md#filterstorechanged)

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the filter display bar contents.

#### Returns

`any`

The rendered content.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### createToolButton()

> `static` **createToolButton**(`opt`): [`ToolButton`](../interfaces/ToolButton.md)

Creates a toolbar button that opens the filter dialog.

#### Parameters

##### opt

`Partial`\<[`ToolButtonProps`](../interfaces/ToolButtonProps.md)\>

Tool button overrides.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)

Tool button definition.

## Inherited Members

From [`FilterWidgetBase`](FilterWidgetBase.md): [`constructor`](FilterWidgetBase.md#constructor), [`destroy`](FilterWidgetBase.md#destroy), [`get_store`](FilterWidgetBase.md#get_store), [`set_store`](FilterWidgetBase.md#set_store)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
