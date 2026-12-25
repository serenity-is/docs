[@serenity-is/corelib](../README.md) / TimeSpanEditor

# Class: TimeSpanEditor\<P\>

Defined in: [src/ui/editors/timeeditor.ts:266](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L266)

This editor is for TimeSpan fields. It uses a string value in the format "HH:mm".

## Extends

- [`TimeEditorBase`](TimeEditorBase.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`TimeSpanEditorOptions`](../interfaces/TimeSpanEditorOptions.md) = [`TimeSpanEditorOptions`](../interfaces/TimeSpanEditorOptions.md)

## Constructors

### Constructor

> **new TimeSpanEditor**\<`P`\>(`props`): `TimeSpanEditor`\<`P`\>

Defined in: [src/ui/editors/timeeditor.ts:274](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L274)

Creates a time span editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`TimeSpanEditor`\<`P`\>

#### Overrides

[`TimeEditorBase`](TimeEditorBase.md).[`constructor`](TimeEditorBase.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLSelectElement`

Defined in: [src/ui/editors/timeeditor.ts:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L32)

The hour select element that backs the editor.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`domNode`](TimeEditorBase.md#domnode)

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`idPrefix`](TimeEditorBase.md#idprefix)

***

### minutes

> `protected` **minutes**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/editors/timeeditor.ts:34](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L34)

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`minutes`](TimeEditorBase.md#minutes)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`options`](TimeEditorBase.md#options)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`uniqueName`](TimeEditorBase.md#uniquename)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/editors/timeeditor.ts:268](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L268)

#### Overrides

[`TimeEditorBase`](TimeEditorBase.md).[`[typeInfo]`](TimeEditorBase.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`defaultDeferInit`](TimeEditorBase.md#defaultdeferinit)

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`isComponent`](TimeEditorBase.md#iscomponent)

## Accessors

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`element`](TimeEditorBase.md#element)

***

### hour

#### Get Signature

> **get** **hour**(): `number`

Defined in: [src/ui/editors/timeeditor.ts:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L71)

Returns the selected hour.

##### Returns

`number`

The hour value.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`hour`](TimeEditorBase.md#hour)

***

### hourAndMin

#### Get Signature

> **get** **hourAndMin**(): `string`

Defined in: [src/ui/editors/timeeditor.ts:103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L103)

Returns the combined time value in HH:mm format.

##### Returns

`string`

The time string, or null when empty.

#### Set Signature

> **set** **hourAndMin**(`value`): `void`

Defined in: [src/ui/editors/timeeditor.ts:114](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L114)

Sets the combined time value in HH:mm format.

##### Parameters

###### value

`string`

The time string to set.

##### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`hourAndMin`](TimeEditorBase.md#hourandmin)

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

[`TimeEditorBase`](TimeEditorBase.md).[`initialized`](TimeEditorBase.md#initialized)

***

### minute

#### Get Signature

> **get** **minute**(): `number`

Defined in: [src/ui/editors/timeeditor.ts:79](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L79)

Returns the selected minute.

##### Returns

`number`

The minute value.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`minute`](TimeEditorBase.md#minute)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`props`](TimeEditorBase.md#props)

***

### readOnly

#### Get Signature

> **get** **readOnly**(): `boolean`

Defined in: [src/ui/editors/editorwidget.ts:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/editorwidget.ts#L42)

Returns whether the editor is read-only.

##### Returns

`boolean`

True when read-only.

#### Set Signature

> **set** **readOnly**(`value`): `void`

Defined in: [src/ui/editors/editorwidget.ts:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/editorwidget.ts#L48)

Sets whether the editor is read-only.

##### Parameters

###### value

`boolean`

##### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`readOnly`](TimeEditorBase.md#readonly)

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`usesDeferredInit`](TimeEditorBase.md#usesdeferredinit)

***

### value

#### Get Signature

> **get** **value**(): `string`

Defined in: [src/ui/editors/timeeditor.ts:299](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L299)

Returns the current time span value.

##### Returns

`string`

The value in "HH:mm" format.

#### Set Signature

> **set** **value**(`value`): `void`

Defined in: [src/ui/editors/timeeditor.ts:305](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L305)

Sets the time span value.

##### Parameters

###### value

`string`

The time span string to set.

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

[`TimeEditorBase`](TimeEditorBase.md).[`addCssClass`](TimeEditorBase.md#addcssclass)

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

[`TimeEditorBase`](TimeEditorBase.md).[`addValidationRule`](TimeEditorBase.md#addvalidationrule)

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

[`TimeEditorBase`](TimeEditorBase.md).[`addValidationRule`](TimeEditorBase.md#addvalidationrule)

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

[`TimeEditorBase`](TimeEditorBase.md).[`afterRender`](TimeEditorBase.md#afterrender)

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

[`TimeEditorBase`](TimeEditorBase.md).[`byId`](TimeEditorBase.md#byid)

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

[`TimeEditorBase`](TimeEditorBase.md).[`change`](TimeEditorBase.md#change)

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

[`TimeEditorBase`](TimeEditorBase.md).[`changeSelect2`](TimeEditorBase.md#changeselect2)

***

### clearTime()

> `protected` **clearTime**(): `void`

Defined in: [src/ui/editors/timeeditor.ts:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L125)

Selects the empty option, or the first hour if there is none.

#### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`clearTime`](TimeEditorBase.md#cleartime)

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

[`TimeEditorBase`](TimeEditorBase.md).[`deferredInit`](TimeEditorBase.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/widgets/widget.ts:195](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L195)

Destroys the widget, removing its association with the DOM node, its CSS
classes and its event handlers.

#### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`destroy`](TimeEditorBase.md#destroy)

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

[`TimeEditorBase`](TimeEditorBase.md).[`findById`](TimeEditorBase.md#findbyid)

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Defined in: [src/ui/editors/timeeditor.ts:87](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L87)

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`get_readOnly`](TimeEditorBase.md#get_readonly)

***

### get\_value()

> `protected` **get\_value**(): `string`

Defined in: [src/ui/editors/timeeditor.ts:285](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L285)

Returns the current time span value.

#### Returns

`string`

The value in "HH:mm" format.

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`getCssClass`](TimeEditorBase.md#getcssclass)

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

[`TimeEditorBase`](TimeEditorBase.md).[`getCustomAttribute`](TimeEditorBase.md#getcustomattribute)

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`getGridField`](TimeEditorBase.md#getgridfield)

***

### getShownValue()

> `protected` **getShownValue**(): `any`

Defined in: [src/ui/editors/timeeditor.ts:149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L149)

Returns the value of [setShownValue](#setshownvalue), or undefined if there is none or another time is selected.

#### Returns

`any`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`getShownValue`](TimeEditorBase.md#getshownvalue)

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

[`TimeEditorBase`](TimeEditorBase.md).[`init`](TimeEditorBase.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`TimeSpanEditor`\<`P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`TimeSpanEditor`\<`P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`initAsync`](TimeEditorBase.md#initasync)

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

[`TimeEditorBase`](TimeEditorBase.md).[`initNow`](TimeEditorBase.md#initnow)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`internalRenderContents`](TimeEditorBase.md#internalrendercontents)

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`legacyTemplateRender`](TimeEditorBase.md#legacytemplaterender)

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

[`TimeEditorBase`](TimeEditorBase.md).[`render`](TimeEditorBase.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/widgets/widget.ts:477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L477)

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`renderContents`](TimeEditorBase.md#rendercontents)

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Defined in: [src/ui/editors/timeeditor.ts:95](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L95)

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`set_readOnly`](TimeEditorBase.md#set_readonly)

***

### set\_value()

> `protected` **set\_value**(`value`): `void`

Defined in: [src/ui/editors/timeeditor.ts:291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L291)

Sets the time span value.

#### Parameters

##### value

`string`

The time span value to set.

#### Returns

`void`

***

### setShownValue()

> `protected` **setShownValue**(`value`): `void`

Defined in: [src/ui/editors/timeeditor.ts:144](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L144)

Remembers a value the hour and minute can't tell, which [getShownValue](#getshownvalue) returns until another time is selected.

#### Parameters

##### value

`any`

#### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`setShownValue`](TimeEditorBase.md#setshownvalue)

***

### showTime()

> `protected` **showTime**(`hour`, `minute`): `void`

Defined in: [src/ui/editors/timeeditor.ts:136](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L136)

Selects an hour and minute, and adds the ones that are not in the lists, e.g. 16:33 for an interval of 5 minutes, as the
record would lose its value otherwise.

#### Parameters

##### hour

`number`

##### minute

`number`

#### Returns

`void`

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`showTime`](TimeEditorBase.md#showtime)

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

[`TimeEditorBase`](TimeEditorBase.md).[`syncOrAsyncThen`](TimeEditorBase.md#syncorasyncthen)

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`useIdPrefix`](TimeEditorBase.md#useidprefix)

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

[`TimeEditorBase`](TimeEditorBase.md).[`create`](TimeEditorBase.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Defined in: [src/ui/editors/timeeditor.ts:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L30)

Creates the default select element for the time editor.

#### Returns

`HTMLElement`

The hour select element.

#### Inherited from

[`TimeEditorBase`](TimeEditorBase.md).[`createDefaultElement`](TimeEditorBase.md#createdefaultelement)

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

[`TimeEditorBase`](TimeEditorBase.md).[`getWidgetName`](TimeEditorBase.md#getwidgetname)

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

[`TimeEditorBase`](TimeEditorBase.md).[`isDeferredInit`](TimeEditorBase.md#isdeferredinit)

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

[`TimeEditorBase`](TimeEditorBase.md).[`registerClass`](TimeEditorBase.md#registerclass)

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

[`TimeEditorBase`](TimeEditorBase.md).[`registerEditor`](TimeEditorBase.md#registereditor)
