[@serenity-is/corelib](../README.md) / QuickFilterAddedArgs

# Interface: QuickFilterAddedArgs

Defined in: [src/ui/datagrid/quickfilterbar.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L56)

What [QuickFilterBarDefaults.filterAdded](QuickFilterBarDefaults.md#filteradded) is called with, for a filter that is added to a bar.

## Properties

### bar

> **bar**: [`QuickFilterBar`](../classes/QuickFilterBar.md)

Defined in: [src/ui/datagrid/quickfilterbar.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L58)

The bar.

***

### element

> **element**: `HTMLElement`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L62)

The element of the filter, which holds its label and its widget.

***

### filter

> **filter**: [`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L60)

The definition of the filter.

***

### label

> **label**: `HTMLElement`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L64)

The label of the filter.

***

### widget

> **widget**: [`Widget`](../classes/Widget.md)\<`any`\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx:66](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L66)

The widget of the filter, which is created by then, also when its type was loaded later.
