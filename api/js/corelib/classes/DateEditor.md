[@serenity-is/corelib](../README.md) / DateEditor

# Class: DateEditor\<P\>

Defined in: [src/ui/editors/dateeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/dateeditor.tsx)

An editor that renders a date input with a date picker.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Implements

- [`IStringValue`](IStringValue.md)
- [`IReadOnly`](IReadOnly.md)

## Type Parameters

### P

`P` *extends* [`DateEditorOptions`](../interfaces/DateEditorOptions.md) = [`DateEditorOptions`](../interfaces/DateEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new DateEditor**\<`P`\>(`props`): `DateEditor`\<`P`\>

Creates a date editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`DateEditor`\<`P`\>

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

[`IStringValue`](IStringValue.md).[`[Symbol.typeInfo]`](IStringValue.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

***

### useFlatpickr

> `static` **useFlatpickr**: `boolean`

Whether to prefer flatpickr over jQuery UI datepicker.

## Accessors

### value

#### Get Signature

> **get** **value**(): `string`

Returns the current date value.

##### Returns

`string`

The date value.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the date value.

##### Parameters

###### v

`string`

The date value to set.

***

### valueAsDate

#### Get Signature

> **get** **valueAsDate**(): `Date`

Returns the current date value as a Date.

##### Returns

`Date`

The date value.

#### Set Signature

> **set** **valueAsDate**(`v`): `void`

Sets the date value as a Date.

##### Parameters

###### v

`Date`

The date value to set.

## Methods

### createFlatPickrTrigger()

> **createFlatPickrTrigger**(): `HTMLElement`

Creates the flatpickr trigger button next to the input.

#### Returns

`HTMLElement`

The trigger element.

***

### destroy()

> **destroy**(): `void`

Cleans up the date picker instance.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### get\_maxDate()

> **get\_maxDate**(): `Date`

Returns the maximum allowed date as a Date.

#### Returns

`Date`

The maximum date.

***

### get\_maxValue()

> **get\_maxValue**(): `string`

Returns the maximum allowed date value.

#### Returns

`string`

The maximum value.

***

### get\_minDate()

> **get\_minDate**(): `Date`

Returns the minimum allowed date as a Date.

#### Returns

`Date`

The minimum date.

***

### get\_minValue()

> **get\_minValue**(): `string`

Returns the minimum allowed date value.

#### Returns

`string`

The minimum value.

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### get\_sqlMinMax()

> **get\_sqlMinMax**(): `boolean`

Whether SQL min/max date bounds are applied.

#### Returns

`boolean`

True when SQL bounds are set.

***

### get\_value()

> **get\_value**(): `string`

Returns the current date value in "yyyy-MM-dd" format.

#### Returns

`string`

The date value, or null when empty.

#### Implementation of

[`IStringValue`](IStringValue.md).[`get_value`](IStringValue.md#get_value)

***

### getFlatpickrOptions()

> **getFlatpickrOptions**(`input`): `any`

Returns the flatpickr options for the given input.

#### Parameters

##### input

`HTMLElement`

The input element.

#### Returns

`any`

Flatpickr options.

***

### set\_maxDate()

> **set\_maxDate**(`value`): `void`

Sets the maximum allowed date as a Date.

#### Parameters

##### value

`Date`

The maximum date.

#### Returns

`void`

***

### set\_maxValue()

> **set\_maxValue**(`value`): `void`

Sets the maximum allowed date value.

#### Parameters

##### value

`string`

The maximum value.

#### Returns

`void`

***

### set\_minDate()

> **set\_minDate**(`value`): `void`

Sets the minimum allowed date as a Date.

#### Parameters

##### value

`Date`

The minimum date.

#### Returns

`void`

***

### set\_minValue()

> **set\_minValue**(`value`): `void`

Sets the minimum allowed date value.

#### Parameters

##### value

`string`

The minimum value.

#### Returns

`void`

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

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`set_readOnly`](IReadOnly.md#set_readonly)

***

### set\_sqlMinMax()

> **set\_sqlMinMax**(`value`): `void`

Sets whether SQL min/max date bounds are applied.

#### Parameters

##### value

`boolean`

True to apply SQL bounds.

#### Returns

`void`

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the date value.

#### Parameters

##### value

`string`

The date value to set.

#### Returns

`void`

#### Implementation of

[`IStringValue`](IStringValue.md).[`set_value`](IStringValue.md#set_value)

***

### setToToday()

> **setToToday**(`triggerChange?`): `void`

Sets the value to today's date.

#### Parameters

##### triggerChange?

`boolean`

When true, triggers a change event.

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default text input element for the date editor.

#### Returns

`HTMLInputElement`

The input element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

***

### dateInputChange()

> **dateInputChange**(`e`): `void`

Handles date input change events.

#### Parameters

##### e

`Event`

#### Returns

`void`

***

### dateInputKeyup()

> `static` **dateInputKeyup**(`e`): `void`

Handles keyup on date inputs to normalize typed dates.

#### Parameters

##### e

`KeyboardEvent`

Keyboard event.

#### Returns

`void`

***

### uiPickerZIndexWorkaround()

> `static` **uiPickerZIndexWorkaround**(`el`): `void`

Applies a z-index workaround for the jQuery UI datepicker popup.

#### Parameters

##### el

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The input element or array-like collection.

#### Returns

`void`

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
