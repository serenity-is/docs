[@serenity-is/corelib](../README.md) / QuickFilterBarOptions

# Interface: QuickFilterBarOptions

Defined in: [src/ui/datagrid/quickfilterbar.tsx:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L16)

Options for the [QuickFilterBar](../classes/QuickFilterBar.md) widget.

## Properties

### clearButton?

> `optional` **clearButton**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L27)

Whether the bar has a button at its end that clears all its filters, which is shown while any of them is applied.
Default is [QuickFilterBarDefaults.clearButton](QuickFilterBarDefaults.md#clearbutton).

***

### collapsible?

> `optional` **collapsible**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:34](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L34)

Whether the filters are collapsed behind a "Filters" button while the bar is narrower than
[QuickFilterBarDefaults.collapseWidth](QuickFilterBarDefaults.md#collapsewidth), e.g. on a phone. The button shows how many filters are applied,
and opens the filters, one in each row. The filters that are pinned, see [QuickFilter.pinned](QuickFilter.md#pinned), stay visible.
Default is [QuickFilterBarDefaults.collapsible](QuickFilterBarDefaults.md#collapsible).

***

### filters

> **filters**: [`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>[]

Defined in: [src/ui/datagrid/quickfilterbar.tsx:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L18)

Quick filter definitions to render in the bar.

***

### getTitle()?

> `optional` **getTitle**: (`filter`) => `string`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L20)

Optional callback that returns the display title for a filter.

#### Parameters

##### filter

[`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

#### Returns

`string`

***

### idPrefix?

> `optional` **idPrefix**: `string`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L22)

Prefix used for generated element ids; defaults to the widget unique name.
