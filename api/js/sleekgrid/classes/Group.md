[@serenity-is/sleekgrid](../README.md) / Group

# Class: Group\<TEntity\>

Defined in: [src/core/group.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts)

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

Marker flag identifying this row as a group header.

***

### \_\_nonDataRow

> **\_\_nonDataRow**: `boolean` = `true`

Marker flag used at runtime to identify non-data rows.
Checked by the grid and `DataView` to skip data-specific handling.

#### Inherited from

[`NonDataRow`](NonDataRow.md).[`__nonDataRow`](NonDataRow.md#__nondatarow)

***

### collapsed

> **collapsed**: `boolean` = `false`

Whether the group is currently collapsed (children hidden).

***

### count

> **count**: `number` = `0`

Number of leaf rows in the group (excluding group headers/totals).

***

### formatValue()

> **formatValue**: (`ctx`) => [`FormatterResult`](../type-aliases/FormatterResult.md)

Formatter that renders the group value as text.

#### Parameters

##### ctx

[`FormatterContext`](../interfaces/FormatterContext.md)\<`Group`\<`TEntity`\>\>

#### Returns

[`FormatterResult`](../type-aliases/FormatterResult.md)

***

### groupingKey

> **groupingKey**: `string`

Unique key used to identify the group; pass to `DataView.collapseGroup()` / `expandGroup()`.

***

### groups

> **groups**: `Group`\<`TEntity`\>[]

Child groups when multiple grouping levels are active.

***

### level

> **level**: `number` = `0`

Grouping level, starting with `0` for top-level groups.

***

### rows

> **rows**: `TEntity`[] = `[]`

Leaf rows that are part of the group.

***

### totals

> **totals**: [`GroupTotals`](GroupTotals.md)\<`TEntity`\>

Associated totals row for the group, if aggregation is enabled.

***

### value

> **value**: `any`

Grouping value that all rows in this group share (e.g. the field value).

## Methods

### equals()

> **equals**(`group`): `boolean`

Compares two groups by `value`, `count` and `collapsed` state.

#### Parameters

##### group

`Group`

Group instance to compare to.

#### Returns

`boolean`

`true` if the groups are equal by the above fields.
