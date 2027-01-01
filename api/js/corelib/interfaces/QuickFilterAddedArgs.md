[@serenity-is/corelib](../README.md) / QuickFilterAddedArgs

# Interface: QuickFilterAddedArgs

Defined in: [src/ui/datagrid/quickfilterbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx)

What [QuickFilterBarDefaults.filterAdded](QuickFilterBarDefaults.md#filteradded) is called with, for a filter that is added to a bar.

## Properties

### bar

> **bar**: [`QuickFilterBar`](../classes/QuickFilterBar.md)

The bar.

***

### element

> **element**: `HTMLElement`

The element of the filter, which holds its label and its widget.

***

### filter

> **filter**: [`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

The definition of the filter.

***

### label

> **label**: `HTMLElement`

The label of the filter.

***

### widget

> **widget**: [`Widget`](../classes/Widget.md)\<`any`\>

The widget of the filter, which is created by then, also when its type was loaded later.
