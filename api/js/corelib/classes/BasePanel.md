[@serenity-is/corelib](../README.md) / BasePanel

# Class: BasePanel\<P\>

Defined in: [src/ui/widgets/basepanel.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/basepanel.ts)

Base class for panel-style widgets that manage a form, tabs and a toolbar.
It wires up validation, tab initialization and toolbar buttons from the
panel's DOM, and is the base for [PropertyPanel](PropertyPanel.md).

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Extended by

- [`PropertyPanel`](PropertyPanel.md)

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new BasePanel**\<`P`\>(`props`): `BasePanel`\<`P`\>

Creates a panel, initializing the validator, tabs and toolbar.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to [Widget](Widget.md).

#### Returns

`BasePanel`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### isPanel

> `protected` **isPanel**: `boolean`

Whether this panel is rendered as a panel.

***

### responsive

> `protected` **responsive**: `boolean`

Whether this panel is responsive.

***

### tabs

> `protected` **tabs**: [`Fluent`](../interfaces/Fluent.md)

The initialized tabs element, if the panel has a `Tabs` div.

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

The initialized toolbar, if the panel has a `Toolbar` div.

***

### validator

> `protected` **validator**: [`Validator`](Validator.md)

The form validator, if the panel has a `Form` element.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

## Methods

### arrange()

> **arrange**(): `void`

Triggers a `layout` event on all visible `.require-layout` elements.

#### Returns

`void`

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a panel that defers its initialization (see Widget.isDeferredInit): its contents, and then what the
constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`Widget`](Widget.md).[`deferredInit`](Widget.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Destroys the tabs, toolbar and validator, then delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### getToolbarButtons()

> `protected` **getToolbarButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the buttons to show in the panel toolbar.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Toolbar button definitions.

***

### getValidatorOptions()

> `protected` **getValidatorOptions**(): `any`

Returns the options used to configure the form validator.

#### Returns

`any`

Validator options object.

***

### initTabs()

> `protected` **initTabs**(): `void`

Initializes the tabs from the `Tabs` div, if present.

#### Returns

`void`

***

### initToolbar()

> `protected` **initToolbar**(): `void`

Initializes the toolbar from the `Toolbar` div, if present.

#### Returns

`void`

***

### initValidator()

> `protected` **initValidator**(): `void`

Initializes the form validator from the `Form` element, if present.

#### Returns

`void`

***

### resetValidation()

> `protected` **resetValidation**(): `void`

Resets all validation state on the form validator, if present.

#### Returns

`void`

***

### validateForm()

> `protected` **validateForm**(): `boolean`

Validates the form, returning whether it is valid.

#### Returns

`boolean`

True if there is no validator or the form is valid.

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
