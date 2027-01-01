[@serenity-is/corelib](../README.md) / QuickSearchInput

# Class: QuickSearchInput\<P\>

Defined in: [src/ui/datagrid/quicksearchinput.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx)

A text input that triggers a search after a short delay, with optional
field selection and loading/filtered visual states.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`QuickSearchInputOptions`](../interfaces/QuickSearchInputOptions.md) = [`QuickSearchInputOptions`](../interfaces/QuickSearchInputOptions.md)

Options type for the widget.

## Constructors

### Constructor

> **new QuickSearchInput**\<`P`\>(`props`): `QuickSearchInput`\<`P`\>

Creates a quick search input widget.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to the base widget.

#### Returns

`QuickSearchInput`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLInputElement`

The DOM node this widget is bound to.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

## Methods

### checkIfValueChanged()

> `protected` **checkIfValueChanged**(): `void`

Checks whether the input value changed and schedules a search if so.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Destroys the widget, removing its association with the DOM node, its CSS
classes and its event handlers.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### get\_field()

> **get\_field**(): [`QuickSearchField`](../interfaces/QuickSearchField.md)

Returns the currently selected search field.

#### Returns

[`QuickSearchField`](../interfaces/QuickSearchField.md)

The active [QuickSearchField](../interfaces/QuickSearchField.md).

***

### get\_value()

> **get\_value**(): `string`

Returns the current trimmed input value.

#### Returns

`string`

The search query text.

***

### restoreState()

> **restoreState**(`value`, `field`): `void`

Restores a previously persisted search state (text and field).

#### Parameters

##### value

`string`

The search text to restore.

##### field

[`QuickSearchField`](../interfaces/QuickSearchField.md)

The search field to restore.

#### Returns

`void`

***

### searchNow()

> `protected` **searchNow**(`value`): `void`

Executes the search for the given value, toggling loading/filtered states
and invoking the configured search callbacks.

#### Parameters

##### value

`string`

The search query text.

#### Returns

`void`

***

### set\_field()

> **set\_field**(`value`): `void`

Sets the active search field and refreshes the placeholder.

#### Parameters

##### value

[`QuickSearchField`](../interfaces/QuickSearchField.md)

The field to select.

#### Returns

`void`

***

### updateInputPlaceHolder()

> `protected` **updateInputPlaceHolder**(): `void`

Updates the field selector link text with the active field title.

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default DOM element for a widget.

#### Returns

`HTMLInputElement`

A new `div` element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
