[@serenity-is/corelib](../README.md) / PropertyPanel

# Class: PropertyPanel\<TItem, P\>

Defined in: [src/ui/widgets/propertypanel.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertypanel.ts)

A panel that hosts a [PropertyGrid](PropertyGrid.md) for editing an entity, providing
load/save of the entity and its id, and deriving form options from the
panel's type name.

## Extends

- [`BasePanel`](BasePanel.md)\<`P`\>

## Type Parameters

### TItem

`TItem`

The entity type edited by the panel.

### P

`P`

Widget props type.

## Constructors

### Constructor

> **new PropertyPanel**\<`TItem`, `P`\>(`props`): `PropertyPanel`\<`TItem`, `P`\>

Creates a property panel, initializing the property grid and loading the
initial (empty) entity.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to [BasePanel](BasePanel.md).

#### Returns

`PropertyPanel`\<`TItem`, `P`\>

#### Overrides

[`BasePanel`](BasePanel.md).[`constructor`](BasePanel.md#constructor)

## Properties

### propertyGrid

> `protected` **propertyGrid**: [`PropertyGrid`](PropertyGrid.md)

The property grid hosted by this panel.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BasePanel`](BasePanel.md).[`[Symbol.typeInfo]`](BasePanel.md#symboltypeinfo)

## Accessors

### entity

#### Get Signature

> **get** **entity**(): `TItem`

Gets the entity currently loaded in the panel.

##### Returns

`TItem`

#### Set Signature

> **set** `protected` **entity**(`value`): `void`

Sets the entity loaded in the panel.

##### Parameters

###### value

`TItem`

The entity to set; null is replaced with an empty object.

***

### entityId

#### Get Signature

> **get** **entityId**(): `any`

Gets the id of the entity currently loaded in the panel.

##### Returns

`any`

#### Set Signature

> **set** `protected` **entityId**(`value`): `void`

Sets the id of the entity loaded in the panel.

##### Parameters

###### value

`any`

The entity id to set.

## Methods

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a panel that defers its initialization (see Widget.isDeferredInit): what the base panel does, its form
loaded asynchronously unless it is loaded already, and then what the constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`BasePanel`](BasePanel.md).[`deferredInit`](BasePanel.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Destroys the property grid and validator, then delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`BasePanel`](BasePanel.md).[`destroy`](BasePanel.md#destroy)

***

### getFormKey()

> `protected` **getFormKey**(): `string`

Returns the form key derived from the panel's type name, used to look up
the form definition and local text prefix.

#### Returns

`string`

The form key (e.g. "MyPanel" for "MyModule.MyPanel").

***

### getPropertyGridOptions()

> `protected` **getPropertyGridOptions**(): [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Returns the options used to configure the property grid.

#### Returns

[`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

The property grid options.

***

### getPropertyItems()

> `protected` **getPropertyItems**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Returns the property items for the panel's form.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The property items to render.

***

### getSaveEntity()

> `protected` **getSaveEntity**(): `TItem`

Saves the current editor values into a new entity object.

#### Returns

`TItem`

The saved entity.

***

### initPropertyGrid()

> `protected` **initPropertyGrid**(): `void`

Initializes the property grid from the `PropertyGrid` div, if present.

#### Returns

`void`

***

### loadInitialEntity()

> `protected` **loadInitialEntity**(): `void`

Loads an empty entity into the property grid.

#### Returns

`void`

***

### validateBeforeSave()

> `protected` **validateBeforeSave**(): `boolean`

Validates the form before saving.

#### Returns

`boolean`

True if the form is valid.

## Inherited Members

From [`BasePanel`](BasePanel.md): [`arrange`](BasePanel.md#arrange), [`getToolbarButtons`](BasePanel.md#gettoolbarbuttons), [`getValidatorOptions`](BasePanel.md#getvalidatoroptions), [`initTabs`](BasePanel.md#inittabs), [`initToolbar`](BasePanel.md#inittoolbar), [`initValidator`](BasePanel.md#initvalidator), [`isPanel`](BasePanel.md#ispanel), [`resetValidation`](BasePanel.md#resetvalidation), [`responsive`](BasePanel.md#responsive), [`tabs`](BasePanel.md#tabs), [`toolbar`](BasePanel.md#toolbar), [`validateForm`](BasePanel.md#validateform), [`validator`](BasePanel.md#validator)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
