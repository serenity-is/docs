[@serenity-is/corelib](../README.md) / MultipleImageUploadEditor

# Class: MultipleImageUploadEditor\<P\>

Defined in: [src/ui/editors/uploadeditors.tsx:929](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L929)

An editor that uploads and displays multiple images.

## Extends

- [`MultipleFileUploadEditor`](MultipleFileUploadEditor.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`ImageUploadEditorOptions`](../interfaces/ImageUploadEditorOptions.md) = [`ImageUploadEditorOptions`](../interfaces/ImageUploadEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new MultipleImageUploadEditor**\<`P`\>(`props`): `MultipleImageUploadEditor`\<`P`\>

Defined in: [src/ui/editors/uploadeditors.tsx:936](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L936)

Creates a multiple image upload editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`MultipleImageUploadEditor`\<`P`\>

#### Overrides

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`constructor`](MultipleFileUploadEditor.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L98)

The DOM node this widget is bound to.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`domNode`](MultipleFileUploadEditor.md#domnode)

***

### dropHint

> `protected` **dropHint**: `HTMLButtonElement`

Defined in: [src/ui/editors/uploadeditors.tsx:536](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L536)

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`dropHint`](MultipleFileUploadEditor.md#drophint)

***

### hiddenInput

> `protected` **hiddenInput**: `HTMLInputElement`

Defined in: [src/ui/editors/uploadeditors.tsx:535](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L535)

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`hiddenInput`](MultipleFileUploadEditor.md#hiddeninput)

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`idPrefix`](MultipleFileUploadEditor.md#idprefix)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`options`](MultipleFileUploadEditor.md#options)

***

### progress

> `protected` **progress**: `HTMLElement`

Defined in: [src/ui/editors/uploadeditors.tsx:534](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L534)

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`progress`](MultipleFileUploadEditor.md#progress)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`uniqueName`](MultipleFileUploadEditor.md#uniquename)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/editors/uploadeditors.tsx:930](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L930)

#### Overrides

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`[typeInfo]`](MultipleFileUploadEditor.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`defaultDeferInit`](MultipleFileUploadEditor.md#defaultdeferinit)

***

### defaults

> `static` **defaults**: `Pick`\<[`MultipleFileUploadEditorOptions`](../interfaces/MultipleFileUploadEditorOptions.md), `"toolbar"`\> = `{}`

Defined in: [src/ui/editors/uploadeditors.tsx:545](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L545)

The defaults of the options of the multiple file and image upload editors, e.g. `toolbar`, which an option of an
editor overrides.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`defaults`](MultipleFileUploadEditor.md#defaults)

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`isComponent`](MultipleFileUploadEditor.md#iscomponent)

## Accessors

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`element`](MultipleFileUploadEditor.md#element)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`initialized`](MultipleFileUploadEditor.md#initialized)

***

### jsonEncodeValue

#### Get Signature

> **get** **jsonEncodeValue**(): `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:911](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L911)

Whether the value is JSON-encoded.

##### Returns

`boolean`

True when JSON-encoded.

#### Set Signature

> **set** **jsonEncodeValue**(`value`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:914](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L914)

Sets whether the value is JSON-encoded.

##### Parameters

###### value

`boolean`

True to JSON-encode the value.

##### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`jsonEncodeValue`](MultipleFileUploadEditor.md#jsonencodevalue)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`props`](MultipleFileUploadEditor.md#props)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`readOnly`](MultipleFileUploadEditor.md#readonly)

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`usesDeferredInit`](MultipleFileUploadEditor.md#usesdeferredinit)

***

### value

#### Get Signature

> **get** **value**(): [`UploadedFile`](../interfaces/UploadedFile.md)[]

Defined in: [src/ui/editors/uploadeditors.tsx:847](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L847)

Returns the current uploaded files.

##### Returns

[`UploadedFile`](../interfaces/UploadedFile.md)[]

The uploaded files.

#### Set Signature

> **set** **value**(`v`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:865](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L865)

Sets the uploaded files.

##### Parameters

###### v

[`UploadedFile`](../interfaces/UploadedFile.md)[]

The uploaded files to set.

##### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`value`](MultipleFileUploadEditor.md#value)

## Methods

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/widgets/widget.ts:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L223)

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`addCssClass`](MultipleFileUploadEditor.md#addcssclass)

***

### addFileButtonText()

> `protected` **addFileButtonText**(): `string`

Defined in: [src/ui/editors/uploadeditors.tsx:686](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L686)

Returns the text for the add-file button.

#### Returns

`string`

The button text.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`addFileButtonText`](MultipleFileUploadEditor.md#addfilebuttontext)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`addValidationRule`](MultipleFileUploadEditor.md#addvalidationrule)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`addValidationRule`](MultipleFileUploadEditor.md#addvalidationrule)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`afterRender`](MultipleFileUploadEditor.md#afterrender)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`byId`](MultipleFileUploadEditor.md#byid)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`change`](MultipleFileUploadEditor.md#change)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`changeSelect2`](MultipleFileUploadEditor.md#changeselect2)

***

### chooseFile()

> `protected` **chooseFile**(): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:709](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L709)

Opens the file chooser, as the add file button does.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`chooseFile`](MultipleFileUploadEditor.md#choosefile)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`deferredInit`](MultipleFileUploadEditor.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/widgets/widget.ts:195](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L195)

Destroys the widget, removing its association with the DOM node, its CSS
classes and its event handlers.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`destroy`](MultipleFileUploadEditor.md#destroy)

***

### dropHintDetail()

> `protected` **dropHintDetail**(): `string`

Defined in: [src/ui/editors/uploadeditors.tsx:702](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L702)

Returns the line under the text of the drop box, if any.

#### Returns

`string`

The detail of the drop hint, from the dropHintDetail option.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`dropHintDetail`](MultipleFileUploadEditor.md#drophintdetail)

***

### dropHintText()

> `protected` **dropHintText**(): `string`

Defined in: [src/ui/editors/uploadeditors.tsx:694](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L694)

Returns the text that the editor shows while it has no files.

#### Returns

`string`

The text of the drop hint.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`dropHintText`](MultipleFileUploadEditor.md#drophinttext)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`findById`](MultipleFileUploadEditor.md#findbyid)

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:787](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L787)

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`get_readOnly`](MultipleFileUploadEditor.md#get_readonly)

***

### get\_required()

> **get\_required**(): `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:821](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L821)

Returns whether the field is required.

#### Returns

`boolean`

True when required.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`get_required`](MultipleFileUploadEditor.md#get_required)

***

### get\_value()

> **get\_value**(): [`UploadedFile`](../interfaces/UploadedFile.md)[]

Defined in: [src/ui/editors/uploadeditors.tsx:837](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L837)

Returns the current uploaded files.

#### Returns

[`UploadedFile`](../interfaces/UploadedFile.md)[]

The uploaded files.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`get_value`](MultipleFileUploadEditor.md#get_value)

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getCssClass`](MultipleFileUploadEditor.md#getcssclass)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getCustomAttribute`](MultipleFileUploadEditor.md#getcustomattribute)

***

### getDefaultAllowNonImage()

> `protected` **getDefaultAllowNonImage**(): `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:949](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L949)

Whether non-image files are allowed.

#### Returns

`boolean`

False for multiple image editors.

#### Overrides

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getDefaultAllowNonImage`](MultipleFileUploadEditor.md#getdefaultallownonimage)

***

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:874](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L874)

Gets the edit value into a target object.

#### Parameters

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

##### target

`any`

The target object.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getEditValue`](MultipleFileUploadEditor.md#geteditvalue)

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getGridField`](MultipleFileUploadEditor.md#getgridfield)

***

### getToolButtons()

> `protected` **getToolButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Defined in: [src/ui/editors/uploadeditors.tsx:718](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L718)

Returns the toolbar buttons for the editor.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getToolButtons`](MultipleFileUploadEditor.md#gettoolbuttons)

***

### getUploadInputOptions()

> `protected` **getUploadInputOptions**(): [`UploadInputOptions`](../interfaces/UploadInputOptions.md)

Defined in: [src/ui/editors/uploadeditors.tsx:599](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L599)

Returns the upload input options.

#### Returns

[`UploadInputOptions`](../interfaces/UploadInputOptions.md)

Upload input options.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getUploadInputOptions`](MultipleFileUploadEditor.md#getuploadinputoptions)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`init`](MultipleFileUploadEditor.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`MultipleImageUploadEditor`\<`P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`MultipleImageUploadEditor`\<`P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`initAsync`](MultipleFileUploadEditor.md#initasync)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`initNow`](MultipleFileUploadEditor.md#initnow)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`internalRenderContents`](MultipleFileUploadEditor.md#internalrendercontents)

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`legacyTemplateRender`](MultipleFileUploadEditor.md#legacytemplaterender)

***

### populate()

> `protected` **populate**(): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:731](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L731)

Populates the file symbols from the current entities.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`populate`](MultipleFileUploadEditor.md#populate)

***

### removeFile()

> `protected` **removeFile**(`index`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:641](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L641)

Removes a file, as its delete link and its menu do.

#### Parameters

##### index

`number`

The index of the file.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`removeFile`](MultipleFileUploadEditor.md#removefile)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`render`](MultipleFileUploadEditor.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/widgets/widget.ts:477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L477)

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`renderContents`](MultipleFileUploadEditor.md#rendercontents)

***

### renderFileMenu()

> `protected` **renderFileMenu**(`index`): `HTMLElement`

Defined in: [src/ui/editors/uploadeditors.tsx:767](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L767)

Renders the menu on the corner of a file, when the editor has no toolbar, which replaces and removes it.

#### Parameters

##### index

`number`

The index of the file.

#### Returns

`HTMLElement`

The menu.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`renderFileMenu`](MultipleFileUploadEditor.md#renderfilemenu)

***

### replaceFile()

> `protected` **replaceFile**(`index`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:650](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L650)

Opens the file chooser for a file that takes the place of another one, as its menu does.

#### Parameters

##### index

`number`

The index of the file to replace.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`replaceFile`](MultipleFileUploadEditor.md#replacefile)

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:795](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L795)

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`set_readOnly`](MultipleFileUploadEditor.md#set_readonly)

***

### set\_required()

> **set\_required**(`value`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:829](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L829)

Sets whether the field is required.

#### Parameters

##### value

`boolean`

True when required.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`set_required`](MultipleFileUploadEditor.md#set_required)

***

### set\_value()

> **set\_value**(`value`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:855](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L855)

Sets the uploaded files.

#### Parameters

##### value

[`UploadedFile`](../interfaces/UploadedFile.md)[]

The uploaded files to set.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`set_value`](MultipleFileUploadEditor.md#set_value)

***

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:888](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L888)

Sets the edit value from a source object.

#### Parameters

##### source

`any`

The source object.

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`setEditValue`](MultipleFileUploadEditor.md#seteditvalue)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`syncOrAsyncThen`](MultipleFileUploadEditor.md#syncorasyncthen)

***

### updateInterface()

> `protected` **updateInterface**(): `void`

Defined in: [src/ui/editors/uploadeditors.tsx:774](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L774)

Updates the interface to reflect the current state.

#### Returns

`void`

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`updateInterface`](MultipleFileUploadEditor.md#updateinterface)

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`useIdPrefix`](MultipleFileUploadEditor.md#useidprefix)

***

### useToolbar()

> `protected` **useToolbar**(`buttons`): `boolean`

Defined in: [src/ui/editors/uploadeditors.tsx:591](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx#L591)

Returns whether the editor shows its toolbar instead of the drop box, the menus of the files and the tile that adds
more, see [FileUploadEditorOptions.toolbar](../interfaces/FileUploadEditorOptions.md#toolbar).

#### Parameters

##### buttons

[`ToolButton`](../interfaces/ToolButton.md)[]

The buttons of the toolbar, from getToolButtons.

#### Returns

`boolean`

True to show the toolbar.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`useToolbar`](MultipleFileUploadEditor.md#usetoolbar)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`create`](MultipleFileUploadEditor.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L209)

Creates the default DOM element for a widget.

#### Returns

`HTMLElement`

A new `div` element.

#### Inherited from

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`createDefaultElement`](MultipleFileUploadEditor.md#createdefaultelement)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`getWidgetName`](MultipleFileUploadEditor.md#getwidgetname)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`isDeferredInit`](MultipleFileUploadEditor.md#isdeferredinit)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`registerClass`](MultipleFileUploadEditor.md#registerclass)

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

[`MultipleFileUploadEditor`](MultipleFileUploadEditor.md).[`registerEditor`](MultipleFileUploadEditor.md#registereditor)
