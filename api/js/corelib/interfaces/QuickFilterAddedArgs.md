[@serenity-is/corelib](../README.md) / QuickFilterAddedArgs

# Interface: QuickFilterAddedArgs

Defined in: [src/ui/datagrid/quickfilterbar.tsx:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L38)

What [QuickFilterBarDefaults.filterAdded](QuickFilterBarDefaults.md#filteradded) is called with, for a filter that is added to a bar.

## Properties

### bar

> **bar**: [`QuickFilterBar`](../classes/QuickFilterBar.md)

Defined in: [src/ui/datagrid/quickfilterbar.tsx:40](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L40)

The bar.

***

### element

> **element**: `HTMLElement`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:44](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L44)

The element of the filter, which holds its label and its widget.

***

### filter

> **filter**: [`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L42)

The definition of the filter.

***

### label

> **label**: `HTMLElement`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:46](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L46)

The label of the filter.

***

### widget

> **widget**: [`Widget`](../classes/Widget.md)\<`any`\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L48)

The widget of the filter, which is created by then, also when its type was loaded later.
