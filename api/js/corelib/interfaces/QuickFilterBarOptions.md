[@serenity-is/corelib](../README.md) / QuickFilterBarOptions

# Interface: QuickFilterBarOptions

Defined in: [src/ui/datagrid/quickfilterbar.tsx:17](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L17)

Options for the [QuickFilterBar](../classes/QuickFilterBar.md) widget.

## Properties

### clearButton?

> `optional` **clearButton**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:28](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L28)

Whether the bar has a button at its end that clears all its filters, which is shown while any of them is applied.
Default is [QuickFilterBarDefaults.clearButton](QuickFilterBarDefaults.md#clearbutton).

***

### collapsible?

> `optional` **collapsible**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L35)

Whether the filters are collapsed behind a "Filters" button while the bar is narrower than
[QuickFilterBarDefaults.collapseWidth](QuickFilterBarDefaults.md#collapsewidth), e.g. on a phone. The button shows how many filters are applied,
and opens the filters, one in each row. The filters that are pinned, see [QuickFilter.pinned](QuickFilter.md#pinned), stay visible.
Default is [QuickFilterBarDefaults.collapsible](QuickFilterBarDefaults.md#collapsible).

***

### deferInit?

> `optional` **deferInit**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L42)

Asks the editors of the filters whose classes support both (see Widget.isDeferredInit) to defer their
initialization (true), e.g. to load their lookups asynchronously, which a grid that defers its own sets, or to
initialize in their constructors (false); [QuickFilterBar.getEditorsLoading](../classes/QuickFilterBar.md#geteditorsloading) waits for the ones that defer
it. The bar itself always initializes in its constructor.

***

### filters

> **filters**: [`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>[]

Defined in: [src/ui/datagrid/quickfilterbar.tsx:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L19)

Quick filter definitions to render in the bar.

***

### getTitle()?

> `optional` **getTitle**: (`filter`) => `string`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:21](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L21)

Optional callback that returns the display title for a filter.

#### Parameters

##### filter

[`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

#### Returns

`string`

***

### idPrefix?

> `optional` **idPrefix**: `string`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L23)

Prefix used for generated element ids; defaults to the widget unique name.
