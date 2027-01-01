[@serenity-is/corelib](../README.md) / FilterPanel

# Class: FilterPanel\<P\>

Defined in: [src/ui/filtering/filterpanel.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterpanel.tsx)

A panel for building filter criteria with multiple filter lines.

## Extends

- [`FilterWidgetBase`](FilterWidgetBase.md)\<`P`\>

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new FilterPanel**\<`P`\>(`props`): `FilterPanel`\<`P`\>

Creates a filter panel.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props.

#### Returns

`FilterPanel`\<`P`\>

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`constructor`](FilterWidgetBase.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLElement`

The DOM node this widget is bound to.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`domNode`](FilterWidgetBase.md#domnode)

***

### idPrefix

> `readonly` **idPrefix**: `string`

The id prefix used for this widget's child element ids.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`idPrefix`](FilterWidgetBase.md#idprefix)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

The widget's options/props.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`options`](FilterWidgetBase.md#options)

***

### uniqueName

> `readonly` **uniqueName**: `string`

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`uniqueName`](FilterWidgetBase.md#uniquename)

***

### updateStoreOnReset

> **updateStoreOnReset**: `boolean`

Whether the store is updated when the panel is reset.

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`[typeInfo]`](FilterWidgetBase.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`defaultDeferInit`](FilterWidgetBase.md#defaultdeferinit)

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`isComponent`](FilterWidgetBase.md#iscomponent)

## Accessors

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`element`](FilterWidgetBase.md#element)

***

### hasErrors

#### Get Signature

> **get** **hasErrors**(): `boolean`

Whether the panel has validation errors.

##### Returns

`boolean`

True when errors exist.

***

### initialized

#### Get Signature

> **get** `protected` **initialized**(): `boolean`

Whether the widget is initialized: always for one that initializes in its constructor, and for one that
defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)), once its [deferredInit](#deferredinit) is done.

##### Returns

`boolean`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`initialized`](FilterWidgetBase.md#initialized)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`props`](FilterWidgetBase.md#props)

***

### showInitialLine

#### Get Signature

> **get** **showInitialLine**(): `boolean`

Whether an initial empty line is shown.

##### Returns

`boolean`

True when shown.

#### Set Signature

> **set** **showInitialLine**(`value`): `void`

Sets whether an initial empty line is shown.

##### Parameters

###### value

`boolean`

##### Returns

`void`

***

### showSearchButton

#### Get Signature

> **get** **showSearchButton**(): `boolean`

Whether the search button is shown.

##### Returns

`boolean`

True when shown.

#### Set Signature

> **set** **showSearchButton**(`value`): `void`

Sets whether the search button is shown.

##### Parameters

###### value

`boolean`

##### Returns

`void`

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`usesDeferredInit`](FilterWidgetBase.md#usesdeferredinit)

## Methods

### addButtonClick()

> `protected` **addButtonClick**(`e`): `void`

Handles the add-button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### addCssClass()

> `protected` **addCssClass**(): `void`

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`addCssClass`](FilterWidgetBase.md#addcssclass)

***

### addEmptyRow()

> `protected` **addEmptyRow**(`popupField`): `HTMLElement`

Adds an empty filter row.

#### Parameters

##### popupField

`boolean`

Whether to open the field dropdown.

#### Returns

`HTMLElement`

The new row element.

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`addValidationRule`](FilterWidgetBase.md#addvalidationrule)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`addValidationRule`](FilterWidgetBase.md#addvalidationrule)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`afterRender`](FilterWidgetBase.md#afterrender)

***

### andOrClick()

> `protected` **andOrClick**(`e`): `void`

Handles the and/or toggle click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`byId`](FilterWidgetBase.md#byid)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`change`](FilterWidgetBase.md#change)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`changeSelect2`](FilterWidgetBase.md#changeselect2)

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a panel that defers its initialization (see Widget.isDeferredInit): its contents, and then what the
constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`deferredInit`](FilterWidgetBase.md#deferredinit)

***

### deleteRowClick()

> `protected` **deleteRowClick**(`e`): `void`

Handles the delete-row click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Cleans up the filter store subscription.

#### Returns

`void`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`destroy`](FilterWidgetBase.md#destroy)

***

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Updates the rows when the filter store changes.

#### Returns

`void`

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`filterStoreChanged`](FilterWidgetBase.md#filterstorechanged)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`findById`](FilterWidgetBase.md#findbyid)

***

### findEmptyRow()

> `protected` **findEmptyRow**(): `HTMLElement`

Finds an empty row, if any.

#### Returns

`HTMLElement`

The empty row element, or null.

***

### get\_hasErrors()

> `protected` **get\_hasErrors**(): `boolean`

Whether the panel has validation errors.

#### Returns

`boolean`

True when errors exist.

***

### get\_store()

> **get\_store**(): [`FilterStore`](FilterStore.md)

Returns the filter store.

#### Returns

[`FilterStore`](FilterStore.md)

The filter store.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`get_store`](FilterWidgetBase.md#get_store)

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`getCssClass`](FilterWidgetBase.md#getcssclass)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`getCustomAttribute`](FilterWidgetBase.md#getcustomattribute)

***

### getFieldFor()

> `protected` **getFieldFor**(`row`): [`PropertyItem`](../interfaces/PropertyItem.md)

Returns the field for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The field, or null.

***

### getFilteringFor()

> `protected` **getFilteringFor**(`row`): [`IFiltering`](IFiltering.md)

Returns the filtering handler for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

[`IFiltering`](IFiltering.md)

The filtering handler, or null.

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`getGridField`](FilterWidgetBase.md#getgridfield)

***

### init()

> **init**(): `this`

Initializes the widget: one that defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)) starts it, and it may end
later, see [initAsync](#initasync); others are initialized by their constructors already.

#### Returns

`this`

This widget instance.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`init`](FilterWidgetBase.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`FilterPanel`\<`P`\>\>

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`FilterPanel`\<`P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`initAsync`](FilterWidgetBase.md#initasync)

***

### initNow()

> `protected` **initNow**(): `boolean`

Starts the initialization of a widget that defers it, if it hasn't started, and tells whether it is
initialized now, e.g. as it had nothing to wait for. A method that needs the widget initialized waits for
[initAsync](#initasync) when it is not, e.g. `if (!this.initNow()) return void this.initAsync().then(...)`.

#### Returns

`boolean`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`initNow`](FilterWidgetBase.md#initnow)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`internalRenderContents`](FilterWidgetBase.md#internalrendercontents)

***

### leftRightParenClick()

> `protected` **leftRightParenClick**(`e`): `void`

Handles the left/right parenthesis click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`legacyTemplateRender`](FilterWidgetBase.md#legacytemplaterender)

***

### onRowFieldChange()

> `protected` **onRowFieldChange**(`e`): `void`

Handles the field change event.

#### Parameters

##### e

`Event`

The change event.

#### Returns

`void`

***

### onRowOperatorChange()

> `protected` **onRowOperatorChange**(`e`): `void`

Handles the operator change event.

#### Parameters

##### e

`Event`

The change event.

#### Returns

`void`

***

### populateOperatorList()

> `protected` **populateOperatorList**(`row`): `void`

Populates the operator list for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### removeFiltering()

> `protected` **removeFiltering**(`row`): `void`

Removes the filtering handler from a row.

#### Parameters

##### row

`HTMLElement`

The row element.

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`render`](FilterWidgetBase.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the filter panel contents.

#### Returns

`any`

The rendered content.

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`renderContents`](FilterWidgetBase.md#rendercontents)

***

### resetButtonClick()

> `protected` **resetButtonClick**(`e`): `void`

Handles the reset-button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### rowFieldChange()

> `protected` **rowFieldChange**(`row`): `void`

Handles a field change for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### rowOperatorChange()

> `protected` **rowOperatorChange**(`row`): `void`

Handles an operator change for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### search()

> **search**(): `void`

Builds filter lines from the current rows and updates the store.

#### Returns

`void`

***

### searchButtonClick()

> `protected` **searchButtonClick**(`e`): `void`

Handles the search button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### set\_store()

> **set\_store**(`value`): `void`

Sets the filter store and subscribes to its changes.

#### Parameters

##### value

[`FilterStore`](FilterStore.md)

The filter store.

#### Returns

`void`

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`set_store`](FilterWidgetBase.md#set_store)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`syncOrAsyncThen`](FilterWidgetBase.md#syncorasyncthen)

***

### updateButtons()

> `protected` **updateButtons**(): `void`

Updates the visibility of the search and reset buttons.

#### Returns

`void`

***

### updateParens()

> `protected` **updateParens**(): `void`

Updates the parenthesis indicators for all rows.

#### Returns

`void`

***

### updateRowsFromStore()

> **updateRowsFromStore**(): `void`

Rebuilds the filter rows from the store.

#### Returns

`void`

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`useIdPrefix`](FilterWidgetBase.md#useidprefix)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`create`](FilterWidgetBase.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Creates the default DOM element for a widget.

#### Returns

`HTMLElement`

A new `div` element.

#### Inherited from

[`FilterWidgetBase`](FilterWidgetBase.md).[`createDefaultElement`](FilterWidgetBase.md#createdefaultelement)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`getWidgetName`](FilterWidgetBase.md#getwidgetname)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`isDeferredInit`](FilterWidgetBase.md#isdeferredinit)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`registerClass`](FilterWidgetBase.md#registerclass)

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

[`FilterWidgetBase`](FilterWidgetBase.md).[`registerEditor`](FilterWidgetBase.md#registereditor)
