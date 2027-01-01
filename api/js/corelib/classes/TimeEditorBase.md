[@serenity-is/corelib](../README.md) / TimeEditorBase

# Class: TimeEditorBase\<P\>

Defined in: [src/ui/editors/timeeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts)

Base editor for time values, providing hour and minute selects.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Extended by

- [`TimeEditor`](TimeEditor.md)
- [`TimeSpanEditor`](TimeSpanEditor.md)

## Type Parameters

### P

`P` *extends* [`TimeEditorBaseOptions`](../interfaces/TimeEditorBaseOptions.md)

Widget props type.

## Constructors

### Constructor

> **new TimeEditorBase**\<`P`\>(`props`): `TimeEditorBase`\<`P`\>

Creates a time editor base.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`TimeEditorBase`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLSelectElement`

The hour select element that backs the editor.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### minutes

> `protected` **minutes**: [`Fluent`](../interfaces/Fluent.md)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### hour

#### Get Signature

> **get** **hour**(): `number`

Returns the selected hour.

##### Returns

`number`

The hour value.

***

### hourAndMin

#### Get Signature

> **get** **hourAndMin**(): `string`

Returns the combined time value in HH:mm format.

##### Returns

`string`

The time string, or null when empty.

#### Set Signature

> **set** **hourAndMin**(`value`): `void`

Sets the combined time value in HH:mm format.

##### Parameters

###### value

`string`

The time string to set.

***

### minute

#### Get Signature

> **get** **minute**(): `number`

Returns the selected minute.

##### Returns

`number`

The minute value.

## Methods

### clearTime()

> `protected` **clearTime**(): `void`

Selects the empty option, or the first hour if there is none.

#### Returns

`void`

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

***

### getShownValue()

> `protected` **getShownValue**(): `any`

Returns the value of [setShownValue](#setshownvalue), or undefined if there is none or another time is selected.

#### Returns

`any`

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

***

### setShownValue()

> `protected` **setShownValue**(`value`): `void`

Remembers a value the hour and minute can't tell, which [getShownValue](#getshownvalue) returns until another time is selected.

#### Parameters

##### value

`any`

#### Returns

`void`

***

### showTime()

> `protected` **showTime**(`hour`, `minute`): `void`

Selects an hour and minute, and adds the ones that are not in the lists, e.g. 16:33 for an interval of 5 minutes, as the
record would lose its value otherwise.

#### Parameters

##### hour

`number`

##### minute

`number`

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Creates the default select element for the time editor.

#### Returns

`HTMLElement`

The hour select element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
