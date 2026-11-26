[@serenity-is/corelib](../README.md) / QuickFilterBarDefaults

# Interface: QuickFilterBarDefaults

Defined in: [src/ui/datagrid/quickfilterbar.tsx:52](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L52)

The defaults of the quick filter bars, which an application can set once, see [QuickFilterBar.defaults](../classes/QuickFilterBar.md#defaults).

## Properties

### clearButton

> **clearButton**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:54](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L54)

The default of [QuickFilterBarOptions.clearButton](QuickFilterBarOptions.md#clearbutton). Default is true.

***

### collapseWidth

> **collapseWidth**: `number`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L61)

The width, in pixels, that a bar is collapsed below, see [QuickFilterBarOptions.collapsible](QuickFilterBarOptions.md#collapsible). Default is 768,
the width below which the filters with the hidden-xs class were hidden, which are collapsed instead while it is.

***

### collapsible

> **collapsible**: `boolean`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L56)

The default of [QuickFilterBarOptions.collapsible](QuickFilterBarOptions.md#collapsible). Default is true.

***

### created()?

> `optional` **created**: (`bar`) => `void`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L75)

Called when a bar is created, before its filters are added, e.g. to give it a class that changes how its filters
look. Not set by default.

#### Parameters

##### bar

[`QuickFilterBar`](../classes/QuickFilterBar.md)

#### Returns

`void`

***

### dateRangeFilter()?

> `optional` **dateRangeFilter**: (`field`, `title?`, `quickFilterParams?`) => [`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx:70](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L70)

Creates the quick filter of a date field that a grid makes from its columns, instead of
[QuickFilterBar.dateRange](../classes/QuickFilterBar.md#daterange), which has two date editors, e.g. one that edits the range in one input along with
the ranges that follow the current date, like the date range editor of Pro.Extensions. Not set by default.
The third argument is the quick filter params of the property item of the field. When `range` is false in them, e.g.
for a column that has `[QuickFilter(Range = false)]`, the filter should edit a single date, which matches an exact
value, instead of a range, see [QuickFilterBar.dateEqual](../classes/QuickFilterBar.md#dateequal).

#### Parameters

##### field

`string`

##### title?

`string`

##### quickFilterParams?

`any`

#### Returns

[`QuickFilter`](QuickFilter.md)\<[`Widget`](../classes/Widget.md)\<`any`\>, `any`\>

***

### filterAdded()?

> `optional` **filterAdded**: (`args`) => `void`

Defined in: [src/ui/datagrid/quickfilterbar.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx#L80)

Called when a filter is added to a bar, once its widget is created, which is when its type is loaded for a type
that is loaded later, e.g. to change how the filter looks. Not set by default.

#### Parameters

##### args

[`QuickFilterAddedArgs`](QuickFilterAddedArgs.md)

#### Returns

`void`
