[@serenity-is/corelib](../README.md) / PropertyGrid

# Class: PropertyGrid\<P\>

Defined in: [src/ui/widgets/propertygrid.tsx:496](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L496)

A widget that renders a set of [PropertyItem](../interfaces/PropertyItem.md)s as a form, organizing
them into categories and/or tabs, and manages loading/saving values to and
from the underlying editors.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md) = [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Widget props type, constrained to [PropertyGridOptions](../interfaces/PropertyGridOptions.md).

## Constructors

### Constructor

> **new PropertyGrid**\<`P`\>(`props`): `PropertyGrid`\<`P`\>

Defined in: [src/ui/widgets/widget.ts:157](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L157)

Creates a widget bound to the given props, resolving the DOM node,
associating the widget with it and rendering its contents.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

The widget props, including the target element.

#### Returns

`PropertyGrid`\<`P`\>

#### Inherited from

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L98)

The DOM node this widget is bound to.

#### Inherited from

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`Widget`](Widget.md).[`idPrefix`](Widget.md#idprefix)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`Widget`](Widget.md).[`options`](Widget.md#options)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`Widget`](Widget.md).[`uniqueName`](Widget.md#uniquename)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/widgets/propertygrid.tsx:500](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L500)

#### Overrides

[`Widget`](Widget.md).[`[typeInfo]`](Widget.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`Widget`](Widget.md).[`defaultDeferInit`](Widget.md#defaultdeferinit)

***

### defaultOptions

> `readonly` `static` **defaultOptions**: `object`

Defined in: [src/ui/widgets/propertygrid.tsx:506](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L506)

The defaults of the options of the property grids of an application, which a script that runs before they are
created may change, e.g. `PropertyGrid.defaultOptions.labelPlacement = "top";`

#### labelPlacement

> **labelPlacement**: `"top"` \| `"side"`

Where the labels of the fields are when a property grid does not say: beside the editors unless set to "top".

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`Widget`](Widget.md).[`isComponent`](Widget.md#iscomponent)

## Accessors

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`Widget`](Widget.md).[`element`](Widget.md#element)

***

### initialized

#### Get Signature

> **get** `protected` **initialized**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:137](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L137)

Whether the widget is initialized: always for one that initializes in its constructor, and for one that
defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)), once its [deferredInit](#deferredinit) is done.

##### Returns

`boolean`

#### Inherited from

[`Widget`](Widget.md).[`initialized`](Widget.md#initialized)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`Widget`](Widget.md).[`props`](Widget.md#props)

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`Widget`](Widget.md).[`usesDeferredInit`](Widget.md#usesdeferredinit)

***

### value

#### Get Signature

> **get** **value**(): `any`

Defined in: [src/ui/widgets/propertygrid.tsx:999](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L999)

Gets the current values of all editors as an object.

##### Returns

`any`

#### Set Signature

> **set** **value**(`val`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:1007](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1007)

Loads values from an object into all editors.

##### Parameters

###### val

`any`

The object containing values to load.

##### Returns

`void`

## Methods

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/widgets/widget.ts:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L223)

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`addCssClass`](Widget.md#addcssclass)

***

### addValidationRule()

#### Call Signature

> **addValidationRule**(`rule`, `uniqueName?`): `void`

Defined in: [src/ui/widgets/widget.ts:267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L267)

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

[`Widget`](Widget.md).[`addValidationRule`](Widget.md#addvalidationrule)

#### Call Signature

> **addValidationRule**(`uniqueName`, `rule`): `void`

Defined in: [src/ui/widgets/widget.ts:268](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L268)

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

[`Widget`](Widget.md).[`addValidationRule`](Widget.md#addvalidationrule)

***

### afterRender()

> `protected` **afterRender**(`callback`): `void`

Defined in: [src/ui/widgets/widget.ts:359](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L359)

Queues a callback to run after the widget's contents are rendered.

#### Parameters

##### callback

() => `void`

The callback to run after rendering.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`afterRender`](Widget.md#afterrender)

***

### attachValidationRules()

> `protected` **attachValidationRules**(`fieldElement`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:576](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L576)

Adds the validation rules of a field, see [PropertyItem.validationRules](../interfaces/PropertyItem.md#validationrules), to the element of its editor as a
custom rule of the validator, once its editor is loaded. The editor has to be one the validator validates, i.e. an
input, a select or a text area, like for the required fields.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field.

#### Returns

`void`

***

### byId()

> `protected` **byId**\<`TElement`\>(`id`): [`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

Defined in: [src/ui/widgets/widget.ts:279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L279)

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

[`Widget`](Widget.md).[`byId`](Widget.md#byid)

***

### canModifyItem()

> `protected` **canModifyItem**(`item`): `boolean`

Defined in: [src/ui/widgets/propertygrid.tsx:1051](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1051)

Determines whether a property item may be modified in the current mode.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item to check.

#### Returns

`boolean`

True if the item can be modified.

***

### change()

> **change**(`handler`): `void`

Defined in: [src/ui/widgets/widget.ts:310](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L310)

Registers a `change` handler on the widget's DOM node.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`change`](Widget.md#change)

***

### changeSelect2()

> **changeSelect2**(`handler`): `void`

Defined in: [src/ui/widgets/widget.ts:319](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L319)

Registers a `change` handler that ignores changes originating from
combobox setting values.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`changeSelect2`](Widget.md#changeselect2)

***

### checkValidationRules()

> `protected` **checkValidationRules**(`fieldElement`): `string`

Defined in: [src/ui/widgets/propertygrid.tsx:598](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L598)

Checks the value of a field by its validation rules, unless it is read only, as its value can't be changed then.
Hidden fields are not validated by the validator.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field.

#### Returns

`string`

The message of the first rule its value is not valid by, or null.

***

### commitEdits()

> **commitEdits**(): `Promise`\<`boolean`\>

Defined in: [src/ui/widgets/propertygrid.tsx:975](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L975)

Commits pending edits on all editors that support it.

#### Returns

`Promise`\<`boolean`\>

True if all commits succeeded, false if any editor rejected.

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/widgets/widget.ts:440](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L440)

Does the initialization of a widget that defers it (see [isDeferredInit](Widget.md#isdeferredinit)), once, when [init](#init) or
[initAsync](#initasync) is called after all its constructors are done. The base classes initialize what their
constructors would, e.g. the contents, the form or the columns, and a subclass does the work its constructor
would do after `await super.deferredInit()`, which may wait too. The part before its first await runs at once,
so a widget that is made and inited has its contents.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Inherited from

[`Widget`](Widget.md).[`deferredInit`](Widget.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:764](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L764)

Destroys all field editors and clears the grid contents.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### enumerateItems()

> **enumerateItems**(`callback`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:831](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L831)

Invokes a callback for each rendered field with its property item and
editor widget.

#### Parameters

##### callback

(`p1`, `p2`) => `void`

Callback receiving the property item and editor widget.

#### Returns

`void`

***

### findById()

> `protected` **findById**\<`TElement`\>(`id`): `TElement`

Defined in: [src/ui/widgets/widget.ts:291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L291)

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

[`Widget`](Widget.md).[`findById`](Widget.md#findbyid)

***

### get\_editors()

> **get\_editors**(): [`Widget`](Widget.md)\<`any`\>[]

Defined in: [src/ui/widgets/propertygrid.tsx:791](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L791)

Returns the editor widgets for all rendered fields.

#### Returns

[`Widget`](Widget.md)\<`any`\>[]

Array of editor widgets.

***

### get\_idPrefix()

> **get\_idPrefix**(): `string`

Defined in: [src/ui/widgets/propertygrid.tsx:807](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L807)

Returns the id prefix used by this grid.

#### Returns

`string`

The id prefix.

***

### get\_items()

> **get\_items**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Defined in: [src/ui/widgets/propertygrid.tsx:799](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L799)

Returns the property items for all rendered fields.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

Array of property items.

***

### get\_mode()

> **get\_mode**(): [`PropertyGridMode`](../enumerations/PropertyGridMode.md)

Defined in: [src/ui/widgets/propertygrid.tsx:845](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L845)

Returns the current grid mode (insert or update).

#### Returns

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The current [PropertyGridMode](../enumerations/PropertyGridMode.md).

***

### getConditionStates()

> `protected` **getConditionStates**(): `Map`\<[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md), [`PropertyFieldConditionState`](../interfaces/PropertyFieldConditionState.md)\>

Defined in: [src/ui/widgets/propertygrid.tsx:649](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L649)

Gets what the conditions make of the fields that have some, for the current values of the fields. A field hidden by
its own condition also hides the fields whose visibility conditions are on it, as they depend on a field that can't
be seen.

#### Returns

`Map`\<[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md), [`PropertyFieldConditionState`](../interfaces/PropertyFieldConditionState.md)\>

The states by the field elements.

***

### getConditionValue()

> `protected` **getConditionValue**(`name`): `any`

Defined in: [src/ui/widgets/propertygrid.tsx:630](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L630)

Gets the current value of a field, for the conditions of the others, which is undefined when there is no such
field, or its editor is not loaded yet.

#### Parameters

##### name

`string`

The name of the field.

#### Returns

`any`

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`Widget`](Widget.md).[`getCssClass`](Widget.md#getcssclass)

***

### getCustomAttribute()

> `protected` **getCustomAttribute**\<`TAttr`\>(`attrType`, `inherit`): `TAttr`

Defined in: [src/ui/widgets/widget.ts:351](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L351)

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

[`Widget`](Widget.md).[`getCustomAttribute`](Widget.md#getcustomattribute)

***

### getEditorsLoading()

> **getEditorsLoading**(): `Promise`\<`void`\>

Defined in: [src/ui/widgets/propertygrid.tsx:817](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L817)

Gets a promise for the editors that are still loading, as their types are loaded on demand, e.g. a lazily loaded
editor, or as they defer their initialization, e.g. loading their lookups, see [PropertyGridOptions.deferInit](../interfaces/PropertyGridOptions.md#deferinit). The
values can't be saved, see [save](#save), until they are loaded.

#### Returns

`Promise`\<`void`\>

The promise, or null when all the editors are loaded.

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`Widget`](Widget.md).[`getGridField`](Widget.md#getgridfield)

***

### hasConditions()

> `protected` **hasConditions**(): `boolean`

Defined in: [src/ui/widgets/propertygrid.tsx:621](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L621)

Gets whether any field has conditions on the values of the others.

#### Returns

`boolean`

***

### hasPendingEdits()

> **hasPendingEdits**(): `boolean`

Defined in: [src/ui/widgets/propertygrid.tsx:992](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L992)

Whether an editor has edits that would be lost when the form is left, as the value of the form does not have them
yet, e.g. a grid with a cell that is still edited. It asks the editors that have a `hasPendingEdits` method, which is
for the ones that also have `commitEdits`.

#### Returns

`boolean`

***

### init()

> **init**(): `this`

Defined in: [src/ui/widgets/widget.ts:375](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L375)

Initializes the widget: one that defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)) starts it, and it may end
later, see [initAsync](#initasync); others are initialized by their constructors already.

#### Returns

`this`

This widget instance.

#### Inherited from

[`Widget`](Widget.md).[`init`](Widget.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`PropertyGrid`\<`P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`PropertyGrid`\<`P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`Widget`](Widget.md).[`initAsync`](Widget.md#initasync)

***

### initNow()

> `protected` **initNow**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L146)

Starts the initialization of a widget that defers it, if it hasn't started, and tells whether it is
initialized now, e.g. as it had nothing to wait for. A method that needs the widget initialized waits for
[initAsync](#initasync) when it is not, e.g. `if (!this.initNow()) return void this.initAsync().then(...)`.

#### Returns

`boolean`

#### Inherited from

[`Widget`](Widget.md).[`initNow`](Widget.md#initnow)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`internalRenderContents`](Widget.md#internalrendercontents)

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`Widget`](Widget.md).[`legacyTemplateRender`](Widget.md#legacytemplaterender)

***

### load()

> **load**(`source`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:916](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L916)

Loads values from a source object into all field editors.

#### Parameters

##### source

`any`

The source object to read values from.

#### Returns

`void`

***

### render()

> **render**(): `any`

Defined in: [src/ui/widgets/widget.ts:449](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L449)

Returns the main element for this widget or the document fragment.
As widgets may get their elements from props unlike regular JSX widgets, 
this method should not be overridden. Override renderContents() instead.

#### Returns

`any`

#### Inherited from

[`Widget`](Widget.md).[`render`](Widget.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/widgets/propertygrid.tsx:521](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L521)

Renders the property grid contents, building categories/tabs and loading
the initial value.

#### Returns

`any`

The rendered contents.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### save()

> **save**(`target?`): `any`

Defined in: [src/ui/widgets/propertygrid.tsx:951](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L951)

Saves all field editor values into a target object.

#### Parameters

##### target?

`any`

Optional target object; a new object is created if omitted.

#### Returns

`any`

The object containing the saved values.

***

### set\_mode()

> **set\_mode**(`value`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:853](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L853)

Sets the grid mode and refreshes the interface.

#### Parameters

##### value

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The new [PropertyGridMode](../enumerations/PropertyGridMode.md).

#### Returns

`void`

***

### syncOrAsyncThen()

> `protected` **syncOrAsyncThen**\<`T`\>(`syncMethod`, `asyncMethod`, `then`): `void`

Defined in: [src/ui/widgets/widget.ts:514](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L514)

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

[`Widget`](Widget.md).[`syncOrAsyncThen`](Widget.md#syncorasyncthen)

***

### updateConditionContainers()

> `protected` **updateConditionContainers**(): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:731](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L731)

Hides the categories and the tabs whose fields are all hidden, when they have a field with a visibility condition,
so the others are left as they were.

#### Returns

`void`

***

### updateConditions()

> **updateConditions**(): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:703](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L703)

Updates the fields whose conditions changed by the current values of the fields, and the categories and tabs
they are in. A field whose conditions didn't change is left as it is, e.g. one a dialog made read only itself.
It is called as the values change, and can be called after setting the value of an editor in code, which
doesn't tell it.

#### Returns

`void`

***

### updateFieldElement()

> `protected` **updateFieldElement**(`fieldElement`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:1103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1103)

Updates a single field element in the current mode.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element to update.

#### Returns

`void`

***

### updateInterface()

> **updateInterface**(): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:1111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1111)

Refreshes the read-only/required state and visibility of all fields, including what their conditions make of them.

#### Returns

`void`

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`Widget`](Widget.md).[`useIdPrefix`](Widget.md#useidprefix)

***

### canModifyItem()

> `static` **canModifyItem**(`item`, `mode?`): `boolean`

Defined in: [src/ui/widgets/propertygrid.tsx:1020](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1020)

Determines whether a property item may be modified in the given mode,
taking insert/update permissions into account.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item to check.

##### mode?

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode; defaults to update semantics when omitted.

#### Returns

`boolean`

True if the item can be modified.

***

### create()

> `static` **create**\<`TWidget`, `P`\>(`params`): `TWidget`

Defined in: [src/ui/widgets/widget.ts:333](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L333)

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

[`Widget`](Widget.md).[`create`](Widget.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L209)

Creates the default DOM element for a widget.

#### Returns

`HTMLElement`

A new `div` element.

#### Inherited from

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

***

### getWidgetName()

> `static` **getWidgetName**(`type`): `string`

Defined in: [src/ui/widgets/widget.ts:256](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L256)

Returns the widget name for a type, used for association and unique names.

#### Parameters

##### type

`Function`

The widget type.

#### Returns

`string`

The widget name.

#### Inherited from

[`Widget`](Widget.md).[`getWidgetName`](Widget.md#getwidgetname)

***

### isDeferredInit()

> `static` **isDeferredInit**(`type`, `requested?`): `boolean`

Defined in: [src/ui/widgets/widget.ts:118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L118)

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

[`Widget`](Widget.md).[`isDeferredInit`](Widget.md#isdeferredinit)

***

### loadFieldValue()

> `static` **loadFieldValue**(`source`, `fieldElement`, `mode?`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:867](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L867)

Loads a field's value from a source object into its editor, applying
defaults in insert mode.

#### Parameters

##### source

`any`

The source object to read values from.

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element whose editor receives the value.

##### mode?

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode, used to apply insert defaults.

#### Returns

`void`

***

### registerClass()

> `protected` `static` **registerClass**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

Defined in: [src/ui/widgets/widget.ts:538](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L538)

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

[`Widget`](Widget.md).[`registerClass`](Widget.md#registerclass)

***

### registerEditor()

> `protected` `static` **registerEditor**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

Defined in: [src/ui/widgets/widget.ts:553](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L553)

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

[`Widget`](Widget.md).[`registerEditor`](Widget.md#registereditor)

***

### saveFieldValue()

> `static` **saveFieldValue**(`target`, `fieldElement`, `canModify?`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:935](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L935)

Saves a field's editor value into a target object when the item is
modifiable.

#### Parameters

##### target

`any`

The target object to write values into.

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element whose editor value is saved.

##### canModify?

`boolean`

Whether the item may be modified; defaults to the
  result of [PropertyGrid.canModifyItem](#canmodifyitem-2).

#### Returns

`void`

***

### updateFieldElement()

> `static` **updateFieldElement**(`fieldElement`, `mode?`, `canModify?`, `conditions?`): `void`

Defined in: [src/ui/widgets/propertygrid.tsx:1064](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1064)

Updates a field element's editor read-only/required state and visibility
based on the item and mode.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element to update.

##### mode?

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode.

##### canModify?

`boolean`

Whether the item may be modified.

##### conditions?

[`PropertyFieldConditionState`](../interfaces/PropertyFieldConditionState.md)

What the conditions of the field make of it, which only add to the rest, e.g. a field hidden
  by a permission stays hidden.

#### Returns

`void`
