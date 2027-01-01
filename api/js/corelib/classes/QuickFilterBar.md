[@serenity-is/corelib](../README.md) / QuickFilterBar

# Class: QuickFilterBar\<P\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx)

A bar that renders quick filters for a grid, including date ranges, boolean
toggles, and custom filter widgets, and submits their values with list requests.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`QuickFilterBarOptions`](../interfaces/QuickFilterBarOptions.md) = [`QuickFilterBarOptions`](../interfaces/QuickFilterBarOptions.md)

Options type for the widget.

## Constructors

### Constructor

> **new QuickFilterBar**\<`P`\>(`props`): `QuickFilterBar`\<`P`\>

Creates a quick filter bar and adds all configured filters.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props including the filter definitions.

#### Returns

`QuickFilterBar`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### onChange()

> **onChange**: (`e`) => `void`

Callback invoked when a quick filter value changes.

#### Parameters

##### e

`Event`

#### Returns

`void`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

***

### defaults

> `readonly` `static` **defaults**: [`QuickFilterBarDefaults`](../interfaces/QuickFilterBarDefaults.md)

The defaults of the quick filter bars, see [QuickFilterBarDefaults](../interfaces/QuickFilterBarDefaults.md).

## Methods

### add()

> **add**\<`TWidget`, `TOptions`\>(`opt`): `TWidget`

Adds a quick filter widget to the bar and wires its submit handler.

#### Type Parameters

##### TWidget

`TWidget` *extends* [`Widget`](Widget.md)\<`any`\>

##### TOptions

`TOptions`

#### Parameters

##### opt

[`QuickFilter`](../interfaces/QuickFilter.md)\<`TWidget`, `TOptions`\>

Quick filter definition.

#### Returns

`TWidget`

The created widget instance, or a placeholder if the type of the widget has to be loaded.

***

### addBoolean()

> **addBoolean**(`field`, `title?`, `yes?`, `no?`): [`SelectEditor`](SelectEditor.md)

Adds a boolean quick filter for the specified field.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

##### yes?

`string`

Optional text for the true option.

##### no?

`string`

Optional text for the false option.

#### Returns

[`SelectEditor`](SelectEditor.md)

The created select editor.

***

### addDateRange()

> **addDateRange**(`field`, `title?`): [`DateEditor`](DateEditor.md)

Adds a date range quick filter for the specified field.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

#### Returns

[`DateEditor`](DateEditor.md)

The created date editor.

***

### addDateTimeRange()

> **addDateTimeRange**(`field`, `title?`): [`DateTimeEditor`](DateTimeEditor.md)\<[`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

Adds a date-time range quick filter for the specified field.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

#### Returns

[`DateTimeEditor`](DateTimeEditor.md)\<[`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

The created date-time editor.

***

### addSeparator()

> **addSeparator**(): `void`

Adds a visual separator to the bar.

#### Returns

`void`

***

### clear()

> **clear**(): `void`

Clears all the filters of the bar, as its clear button does, and tells the change once, e.g. to the grid, which
reloads its rows, instead of once for each filter. A filter that saves its state, e.g. a date range, is cleared by
loading an empty state, and any other one by an empty value.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Cleans up submit handlers and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### find()

> **find**\<`TWidget`\>(`type`, `field`): `TWidget`

Finds the widget instance for a quick filter by field name.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### type

\{ new (...`args`): `TWidget`; \}

Widget constructor type.

##### field

`string`

Field name of the quick filter.

#### Returns

`TWidget`

The widget instance.

***

### getEditorsLoading()

> **getEditorsLoading**(): `Promise`\<`void`\> \| `null`

Gets a promise for the editors of the filters that are still loading, as their types are loaded on demand, or as
they defer their initialization, e.g. loading their lookups, see [QuickFilterBarOptions.deferInit](../interfaces/QuickFilterBarOptions.md#deferinit), so that
their values, e.g. the initial ones or the ones of a restored state, are set once they have their items.

#### Returns

`Promise`\<`void`\> \| `null`

The promise, or null when all the editors are loaded.

***

### onSubmit()

> **onSubmit**(`request`): `void`

Invokes all registered submit handlers with the given list request.

#### Parameters

##### request

[`ListRequest`](../interfaces/ListRequest.md)

The list request being prepared.

#### Returns

`void`

***

### setExpanded()

> **setExpanded**(`expanded`): `void`

Opens or closes the filters while the bar is collapsed, as its "Filters" button does.

#### Parameters

##### expanded

`boolean`

Whether the filters are opened.

#### Returns

`void`

***

### setNarrow()

> **setNarrow**(`narrow`): `void`

Sets whether the bar is narrow, when its filters, except the pinned ones, are collapsed behind its "Filters"
button, which it does by itself as its width changes, see [QuickFilterBarOptions.collapsible](../interfaces/QuickFilterBarOptions.md#collapsible).

#### Parameters

##### narrow

`boolean`

Whether the bar is narrow.

#### Returns

`void`

***

### tryFind()

> **tryFind**\<`TWidget`\>(`type`, `field`): `TWidget`

Tries to find the widget instance for a quick filter by field name.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### type

\{ new (...`args`): `TWidget`; \}

Widget constructor type.

##### field

`string`

Field name of the quick filter.

#### Returns

`TWidget`

The widget instance, or null if not found.

***

### updateClearButton()

> `protected` **updateClearButton**(): `void`

Shows the clear button while any filter is applied, and keeps it after the last filter.

#### Returns

`void`

***

### updateToggleButton()

> `protected` **updateToggleButton**(): `void`

Shows the "Filters" button while the bar is narrow and it has a filter to collapse, with how many of those
filters are applied, and keeps it at the start of the bar.

#### Returns

`void`

***

### boolean()

> `static` **boolean**(`field`, `title?`, `yes?`, `no?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`SelectEditor`](SelectEditor.md), [`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)\>

Creates a boolean quick filter definition for the specified field.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

##### yes?

`string`

Optional text for the true option.

##### no?

`string`

Optional text for the false option.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`SelectEditor`](SelectEditor.md), [`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)\>

A quick filter definition for a boolean value.

***

### dateEqual()

> `static` **dateEqual**(`field`, `title?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateEditor`](DateEditor.md), [`DateEditorOptions`](../interfaces/DateEditorOptions.md)\>

Creates a quick filter of a date field that matches a single date, e.g. the orders of a day. Its value goes to the
equality filter of the request by default, so the field has to be equal to it. It is the filter of a date column
that tells its quick filter not to edit a range, see [QuickFilterBar.dateRange](#daterange) and
`QuickFilterAttribute.Range`.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateEditor`](DateEditor.md), [`DateEditorOptions`](../interfaces/DateEditorOptions.md)\>

A quick filter definition for a single date.

***

### dateRange()

> `static` **dateRange**(`field`, `title?`, `quickFilterParams?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateEditor`](DateEditor.md), [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

Creates a date range quick filter definition for the specified field.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

##### quickFilterParams?

`any`

The quick filter params of the column of the field, if any. When `range` is false in
them, e.g. for a column that has `[QuickFilter(Range = false)]`, the filter of a single date is returned instead.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateEditor`](DateEditor.md), [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

A quick filter definition for a date range, or for a single date.

***

### dateTimeRange()

> `static` **dateTimeRange**(`field`, `title?`, `useUtc?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateTimeEditor`](DateTimeEditor.md), [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

Creates a date-time range quick filter definition for the specified field.

#### Parameters

##### field

`string`

Field name the filter is bound to.

##### title?

`string`

Optional display title.

##### useUtc?

`boolean`

Whether the editor should use UTC values.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateTimeEditor`](DateTimeEditor.md), [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

A quick filter definition for a date-time range.

***

### getItemData()

> `static` **getItemData**\<`TWidget`\>(`filterItem`): [`QuickFilterItemData`](../interfaces/QuickFilterItemData.md)\<`TWidget`\> \| `undefined`

Returns the per-item data attached to a quick filter element, if any.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### filterItem

`Node`

The quick filter container element.

#### Returns

[`QuickFilterItemData`](../interfaces/QuickFilterItemData.md)\<`TWidget`\> \| `undefined`

The item data, or undefined if none was attached.

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
