[@serenity-is/corelib](../README.md) / SlickPager

# Class: SlickPager\<P\>

Defined in: [src/ui/datagrid/slickpager.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/slickpager.tsx)

Pager widget for SlickGrid / SleekGrid views that provides page navigation, page size selection, and
status information. A view that shows a range of the rows instead of a page of them, e.g. the rows it
has loaded as the grid is scrolled, gets no page navigation, and a status that tells of its range.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`PagerOptions`](../interfaces/PagerOptions.md) = [`PagerOptions`](../interfaces/PagerOptions.md)

Options type for the widget.

## Constructors

### Constructor

> **new SlickPager**\<`P`\>(`props`): `SlickPager`\<`P`\>

Creates a pager for the view specified in the options.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props including the view to page.

#### Returns

`SlickPager`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

***

### defaults

> `readonly` `static` **defaults**: [`PagerOptions`](../interfaces/PagerOptions.md)

The defaults of the options of every pager, which a pager or an application can change, e.g. to
bring back the first and last page buttons that most pagers leave out, as the page box takes a
number anyway.

## Methods

### \_changePage()

> **\_changePage**(`ctype`): `boolean`

Changes the current page based on the requested navigation action.

#### Parameters

##### ctype

`string`

Navigation action: "first", "prev", "next", "last", or "input".

#### Returns

`boolean`

True if the page change was handled, false otherwise.

***

### \_updatePager()

> **\_updatePager**(): `void`

Refreshes the pager UI from the current view paging info.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Removes the subscription to the view, so a view that outlives its pager does not keep updating it.
The grid binding of a scroll view is left alone, as the view belongs to the grid, which may set
another pager for it.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### getRowRange()

> `protected` **getRowRange**(`info`): [`PagingRowRange`](../interfaces/PagingRowRange.md)

Gets the rows the pager tells of, which the view gives for a range view, and are the rows of its
current page for a paged one.

#### Parameters

##### info

[`PagingInfo`](../interfaces/PagingInfo.md)

The paging info of the view.

#### Returns

[`PagingRowRange`](../interfaces/PagingRowRange.md)

The rows, or null when there are none.

***

### setDisabled()

> `protected` **setDisabled**(`button`, `disabled`): `void`

Dims a navigation button that can't go anywhere, and tells it to assistive technology.

#### Parameters

##### button

`HTMLDivElement`

The button to set the state of.

##### disabled

`boolean`

Whether the button is disabled.

#### Returns

`void`

***

### updateExtra()

> `protected` **updateExtra**(`info`): `void`

Shows the extra content the grid or the view gives before the controls, e.g. the totals of the page
and of all the rows. A string is text, an element or a fragment is appended as it is, so the pager
never parses markup. It is only rendered again when the content changes.

#### Parameters

##### info

[`PagingInfo`](../interfaces/PagingInfo.md)

The paging info of the view.

#### Returns

`void`

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
