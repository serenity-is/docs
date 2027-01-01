[@serenity-is/corelib](../README.md) / GroupInfo

# Interface: GroupInfo\<TItem\>

Defined in: [src/slick/slicktypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts)

Configuration for a single grouping level.

## Type Parameters

### TItem

`TItem`

## Properties

### aggregateChildGroups?

> `optional` **aggregateChildGroups**: `boolean`

Whether to aggregate child groups as well.

***

### aggregateCollapsed?

> `optional` **aggregateCollapsed**: `boolean`

Whether collapsed groups still show aggregates.

***

### aggregateEmpty?

> `optional` **aggregateEmpty**: `boolean`

Whether empty groups still show aggregates.

***

### aggregators?

> `optional` **aggregators**: [`IAggregator`](IAggregator.md)[]

Aggregators applied to this group level.

***

### collapsed?

> `optional` **collapsed**: `boolean`

True if groups start collapsed.

***

### comparer()?

> `optional` **comparer**: (`a`, `b`) => `number`

Comparator for group ordering.

#### Parameters

##### a

`Group`\<`TItem`\>

First group.

##### b

`Group`\<`TItem`\>

Second group.

#### Returns

`number`

Negative / zero / positive.

***

### displayTotalsRow?

> `optional` **displayTotalsRow**: `boolean` \| `"groupheader"`

Where the totals of a group of this level are shown, e.g. the aggregates of the summary columns:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). Defaults to `true`.

***

### format()?

> `optional` **format**: (`ctx`) => `FormatterResult`

Formats the group header. Note: group value is in `ctx.item.value`, not `ctx.value`.

#### Parameters

##### ctx

`FormatterContext`\<`Group`\<`TItem`\>\>

Formatter context for the group row.

#### Returns

`FormatterResult`

Formatter result.

***

### ~~formatter()?~~

> `optional` **formatter**: (`group`) => `string`

#### Deprecated

Use `format` instead.

#### Parameters

##### group

`Group`\<`TItem`\>

Group object.

#### Returns

`string`

Formatted group title.

***

### getter?

> `optional` **getter**: `string` \| ((`item`) => `any`)

Field name or getter for the group value.

***

### getterIsAFn?

> `optional` **getterIsAFn**: `boolean`

True if `getter` is a function.

***

### lazyTotalsCalculation?

> `optional` **lazyTotalsCalculation**: `boolean`

True to calculate totals lazily.

***

### predefinedValues?

> `optional` **predefinedValues**: `any`[]

Predefined group values to ensure groups exist even without data.
