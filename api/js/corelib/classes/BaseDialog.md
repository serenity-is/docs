[@serenity-is/corelib](../README.md) / BaseDialog

# Class: BaseDialog\<P\>

Defined in: [src/ui/dialogs/basedialog.tsx:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L19)

Base class for dialog widgets, providing dialog/modal/panel behavior,
validation, tabs, and toolbar integration.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Extended by

- [`ColumnPickerDialog`](ColumnPickerDialog.md)
- [`EntityDialog`](EntityDialog.md)
- [`PropertyDialog`](PropertyDialog.md)
- [`FilterDialog`](FilterDialog.md)

## Type Parameters

### P

`P`

Widget props type.

## Constructors

### Constructor

> **new BaseDialog**\<`P`\>(`props?`): `BaseDialog`\<`P`\>

Defined in: [src/ui/dialogs/basedialog.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L56)

Creates a base dialog widget.

#### Parameters

##### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to the base widget.

#### Returns

`BaseDialog`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### autoDisposeWindow

> `protected` **autoDisposeWindow**: `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L35)

Whether the options of the dialog ask for its window to be disposed when it is closed.

***

### dialog

> `protected` **dialog**: [`Dialog`](Dialog.md)

Defined in: [src/ui/dialogs/basedialog.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L27)

***

### domNode

> `readonly` **domNode**: `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L98)

The DOM node this widget is bound to.

#### Inherited from

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### footerTools

> `protected` **footerTools**: `HTMLElement`

Defined in: [src/ui/dialogs/basedialog.tsx:307](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L307)

The buttons of the toolbar whose `placement` is `footer`, which go into the footer of the dialog.

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`Widget`](Widget.md).[`idPrefix`](Widget.md#idprefix)

***

### onAfterInit

> `readonly` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DialogEvent`](../interfaces/DialogEvent.md)\>

Defined in: [src/ui/dialogs/basedialog.tsx:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L38)

Raised after this dialog is initialized.

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`Widget`](Widget.md).[`options`](Widget.md#options)

***

### sidePane

> `protected` **sidePane**: `HTMLElement`

Defined in: [src/ui/dialogs/basedialog.tsx:381](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L381)

The pane beside the form, `aside.s-dialog-side-pane`, if [getSidePane](#getsidepane) returned one.

***

### tabs

> `protected` **tabs**: [`Fluent`](../interfaces/Fluent.md)\<`HTMLElement`\>

Defined in: [src/ui/dialogs/basedialog.tsx:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L24)

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

Defined in: [src/ui/dialogs/basedialog.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L25)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`Widget`](Widget.md).[`uniqueName`](Widget.md#uniquename)

***

### validator

> `protected` **validator**: `any`

Defined in: [src/ui/dialogs/basedialog.tsx:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L26)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/dialogs/basedialog.tsx:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L20)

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

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`Widget`](Widget.md).[`isComponent`](Widget.md#iscomponent)

***

### onAfterInit

> `readonly` `static` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DialogEvent`](../interfaces/DialogEvent.md)\>

Defined in: [src/ui/dialogs/basedialog.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L33)

Static event raised after any dialog is initialized, e.g. when the form, the tabs and the toolbar of an entity
dialog are there, for a feature that adds a tab or a button to some dialogs, e.g. a help or an assistant.

## Accessors

### dialogTitle

#### Get Signature

> **get** **dialogTitle**(): `string`

Defined in: [src/ui/dialogs/basedialog.tsx:480](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L480)

Returns the current dialog title.

##### Returns

`string`

The dialog title.

#### Set Signature

> **set** **dialogTitle**(`value`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:488](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L488)

Sets the dialog title: a text, or an element or fragment, e.g. a text with a badge after it, whose text is
what the getter returns.

##### Parameters

###### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

##### Returns

`void`

***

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

## Methods

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:127](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L127)

Hook for subclasses to add CSS classes; the class goes to the dialog/modal/panel element.

#### Returns

`void`

#### Overrides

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

### arrange()

> **arrange**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:437](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L437)

Triggers layout on all elements that require it.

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

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/dialogs/basedialog.tsx:68](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L68)

Initializes a dialog that defers its initialization (see [Widget.isDeferredInit](Widget.md#isdeferredinit)): its contents, and then what
the constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`Widget`](Widget.md).[`deferredInit`](Widget.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L96)

Cleans up tabs, toolbar, validator, and dialog resources.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### dialogClose()

> **dialogClose**(`result?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:472](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L472)

Closes the dialog with the given result.

#### Parameters

##### result?

`string`

The close result.

#### Returns

`void`

***

### dialogOpen()

> **dialogOpen**(`asPanel?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L223)

Opens the dialog, optionally as a panel.

#### Parameters

##### asPanel?

`boolean`

When true, opens as a panel instead of a modal dialog.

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

### getDialogButtons()

> `protected` **getDialogButtons**(): [`DialogButton`](../interfaces/DialogButton.md)[]

Defined in: [src/ui/dialogs/basedialog.tsx:464](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L464)

Returns the dialog buttons for this dialog.

#### Returns

[`DialogButton`](../interfaces/DialogButton.md)[]

Dialog button definitions.

***

### getDialogOptions()

> `protected` **getDialogOptions**(): [`DialogOptions`](../interfaces/DialogOptions.md)

Defined in: [src/ui/dialogs/basedialog.tsx:160](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L160)

Returns the options used to create the underlying dialog.

#### Returns

[`DialogOptions`](../interfaces/DialogOptions.md)

Dialog options.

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

### getInitialDialogTitle()

> `protected` **getInitialDialogTitle**(): `string`

Defined in: [src/ui/dialogs/basedialog.tsx:135](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L135)

Returns the initial dialog title.

#### Returns

`string`

The initial title text.

***

### getPreferPanel()

> `protected` **getPreferPanel**(): `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:152](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L152)

Whether the dialog opens as a panel when the one that opens it doesn't tell, see `dialogOpen`. It is the value of
the `PanelAttribute` of the class by default.

#### Returns

`boolean`

True for a panel, false for a modal dialog, undefined to leave it to the dialog provider.

***

### getSidePane()

> `protected` **getSidePane**(): `HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

Defined in: [src/ui/dialogs/basedialog.tsx:376](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L376)

Returns the content of a pane that is shown beside the form of the dialog, e.g. a summary of the record that
stays in view while its tabs are switched; null, the default, for a dialog without one. It is called once, when
the dialog is created, so a pane whose content changes returns an element and updates what is in it.

#### Returns

`HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

***

### getToolbarButtons()

> `protected` **getToolbarButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Defined in: [src/ui/dialogs/basedialog.tsx:293](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L293)

Returns the toolbar buttons for this dialog.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

***

### getValidatorOptions()

> `protected` **getValidatorOptions**(): `any`

Defined in: [src/ui/dialogs/basedialog.tsx:404](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L404)

Returns the validator options for the form.

#### Returns

`any`

Validator options.

***

### handleResponsive()

> `protected` **handleResponsive**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:520](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L520)

Handles responsive layout for the dialog.

#### Returns

`void`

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

> **initAsync**(): `Promise`\<`BaseDialog`\<`P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`BaseDialog`\<`P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`Widget`](Widget.md).[`initAsync`](Widget.md#initasync)

***

### initDialog()

> `protected` **initDialog**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:193](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L193)

Initializes the underlying dialog element.

#### Returns

`void`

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

### initTabs()

> `protected` **initTabs**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:510](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L510)

Initializes the tabs from the Tabs element.

#### Returns

`void`

***

### initToolbar()

> `protected` **initToolbar**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L312)

Initializes the toolbar from the Toolbar element.

#### Returns

`void`

***

### initUIDialog()

> `protected` **initUIDialog**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:205](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L205)

Initializes jQuery UI dialog-specific behavior.

#### Returns

`void`

***

### initValidator()

> `protected` **initValidator**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:411](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L411)

Initializes the form validator.

#### Returns

`void`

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

### isStaticPanel()

> `protected` **isStaticPanel**(): `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L143)

Whether the dialog renders as a static panel.

#### Returns

`boolean`

True when static.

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

### onClose()

> **onClose**(`handler`, `opt?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L280)

Attaches a dialog/modal/panel close event handler. See Dialog.close for more info.

#### Parameters

##### handler

(`result?`, `e?`) => `void`

##### opt?

###### before?

`boolean`

###### oneOff?

`boolean`

#### Returns

`void`

***

### onDialogClose()

> `protected` **onDialogClose**(`result?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:447](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L447)

Hook invoked when the dialog closes; destroys the dialog and removes its element.

#### Parameters

##### result?

`string`

The close result.

#### Returns

`void`

***

### onDialogOpen()

> `protected` **onDialogOpen**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:272](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L272)

Hook invoked when the dialog opens; focuses the first input and arranges layout.

#### Returns

`void`

***

### onOpen()

> **onOpen**(`handler`, `opt?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:285](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L285)

Attaches a dialog/modal/panel open event handler. See Dialog.open for more info.

#### Parameters

##### handler

(`e?`) => `void`

##### opt?

###### before?

`boolean`

###### oneOff?

`boolean`

#### Returns

`void`

***

### placeButtons()

> `protected` **placeButtons**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:348](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L348)

Puts the buttons whose `placement` is `footer` into the footer of the dialog, and the toolbar into its title
bar if [useButtonPlacement](#usebuttonplacement) tells so. It is called once, when the dialog is created, as a modal or a panel.

#### Returns

`void`

***

### placeSidePane()

> `protected` **placeSidePane**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:387](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L387)

Puts the pane [getSidePane](#getsidepane) returns into the body of the dialog, after its form, and marks the body with
`s-has-side-pane`. Its content is in `div.s-dialog-side-pane-content`. The themes lay them out side by side.

#### Returns

`void`

***

### raiseAfterInit()

> `protected` **raiseAfterInit**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:254](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L254)

Raises [onAfterInit](#onafterinit-1) of the class and of the dialog, once. A dialog that raises it itself, e.g. PropertyDialog, calls
it when its initialization ends; others may call it at the end of their constructor, else it is called when the
dialog is opened first.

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

Defined in: [src/ui/widgets/widget.ts:477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L477)

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### resetValidation()

> `protected` **resetValidation**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:422](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L422)

Resets all validation state.

#### Returns

`void`

***

### setSubtitle()

> **setSubtitle**(`value`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:502](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L502)

Sets a short subtitle under the title of the dialog, e.g. whose record it is, see `Dialog.subtitle`.

#### Parameters

##### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null or an empty string to remove it.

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

### useButtonPlacement()

> `protected` **useButtonPlacement**(): `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L302)

Whether the dialog has its toolbar in its title bar, next to its title, instead of above its form, so that with
the buttons whose `placement` is `footer` it looks like a modal with a header and a footer, also as a panel.
It is false by default; an entity dialog tells it by `EntityDialog.defaultOptions.buttonPlacement`.

#### Returns

`boolean`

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

### validateForm()

> `protected` **validateForm**(): `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:430](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L430)

Validates the form.

#### Returns

`boolean`

True when the form is valid.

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

> `static` **createDefaultElement**(): `HTMLDivElement`

Defined in: [src/ui/dialogs/basedialog.tsx:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L22)

Creates the default DOM element for a widget.

#### Returns

`HTMLDivElement`

A new `div` element.

#### Overrides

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
