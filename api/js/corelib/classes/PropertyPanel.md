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

### domNode

> `readonly` **domNode**: `HTMLElement`

The DOM node this widget is bound to.

#### Inherited from

[`BasePanel`](BasePanel.md).[`domNode`](BasePanel.md#domnode)

***

### idPrefix

> `readonly` **idPrefix**: `string`

The id prefix used for this widget's child element ids.

#### Inherited from

[`BasePanel`](BasePanel.md).[`idPrefix`](BasePanel.md#idprefix)

***

### isPanel

> `protected` **isPanel**: `boolean`

Whether this panel is rendered as a panel.

#### Inherited from

[`BasePanel`](BasePanel.md).[`isPanel`](BasePanel.md#ispanel)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

The widget's options/props.

#### Inherited from

[`BasePanel`](BasePanel.md).[`options`](BasePanel.md#options)

***

### propertyGrid

> `protected` **propertyGrid**: [`PropertyGrid`](PropertyGrid.md)

The property grid hosted by this panel.

***

### responsive

> `protected` **responsive**: `boolean`

Whether this panel is responsive.

#### Inherited from

[`BasePanel`](BasePanel.md).[`responsive`](BasePanel.md#responsive)

***

### tabs

> `protected` **tabs**: [`Fluent`](../interfaces/Fluent.md)

The initialized tabs element, if the panel has a `Tabs` div.

#### Inherited from

[`BasePanel`](BasePanel.md).[`tabs`](BasePanel.md#tabs)

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

The initialized toolbar, if the panel has a `Toolbar` div.

#### Inherited from

[`BasePanel`](BasePanel.md).[`toolbar`](BasePanel.md#toolbar)

***

### uniqueName

> `readonly` **uniqueName**: `string`

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`BasePanel`](BasePanel.md).[`uniqueName`](BasePanel.md#uniquename)

***

### validator

> `protected` **validator**: [`Validator`](Validator.md)

The form validator, if the panel has a `Form` element.

#### Inherited from

[`BasePanel`](BasePanel.md).[`validator`](BasePanel.md#validator)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BasePanel`](BasePanel.md).[`[typeInfo]`](BasePanel.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`BasePanel`](BasePanel.md).[`defaultDeferInit`](BasePanel.md#defaultdeferinit)

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

#### Inherited from

[`BasePanel`](BasePanel.md).[`isComponent`](BasePanel.md#iscomponent)

## Accessors

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`BasePanel`](BasePanel.md).[`element`](BasePanel.md#element)

***

### entity

#### Get Signature

> **get** **entity**(): `TItem`

Gets the entity currently loaded in the panel.

##### Returns

`TItem`

#### Set Signature

> **set** **entity**(`value`): `void`

Sets the entity loaded in the panel.

##### Parameters

###### value

`TItem`

The entity to set; null is replaced with an empty object.

##### Returns

`void`

***

### entityId

#### Get Signature

> **get** **entityId**(): `any`

Gets the id of the entity currently loaded in the panel.

##### Returns

`any`

#### Set Signature

> **set** **entityId**(`value`): `void`

Sets the id of the entity loaded in the panel.

##### Parameters

###### value

`any`

The entity id to set.

##### Returns

`void`

***

### initialized

#### Get Signature

> **get** `protected` **initialized**(): `boolean`

Whether the widget is initialized: always for one that initializes in its constructor, and for one that
defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)), once its [deferredInit](#deferredinit) is done.

##### Returns

`boolean`

#### Inherited from

[`BasePanel`](BasePanel.md).[`initialized`](BasePanel.md#initialized)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`BasePanel`](BasePanel.md).[`props`](BasePanel.md#props)

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`BasePanel`](BasePanel.md).[`usesDeferredInit`](BasePanel.md#usesdeferredinit)

## Methods

### addCssClass()

> `protected` **addCssClass**(): `void`

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`addCssClass`](BasePanel.md#addcssclass)

***

### addValidationRule()

#### Call Signature

> **addValidationRule**(`rule`, `uniqueName?`): `void`

Adds a validation rule to the widget's DOM node.

##### Parameters

###### rule

(`input`) => `string`

The validation rule function, or a unique name when the
  two-argument overload is used.

###### uniqueName?

`string`

A unique name for the rule, or the rule function when
  the two-argument overload is used.

##### Returns

`void`

##### Inherited from

[`BasePanel`](BasePanel.md).[`addValidationRule`](BasePanel.md#addvalidationrule)

#### Call Signature

> **addValidationRule**(`uniqueName`, `rule`): `void`

Adds a validation rule to the widget's DOM node.

##### Parameters

###### uniqueName

`string`

A unique name for the rule, or the rule function when
  the two-argument overload is used.

###### rule

(`input`) => `string`

The validation rule function, or a unique name when the
  two-argument overload is used.

##### Returns

`void`

##### Inherited from

[`BasePanel`](BasePanel.md).[`addValidationRule`](BasePanel.md#addvalidationrule)

***

### afterRender()

> `protected` **afterRender**(`callback`): `void`

Queues a callback to run after the widget's contents are rendered.

#### Parameters

##### callback

() => `void`

The callback to run after rendering.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`afterRender`](BasePanel.md#afterrender)

***

### arrange()

> **arrange**(): `void`

Triggers a `layout` event on all visible `.require-layout` elements.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`arrange`](BasePanel.md#arrange)

***

### byId()

> `protected` **byId**\<`TElement`\>(`id`): [`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

Finds a child element by its prefix-relative id.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### id

`string`

The id relative to the widget's id prefix.

#### Returns

[`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

A [Fluent](../functions/Fluent.md) wrapper for the matching element.

#### Inherited from

[`BasePanel`](BasePanel.md).[`byId`](BasePanel.md#byid)

***

### change()

> **change**(`handler`): `void`

Registers a `change` handler on the widget's DOM node.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`change`](BasePanel.md#change)

***

### changeSelect2()

> **changeSelect2**(`handler`): `void`

Registers a `change` handler that ignores changes originating from
combobox setting values.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`changeSelect2`](BasePanel.md#changeselect2)

***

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

### findById()

> `protected` **findById**\<`TElement`\>(`id`): `TElement`

Finds a child element by its prefix-relative id.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### id

`string`

The id relative to the widget's id prefix.

#### Returns

`TElement`

The matching element, or null if not found.

#### Inherited from

[`BasePanel`](BasePanel.md).[`findById`](BasePanel.md#findbyid)

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`BasePanel`](BasePanel.md).[`getCssClass`](BasePanel.md#getcssclass)

***

### getCustomAttribute()

> `protected` **getCustomAttribute**\<`TAttr`\>(`attrType`, `inherit`): `TAttr`

Returns a custom attribute applied to the widget's type.

#### Type Parameters

##### TAttr

`TAttr` *extends* [`CustomAttribute`](CustomAttribute.md)

#### Parameters

##### attrType

(...`args`) => `TAttr`

The attribute type to look up.

##### inherit

`boolean` = `true`

Whether to search inherited types; defaults to true.

#### Returns

`TAttr`

The matching attribute, or null.

#### Inherited from

[`BasePanel`](BasePanel.md).[`getCustomAttribute`](BasePanel.md#getcustomattribute)

***

### getFormKey()

> `protected` **getFormKey**(): `string`

Returns the form key derived from the panel's type name, used to look up
the form definition and local text prefix.

#### Returns

`string`

The form key (e.g. "MyPanel" for "MyModule.MyPanel").

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`BasePanel`](BasePanel.md).[`getGridField`](BasePanel.md#getgridfield)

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

### getToolbarButtons()

> `protected` **getToolbarButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the buttons to show in the panel toolbar.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Toolbar button definitions.

#### Inherited from

[`BasePanel`](BasePanel.md).[`getToolbarButtons`](BasePanel.md#gettoolbarbuttons)

***

### getValidatorOptions()

> `protected` **getValidatorOptions**(): `any`

Returns the options used to configure the form validator.

#### Returns

`any`

Validator options object.

#### Inherited from

[`BasePanel`](BasePanel.md).[`getValidatorOptions`](BasePanel.md#getvalidatoroptions)

***

### init()

> **init**(): `this`

Initializes the widget: one that defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)) starts it, and it may end
later, see [initAsync](#initasync); others are initialized by their constructors already.

#### Returns

`this`

This widget instance.

#### Inherited from

[`BasePanel`](BasePanel.md).[`init`](BasePanel.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`PropertyPanel`\<`TItem`, `P`\>\>

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`PropertyPanel`\<`TItem`, `P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`BasePanel`](BasePanel.md).[`initAsync`](BasePanel.md#initasync)

***

### initNow()

> `protected` **initNow**(): `boolean`

Starts the initialization of a widget that defers it, if it hasn't started, and tells whether it is
initialized now, e.g. as it had nothing to wait for. A method that needs the widget initialized waits for
[initAsync](#initasync) when it is not, e.g. `if (!this.initNow()) return void this.initAsync().then(...)`.

#### Returns

`boolean`

#### Inherited from

[`BasePanel`](BasePanel.md).[`initNow`](BasePanel.md#initnow)

***

### initPropertyGrid()

> `protected` **initPropertyGrid**(): `void`

Initializes the property grid from the `PropertyGrid` div, if present.

#### Returns

`void`

***

### initTabs()

> `protected` **initTabs**(): `void`

Initializes the tabs from the `Tabs` div, if present.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`initTabs`](BasePanel.md#inittabs)

***

### initToolbar()

> `protected` **initToolbar**(): `void`

Initializes the toolbar from the `Toolbar` div, if present.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`initToolbar`](BasePanel.md#inittoolbar)

***

### initValidator()

> `protected` **initValidator**(): `void`

Initializes the form validator from the `Form` element, if present.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`initValidator`](BasePanel.md#initvalidator)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`internalRenderContents`](BasePanel.md#internalrendercontents)

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`BasePanel`](BasePanel.md).[`legacyTemplateRender`](BasePanel.md#legacytemplaterender)

***

### loadInitialEntity()

> `protected` **loadInitialEntity**(): `void`

Loads an empty entity into the property grid.

#### Returns

`void`

***

### render()

> **render**(): `any`

Returns the main element for this widget or the document fragment.
As widgets may get their elements from props unlike regular JSX widgets, 
this method should not be overridden. Override renderContents() instead.

#### Returns

`any`

#### Inherited from

[`BasePanel`](BasePanel.md).[`render`](BasePanel.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`BasePanel`](BasePanel.md).[`renderContents`](BasePanel.md#rendercontents)

***

### resetValidation()

> `protected` **resetValidation**(): `void`

Resets all validation state on the form validator, if present.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`resetValidation`](BasePanel.md#resetvalidation)

***

### syncOrAsyncThen()

> `protected` **syncOrAsyncThen**\<`T`\>(`syncMethod`, `asyncMethod`, `then`): `void`

Runs a method synchronously or asynchronously depending on the widget's
`useAsync` flag, then invokes a continuation.

#### Type Parameters

##### T

`T`

#### Parameters

##### syncMethod

() => `T`

The synchronous method to run.

##### asyncMethod

() => `PromiseLike`\<`T`\>

The asynchronous method to run.

##### then

(`v`) => `void`

The continuation invoked with the result.

#### Returns

`void`

#### Inherited from

[`BasePanel`](BasePanel.md).[`syncOrAsyncThen`](BasePanel.md#syncorasyncthen)

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`BasePanel`](BasePanel.md).[`useIdPrefix`](BasePanel.md#useidprefix)

***

### validateBeforeSave()

> `protected` **validateBeforeSave**(): `boolean`

Validates the form before saving.

#### Returns

`boolean`

True if the form is valid.

***

### validateForm()

> `protected` **validateForm**(): `boolean`

Validates the form, returning whether it is valid.

#### Returns

`boolean`

True if there is no validator or the form is valid.

#### Inherited from

[`BasePanel`](BasePanel.md).[`validateForm`](BasePanel.md#validateform)

***

### create()

> `static` **create**\<`TWidget`, `P`\>(`params`): `TWidget`

Creates a widget instance from the given params, appending its element to
the container and invoking the init/init callbacks.

#### Type Parameters

##### TWidget

`TWidget` *extends* [`Widget`](Widget.md)\<`P`\>

##### P

`P`

#### Parameters

##### params

[`CreateWidgetParams`](../interfaces/CreateWidgetParams.md)\<`TWidget`, `P`\>

The widget creation params.

#### Returns

`TWidget`

The created widget instance.

#### Inherited from

[`BasePanel`](BasePanel.md).[`create`](BasePanel.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Creates the default DOM element for a widget.

#### Returns

`HTMLElement`

A new `div` element.

#### Inherited from

[`BasePanel`](BasePanel.md).[`createDefaultElement`](BasePanel.md#createdefaultelement)

***

### getWidgetName()

> `static` **getWidgetName**(`type`): `string`

Returns the widget name for a type, used for association and unique names.

#### Parameters

##### type

`Function`

The widget type.

#### Returns

`string`

The widget name.

#### Inherited from

[`BasePanel`](BasePanel.md).[`getWidgetName`](BasePanel.md#getwidgetname)

***

### isDeferredInit()

> `static` **isDeferredInit**(`type`, `requested?`): `boolean`

Gets whether a widget of a type defers its initialization to [deferredInit](#deferredinit), which [init](#init) or
[initAsync](#initasync) runs once all the constructors are done, and which may wait. It is as the DeferInitAttribute
(see Attributes.deferInit) of the type or a base class says, `true` for a class that overrides
[deferredInit](#deferredinit), else as [defaultDeferInit](Widget.md#defaultdeferinit) says. It throws when the type and its base classes say
conflicting things, e.g. a class has `false` but overrides [deferredInit](#deferredinit).

#### Parameters

##### type

`Function`

The widget type.

##### requested?

`boolean`

Whether the creator of the widget asks for it, see WidgetProps.deferInit, which counts
only for a class whose own attribute says `"optional"`.

#### Returns

`boolean`

#### Inherited from

[`BasePanel`](BasePanel.md).[`isDeferredInit`](BasePanel.md#isdeferredinit)

***

### registerClass()

> `protected` `static` **registerClass**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

Registers this type as a class with the given type name.

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

The type name to register.

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

Optional interfaces and attributes.

#### Returns

[`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

The class type info.

#### Inherited from

[`BasePanel`](BasePanel.md).[`registerClass`](BasePanel.md#registerclass)

***

### registerEditor()

> `protected` `static` **registerEditor**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

Registers this type as an editor with the given type name.

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

The type name to register.

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

Optional interfaces and attributes.

#### Returns

[`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

The editor type info.

#### Inherited from

[`BasePanel`](BasePanel.md).[`registerEditor`](BasePanel.md#registereditor)
