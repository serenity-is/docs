[@serenity-is/corelib](../README.md) / GroupInfo

# Interface: GroupInfo\<TItem\>

Defined in: [src/slick/slicktypes.ts:29](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L29)

Configuration for a single grouping level.

## Type Parameters

### TItem

`TItem`

## Properties

### aggregateChildGroups?

> `optional` **aggregateChildGroups**: `boolean`

Defined in: [src/slick/slicktypes.ts:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L47)

Whether to aggregate child groups as well.

***

### aggregateCollapsed?

> `optional` **aggregateCollapsed**: `boolean`

Defined in: [src/slick/slicktypes.ts:49](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L49)

Whether collapsed groups still show aggregates.

***

### aggregateEmpty?

> `optional` **aggregateEmpty**: `boolean`

Defined in: [src/slick/slicktypes.ts:51](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L51)

Whether empty groups still show aggregates.

***

### aggregators?

> `optional` **aggregators**: [`IAggregator`](IAggregator.md)[]

Defined in: [src/slick/slicktypes.ts:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L45)

Aggregators applied to this group level.

***

### collapsed?

> `optional` **collapsed**: `boolean`

Defined in: [src/slick/slicktypes.ts:53](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L53)

True if groups start collapsed.

***

### comparer()?

> `optional` **comparer**: (`a`, `b`) => `number`

Defined in: [src/slick/slicktypes.ts:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L43)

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

Defined in: [src/slick/slicktypes.ts:59](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L59)

Where the totals of a group of this level are shown, e.g. the aggregates of the summary columns:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). Defaults to `true`.

***

### format()?

> `optional` **format**: (`ctx`) => `FormatterResult`

Defined in: [src/slick/slicktypes.ts:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L39)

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

Defined in: [src/slick/slicktypes.ts:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L41)

#### Parameters

##### group

`Group`\<`TItem`\>

Group object.

#### Returns

`string`

Formatted group title.

#### Deprecated

Use `format` instead.

***

### getter?

> `optional` **getter**: `string` \| (`item`) => `any`

Defined in: [src/slick/slicktypes.ts:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L31)

Field name or getter for the group value.

***

### getterIsAFn?

> `optional` **getterIsAFn**: `boolean`

Defined in: [src/slick/slicktypes.ts:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L33)

True if `getter` is a function.

***

### lazyTotalsCalculation?

> `optional` **lazyTotalsCalculation**: `boolean`

Defined in: [src/slick/slicktypes.ts:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L61)

True to calculate totals lazily.

***

### predefinedValues?

> `optional` **predefinedValues**: `any`[]

Defined in: [src/slick/slicktypes.ts:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/slicktypes.ts#L63)

Predefined group values to ensure groups exist even without data.
