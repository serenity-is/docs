[@serenity-is/corelib](../README.md) / PropertyDialog

# Class: PropertyDialog\<TItem, P\>

Defined in: [src/ui/dialogs/propertydialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/propertydialog.tsx)

A dialog that edits a single entity's properties using a property grid,
with OK/Cancel buttons and optional static panel behavior.

## Extends

- [`BaseDialog`](BaseDialog.md)\<`P`\>

## Type Parameters

### TItem

`TItem`

Entity row type.

### P

`P`

Widget props type.

## Constructors

### Constructor

> **new PropertyDialog**\<`TItem`, `P`\>(`props?`): `PropertyDialog`\<`TItem`, `P`\>

Creates a property dialog and loads property items.

#### Parameters

##### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to the base dialog.

#### Returns

`PropertyDialog`\<`TItem`, `P`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`constructor`](BaseDialog.md#constructor)

## Properties

### propertyGrid

> `protected` **propertyGrid**: [`PropertyGrid`](PropertyGrid.md)

***

### propertyItemsData

> `protected` **propertyItemsData**: [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`[Symbol.typeInfo]`](BaseDialog.md#symboltypeinfo)

## Accessors

### entity

#### Get Signature

> **get** **entity**(): `TItem`

Returns the current entity.

##### Returns

`TItem`

The entity.

#### Set Signature

> **set** `protected` **entity**(`value`): `void`

Sets the current entity.

##### Parameters

###### value

`TItem`

***

### entityId

#### Get Signature

> **get** **entityId**(): `any`

Returns the current entity id.

##### Returns

`any`

The entity id.

#### Set Signature

> **set** `protected` **entityId**(`value`): `void`

Sets the current entity id.

##### Parameters

###### value

`any`

## Methods

### afterInit()

> `protected` **afterInit**(): `void` \| `PromiseLike`\<`void`\>

Hook invoked after the dialog is initialized, which may be async in a dialog that defers its initialization, see
[Widget.isDeferredInit](Widget.md#isdeferredinit).

#### Returns

`void` \| `PromiseLike`\<`void`\>

***

### cancelClick()

> `protected` **cancelClick**(): `void`

Closes the dialog with a cancel result.

#### Returns

`void`

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a dialog that defers its initialization (see [Widget.isDeferredInit](Widget.md#isdeferredinit)): its form, with the property items it
loads asynchronously, and then [afterInit](#afterinit), either of which may be async.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`deferredInit`](BaseDialog.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Cleans up the property grid and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`destroy`](BaseDialog.md#destroy)

***

### getDialogButtons()

> `protected` **getDialogButtons**(): [`DialogButton`](../interfaces/DialogButton.md)[]

Returns the dialog buttons; static panels have none.

#### Returns

[`DialogButton`](../interfaces/DialogButton.md)[]

Dialog button definitions.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getDialogButtons`](BaseDialog.md#getdialogbuttons)

***

### getDialogOptions()

> `protected` **getDialogOptions**(): [`DialogOptions`](../interfaces/DialogOptions.md)

Returns the dialog options with a narrower width.

#### Returns

[`DialogOptions`](../interfaces/DialogOptions.md)

Dialog options.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getDialogOptions`](BaseDialog.md#getdialogoptions)

***

### getFormKey()

> `protected` **getFormKey**(): `string`

Returns the form key derived from the dialog class name.

#### Returns

`string`

The form key.

***

### getPropertyGridOptions()

> `protected` **getPropertyGridOptions**(): [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Returns the options for the property grid.

#### Returns

[`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Property grid options.

***

### getPropertyItems()

> `protected` **getPropertyItems**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Returns the property items for this dialog.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The property items.

***

### getPropertyItemsData()

> `protected` **getPropertyItemsData**(): [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Loads the property items data, either from script data or local items.

#### Returns

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

The property items data.

***

### getPropertyItemsDataAsync()

> `protected` **getPropertyItemsDataAsync**(): `Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

Asynchronously loads the property items data, which a dialog that defers its initialization uses. A subclass that
gives its items by overriding only the sync [getPropertyItemsData](#getpropertyitemsdata), or [getPropertyItems](#getpropertyitems) without a
script to load, gets them here too, as the sync loader would.

#### Returns

`Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

A promise resolving to the property items data.

***

### getSaveEntity()

> `protected` **getSaveEntity**(): `TItem`

Returns the entity populated from the property grid.

#### Returns

`TItem`

The saved entity.

***

### initPropertyGrid()

> `protected` **initPropertyGrid**(): `void`

Initializes the property grid from the PropertyGrid element.

#### Returns

`void`

***

### isClosable()

> `protected` **isClosable**(): `boolean`

Whether the dialog can be closed; false for static panels.

#### Returns

`boolean`

True when the dialog is closable.

***

### isStatic()

> `protected` **isStatic**(): `boolean`

Whether the dialog renders as a static (non-closable) panel.

#### Returns

`boolean`

True when static.

***

### loadInitialEntity()

> `protected` **loadInitialEntity**(): `void`

Loads an empty entity into the property grid.

#### Returns

`void`

***

### okClick()

> `protected` **okClick**(): `void`

Handles the OK button click, validating before saving.

#### Returns

`void`

***

### okClickValidated()

> `protected` **okClickValidated**(): `void`

Closes the dialog with an OK result after validation passes.

#### Returns

`void`

***

### propertyItemsReady()

> `protected` **propertyItemsReady**(`itemsData`): `void` \| `PromiseLike`\<`void`\>

Called once property items are available; initializes the property grid and loads the initial entity.

#### Parameters

##### itemsData

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Property items data.

#### Returns

`void` \| `PromiseLike`\<`void`\>

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the dialog contents with a form and property grid.

#### Returns

`any`

The rendered content.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### updateTitle()

> `protected` **updateTitle**(): `void`

Hook for subclasses to update the dialog title.

#### Returns

`void`

***

### ~~useAsync()~~

> `protected` **useAsync**(): `boolean`

Whether property items should be loaded asynchronously.

#### Returns

`boolean`

True when async loading is used; false by default.

#### Deprecated

Defer the initialization instead, see [Widget.isDeferredInit](Widget.md#isdeferredinit), which loads them asynchronously and waits for
them.

***

### validateBeforeSave()

> `protected` **validateBeforeSave**(): `boolean`

Validates the form before saving.

#### Returns

`boolean`

True when the form is valid.

## Inherited Members

From [`BaseDialog`](BaseDialog.md): [`addCssClass`](BaseDialog.md#addcssclass), [`arrange`](BaseDialog.md#arrange), [`autoDisposeWindow`](BaseDialog.md#autodisposewindow), [`dialog`](BaseDialog.md#dialog), [`dialogClose`](BaseDialog.md#dialogclose), [`dialogOpen`](BaseDialog.md#dialogopen), [`dialogTitle`](BaseDialog.md#dialogtitle), [`footerTools`](BaseDialog.md#footertools), [`getInitialDialogTitle`](BaseDialog.md#getinitialdialogtitle), [`getPreferPanel`](BaseDialog.md#getpreferpanel), [`getSidePane`](BaseDialog.md#getsidepane), [`getToolbarButtons`](BaseDialog.md#gettoolbarbuttons), [`getValidatorOptions`](BaseDialog.md#getvalidatoroptions), [`handleResponsive`](BaseDialog.md#handleresponsive), [`initDialog`](BaseDialog.md#initdialog), [`initTabs`](BaseDialog.md#inittabs), [`initToolbar`](BaseDialog.md#inittoolbar), [`initUIDialog`](BaseDialog.md#inituidialog), [`initValidator`](BaseDialog.md#initvalidator), [`isStaticPanel`](BaseDialog.md#isstaticpanel), [`onAfterInit`](BaseDialog.md#onafterinit), [`onClose`](BaseDialog.md#onclose), [`onDialogClose`](BaseDialog.md#ondialogclose), [`onDialogOpen`](BaseDialog.md#ondialogopen), [`onOpen`](BaseDialog.md#onopen), [`placeButtons`](BaseDialog.md#placebuttons), [`placeSidePane`](BaseDialog.md#placesidepane), [`raiseAfterInit`](BaseDialog.md#raiseafterinit), [`resetValidation`](BaseDialog.md#resetvalidation), [`setSubtitle`](BaseDialog.md#setsubtitle), [`sidePane`](BaseDialog.md#sidepane), [`tabs`](BaseDialog.md#tabs), [`toolbar`](BaseDialog.md#toolbar), [`useButtonPlacement`](BaseDialog.md#usebuttonplacement), [`validateForm`](BaseDialog.md#validateform), [`validator`](BaseDialog.md#validator), [`createDefaultElement`](BaseDialog.md#createdefaultelement), [`onAfterInit`](BaseDialog.md#onafterinit-1)

From [`Widget`](Widget.md): [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
