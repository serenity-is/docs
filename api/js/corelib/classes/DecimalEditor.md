[@serenity-is/corelib](../README.md) / DecimalEditor

# Class: DecimalEditor\<P\>

Defined in: [src/ui/editors/decimaleditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/decimaleditor.tsx)

An editor that renders a decimal input with AutoNumeric formatting.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Implements

- [`IDoubleValue`](IDoubleValue.md)

## Type Parameters

### P

`P` *extends* [`DecimalEditorOptions`](../interfaces/DecimalEditorOptions.md) = [`DecimalEditorOptions`](../interfaces/DecimalEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new DecimalEditor**\<`P`\>(`props`): `DecimalEditor`\<`P`\>

Creates a decimal editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`DecimalEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLInputElement`

The text input element that backs the editor.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IDoubleValue`](IDoubleValue.md).[`[Symbol.typeInfo]`](IDoubleValue.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `number`

Returns the current decimal value.

##### Returns

`number`

The value, or null when empty.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the decimal value.

##### Parameters

###### v

`number`

The decimal value to set.

## Methods

### addRangeRule()

> `protected` **addRangeRule**(): `void`

Adds a validation rule for the minimum and maximum, which shows a message and keeps the number in the input.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Cleans up the AutoNumeric instance.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### get\_isValid()

> **get\_isValid**(): `boolean`

Whether the current value is valid.

#### Returns

`boolean`

True when valid.

***

### get\_value()

> **get\_value**(): `number`

Returns the current decimal value.

#### Returns

`number`

The value, or null when empty.

#### Implementation of

[`IDoubleValue`](IDoubleValue.md).[`get_value`](IDoubleValue.md#get_value)

***

### getAutoNumericOptions()

> `protected` **getAutoNumericOptions**(): [`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

Returns the AutoNumeric options for this editor.

#### Returns

[`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

AutoNumeric options.

***

### initAutoNumeric()

> `protected` **initAutoNumeric**(): `void`

Initializes the AutoNumeric instance.

#### Returns

`void`

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the decimal value.

#### Parameters

##### value

`number`

The value to set.

#### Returns

`void`

#### Implementation of

[`IDoubleValue`](IDoubleValue.md).[`set_value`](IDoubleValue.md#set_value)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default text input element.

#### Returns

`HTMLInputElement`

The text input element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

***

### defaultAutoNumericOptions()

> `static` **defaultAutoNumericOptions**(): [`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

Returns the default AutoNumeric options for decimal editors.

#### Returns

[`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

AutoNumeric options.

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
