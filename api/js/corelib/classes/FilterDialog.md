[@serenity-is/corelib](../README.md) / FilterDialog

# Class: FilterDialog\<P\>

Defined in: [src/ui/filtering/filterdialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterdialog.tsx)

A dialog that hosts a [FilterPanel](FilterPanel.md) for editing filters.

## Extends

- [`BaseDialog`](BaseDialog.md)\<`P`\>

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new FilterDialog**\<`P`\>(`props`): `FilterDialog`\<`P`\>

Creates a filter dialog.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props.

#### Returns

`FilterDialog`\<`P`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`constructor`](BaseDialog.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`[Symbol.typeInfo]`](BaseDialog.md#symboltypeinfo)

## Methods

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a dialog that defers its initialization (see Widget.isDeferredInit): its contents, and then what the
constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`deferredInit`](BaseDialog.md#deferredinit)

***

### get\_filterPanel()

> **get\_filterPanel**(): [`FilterPanel`](FilterPanel.md)

Returns the filter panel.

#### Returns

[`FilterPanel`](FilterPanel.md)

The filter panel.

***

### getDialogButtons()

> `protected` **getDialogButtons**(): [`DialogButton`](../interfaces/DialogButton.md)[]

Returns the dialog buttons.

#### Returns

[`DialogButton`](../interfaces/DialogButton.md)[]

Dialog button definitions.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getDialogButtons`](BaseDialog.md#getdialogbuttons)

***

### getDialogOptions()

> `protected` **getDialogOptions**(): [`DialogOptions`](../interfaces/DialogOptions.md)

Returns the dialog options.

#### Returns

[`DialogOptions`](../interfaces/DialogOptions.md)

Dialog options.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getDialogOptions`](BaseDialog.md#getdialogoptions)

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the dialog contents with the filter panel.

#### Returns

`any`

The rendered content.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

## Inherited Members

From [`BaseDialog`](BaseDialog.md): [`addCssClass`](BaseDialog.md#addcssclass), [`arrange`](BaseDialog.md#arrange), [`autoDisposeWindow`](BaseDialog.md#autodisposewindow), [`destroy`](BaseDialog.md#destroy), [`dialog`](BaseDialog.md#dialog), [`dialogClose`](BaseDialog.md#dialogclose), [`dialogOpen`](BaseDialog.md#dialogopen), [`dialogTitle`](BaseDialog.md#dialogtitle), [`footerTools`](BaseDialog.md#footertools), [`getInitialDialogTitle`](BaseDialog.md#getinitialdialogtitle), [`getPreferPanel`](BaseDialog.md#getpreferpanel), [`getSidePane`](BaseDialog.md#getsidepane), [`getToolbarButtons`](BaseDialog.md#gettoolbarbuttons), [`getValidatorOptions`](BaseDialog.md#getvalidatoroptions), [`handleResponsive`](BaseDialog.md#handleresponsive), [`initDialog`](BaseDialog.md#initdialog), [`initTabs`](BaseDialog.md#inittabs), [`initToolbar`](BaseDialog.md#inittoolbar), [`initUIDialog`](BaseDialog.md#inituidialog), [`initValidator`](BaseDialog.md#initvalidator), [`isStaticPanel`](BaseDialog.md#isstaticpanel), [`onAfterInit`](BaseDialog.md#onafterinit), [`onClose`](BaseDialog.md#onclose), [`onDialogClose`](BaseDialog.md#ondialogclose), [`onDialogOpen`](BaseDialog.md#ondialogopen), [`onOpen`](BaseDialog.md#onopen), [`placeButtons`](BaseDialog.md#placebuttons), [`placeSidePane`](BaseDialog.md#placesidepane), [`raiseAfterInit`](BaseDialog.md#raiseafterinit), [`resetValidation`](BaseDialog.md#resetvalidation), [`setSubtitle`](BaseDialog.md#setsubtitle), [`sidePane`](BaseDialog.md#sidepane), [`tabs`](BaseDialog.md#tabs), [`toolbar`](BaseDialog.md#toolbar), [`useButtonPlacement`](BaseDialog.md#usebuttonplacement), [`validateForm`](BaseDialog.md#validateform), [`validator`](BaseDialog.md#validator), [`createDefaultElement`](BaseDialog.md#createdefaultelement), [`onAfterInit`](BaseDialog.md#onafterinit-1)

From [`Widget`](Widget.md): [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
