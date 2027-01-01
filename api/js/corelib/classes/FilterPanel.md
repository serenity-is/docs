[@serenity-is/corelib](../README.md) / FilterPanel

# Class: FilterPanel\<P\>

Defined in: [src/ui/filtering/filterpanel.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterpanel.tsx)

A panel for building filter criteria with multiple filter lines.

## Extends

- [`FilterWidgetBase`](FilterWidgetBase.md)\<`P`\>

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new FilterPanel**\<`P`\>(`props`): `FilterPanel`\<`P`\>

Creates a filter panel.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props.

#### Returns

`FilterPanel`\<`P`\>

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`constructor`](FilterWidgetBase.md#constructor)

## Properties

### updateStoreOnReset

> **updateStoreOnReset**: `boolean`

Whether the store is updated when the panel is reset.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`[Symbol.typeInfo]`](FilterWidgetBase.md#symboltypeinfo)

## Accessors

### hasErrors

#### Get Signature

> **get** **hasErrors**(): `boolean`

Whether the panel has validation errors.

##### Returns

`boolean`

True when errors exist.

***

### showInitialLine

#### Get Signature

> **get** **showInitialLine**(): `boolean`

Whether an initial empty line is shown.

##### Returns

`boolean`

True when shown.

#### Set Signature

> **set** **showInitialLine**(`value`): `void`

Sets whether an initial empty line is shown.

##### Parameters

###### value

`boolean`

***

### showSearchButton

#### Get Signature

> **get** **showSearchButton**(): `boolean`

Whether the search button is shown.

##### Returns

`boolean`

True when shown.

#### Set Signature

> **set** **showSearchButton**(`value`): `void`

Sets whether the search button is shown.

##### Parameters

###### value

`boolean`

## Methods

### addButtonClick()

> `protected` **addButtonClick**(`e`): `void`

Handles the add-button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### addEmptyRow()

> `protected` **addEmptyRow**(`popupField`): `HTMLElement`

Adds an empty filter row.

#### Parameters

##### popupField

`boolean`

Whether to open the field dropdown.

#### Returns

`HTMLElement`

The new row element.

***

### andOrClick()

> `protected` **andOrClick**(`e`): `void`

Handles the and/or toggle click.

#### Parameters

##### e

`Event`

The click event.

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

### deleteRowClick()

> `protected` **deleteRowClick**(`e`): `void`

Handles the delete-row click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Updates the rows when the filter store changes.

#### Returns

`void`

#### Overrides

[`FilterWidgetBase`](FilterWidgetBase.md).[`filterStoreChanged`](FilterWidgetBase.md#filterstorechanged)

***

### findEmptyRow()

> `protected` **findEmptyRow**(): `HTMLElement`

Finds an empty row, if any.

#### Returns

`HTMLElement`

The empty row element, or null.

***

### get\_hasErrors()

> `protected` **get\_hasErrors**(): `boolean`

Whether the panel has validation errors.

#### Returns

`boolean`

True when errors exist.

***

### getFieldFor()

> `protected` **getFieldFor**(`row`): [`PropertyItem`](../interfaces/PropertyItem.md)

Returns the field for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The field, or null.

***

### getFilteringFor()

> `protected` **getFilteringFor**(`row`): [`IFiltering`](IFiltering.md)

Returns the filtering handler for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

[`IFiltering`](IFiltering.md)

The filtering handler, or null.

***

### leftRightParenClick()

> `protected` **leftRightParenClick**(`e`): `void`

Handles the left/right parenthesis click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### onRowFieldChange()

> `protected` **onRowFieldChange**(`e`): `void`

Handles the field change event.

#### Parameters

##### e

`Event`

The change event.

#### Returns

`void`

***

### onRowOperatorChange()

> `protected` **onRowOperatorChange**(`e`): `void`

Handles the operator change event.

#### Parameters

##### e

`Event`

The change event.

#### Returns

`void`

***

### populateOperatorList()

> `protected` **populateOperatorList**(`row`): `void`

Populates the operator list for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### removeFiltering()

> `protected` **removeFiltering**(`row`): `void`

Removes the filtering handler from a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the filter panel contents.

#### Returns

`any`

The rendered content.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### resetButtonClick()

> `protected` **resetButtonClick**(`e`): `void`

Handles the reset-button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### rowFieldChange()

> `protected` **rowFieldChange**(`row`): `void`

Handles a field change for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### rowOperatorChange()

> `protected` **rowOperatorChange**(`row`): `void`

Handles an operator change for a row.

#### Parameters

##### row

`HTMLElement`

The row element.

#### Returns

`void`

***

### search()

> **search**(): `void`

Builds filter lines from the current rows and updates the store.

#### Returns

`void`

***

### searchButtonClick()

> `protected` **searchButtonClick**(`e`): `void`

Handles the search button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### updateButtons()

> `protected` **updateButtons**(): `void`

Updates the visibility of the search and reset buttons.

#### Returns

`void`

***

### updateParens()

> `protected` **updateParens**(): `void`

Updates the parenthesis indicators for all rows.

#### Returns

`void`

***

### updateRowsFromStore()

> **updateRowsFromStore**(): `void`

Rebuilds the filter rows from the store.

#### Returns

`void`

## Inherited Members

From [`FilterWidgetBase`](FilterWidgetBase.md): [`destroy`](FilterWidgetBase.md#destroy), [`get_store`](FilterWidgetBase.md#get_store), [`set_store`](FilterWidgetBase.md#set_store)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
