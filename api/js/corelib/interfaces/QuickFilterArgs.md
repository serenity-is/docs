[@serenity-is/corelib](../README.md) / QuickFilterArgs

# Interface: QuickFilterArgs\<TWidget\>

Defined in: [src/ui/datagrid/quickfilter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilter.ts)

Arguments passed to a quick filter handler when a list request is prepared.

## Type Parameters

### TWidget

`TWidget`

The widget type that backs the quick filter.

## Properties

### active?

> `optional` **active**: `boolean`

Whether the filter is currently considered active.

***

### equalityFilter?

> `optional` **equalityFilter**: `any`

Equality filter value derived from the widget, if any.

***

### field?

> `optional` **field**: `string`

Field name the filter is bound to.

***

### handled?

> `optional` **handled**: `boolean`

When set, the framework skips default equality-filter handling.

***

### request?

> `optional` **request**: [`ListRequest`](ListRequest.md)

Current list request being built; handler may mutate criteria.

***

### value?

> `optional` **value**: `any`

Canonical value of the filter.

***

### widget?

> `optional` **widget**: `TWidget`

Widget instance for the quick filter, if created.
