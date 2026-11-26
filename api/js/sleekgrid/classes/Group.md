[@serenity-is/sleekgrid](../README.md) / Group

# Class: Group\<TEntity\>

Defined in: [src/core/group.ts:37](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L37)

Represents a group of rows produced by a `DataView` grouping.

## Extends

- [`NonDataRow`](NonDataRow.md)

## Type Parameters

### TEntity

`TEntity` = `any`

Row item type being grouped.

## Constructors

### Constructor

> **new Group**\<`TEntity`\>(): `Group`\<`TEntity`\>

#### Returns

`Group`\<`TEntity`\>

#### Inherited from

[`NonDataRow`](NonDataRow.md).[`constructor`](NonDataRow.md#constructor)

## Properties

### \_\_group

> `readonly` **\_\_group**: `true` = `true`

Defined in: [src/core/group.ts:39](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L39)

Marker flag identifying this row as a group header.

***

### \_\_nonDataRow

> **\_\_nonDataRow**: `boolean` = `true`

Defined in: [src/core/base.ts:11](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/base.ts#L11)

Marker flag used at runtime to identify non-data rows.
Checked by the grid and `DataView` to skip data-specific handling.

#### Inherited from

[`NonDataRow`](NonDataRow.md).[`__nonDataRow`](NonDataRow.md#__nondatarow)

***

### collapsed

> **collapsed**: `boolean` = `false`

Defined in: [src/core/group.ts:59](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L59)

Whether the group is currently collapsed (children hidden).

***

### count

> **count**: `number` = `0`

Defined in: [src/core/group.ts:49](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L49)

Number of leaf rows in the group (excluding group headers/totals).

***

### formatValue()

> **formatValue**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Defined in: [src/core/group.ts:82](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L82)

Formatter that renders the group value as text.

#### Parameters

##### ctx

[`FormatterContext`](../interfaces/FormatterContext.md)\<`Group`\<`TEntity`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### groupingKey

> **groupingKey**: `string`

Defined in: [src/core/group.ts:79](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L79)

Unique key used to identify the group; pass to `DataView.collapseGroup()` / `expandGroup()`.

***

### groups

> **groups**: `Group`\<`TEntity`\>[]

Defined in: [src/core/group.ts:74](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L74)

Child groups when multiple grouping levels are active.

***

### level

> **level**: `number` = `0`

Defined in: [src/core/group.ts:44](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L44)

Grouping level, starting with `0` for top-level groups.

***

### rows

> **rows**: `TEntity`[] = `[]`

Defined in: [src/core/group.ts:69](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L69)

Leaf rows that are part of the group.

***

### totals

> **totals**: [`GroupTotals`](GroupTotals.md)\<`TEntity`\>

Defined in: [src/core/group.ts:64](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L64)

Associated totals row for the group, if aggregation is enabled.

***

### value

> **value**: `any`

Defined in: [src/core/group.ts:54](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L54)

Grouping value that all rows in this group share (e.g. the field value).

## Methods

### equals()

> **equals**(`group`): `boolean`

Defined in: [src/core/group.ts:89](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L89)

Compares two groups by `value`, `count` and `collapsed` state.

#### Parameters

##### group

`Group`

Group instance to compare to.

#### Returns

`boolean`

`true` if the groups are equal by the above fields.
