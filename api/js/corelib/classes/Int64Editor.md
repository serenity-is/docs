[@serenity-is/corelib](../README.md) / Int64Editor

# Class: Int64Editor\<P\>

Defined in: [src/ui/editors/int64editor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/int64editor.tsx)

An editor that renders a Int64/long input.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Implements

- [`IGetEditValue`](IGetEditValue.md)

## Type Parameters

### P

`P` *extends* [`Int64EditorOptions`](../interfaces/Int64EditorOptions.md) = [`Int64EditorOptions`](../interfaces/Int64EditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new Int64Editor**\<`P`\>(`props`): `Int64Editor`\<`P`\>

Creates a Int64/long editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`Int64Editor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLInputElement`

The DOM node this widget is bound to.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IGetEditValue`](IGetEditValue.md).[`[Symbol.typeInfo]`](IGetEditValue.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `bigint` \| `null`

Returns the current Int64/long value.

##### Returns

`bigint` \| `null`

The value, or null when empty.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the Int64/long value.

##### Parameters

###### v

`bigint` \| `string` \| `number` \| `null`

The Int64/long value to set.

## Methods

### get\_isValid()

> **get\_isValid**(): `boolean`

Whether the current value is valid.

#### Returns

`boolean`

True when valid.

***

### get\_value()

> **get\_value**(): `bigint` \| `null`

Returns the current Int64/long value.

#### Returns

`bigint` \| `null`

The value, or null when empty.

***

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Writes the editor value into the target object.

#### Parameters

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

Property metadata for the field.

##### target

`any`

Object to populate.

#### Returns

`void`

#### Implementation of

[`IGetEditValue`](IGetEditValue.md).[`getEditValue`](IGetEditValue.md#geteditvalue)

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the Int64/long value.

#### Parameters

##### value

`bigint` \| `string` \| `number` \| `null`

The value to set.

#### Returns

`void`

***

### convertToInt64()

> `static` **convertToInt64**(`value`, `argumentName?`): `bigint` \| `null`

#### Parameters

##### value

`boolean` \| `string` \| `number` \| `bigint` \| `null` \| `undefined`

##### argumentName?

`string` = `"value"`

#### Returns

`bigint` \| `null`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default text input element.

#### Returns

`HTMLInputElement`

The text input element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
