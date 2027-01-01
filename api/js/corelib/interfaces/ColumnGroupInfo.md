[@serenity-is/corelib](../README.md) / ColumnGroupInfo

# Interface: ColumnGroupInfo

Defined in: [src/base/propertyitem.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts)

A group of columns that the column of a [PropertyItem](PropertyItem.md) is in, see [PropertyItem.columnGroups](PropertyItem.md#columngroups).

## Properties

### headerCssClass?

> `optional` **headerCssClass**: `string`

CSS class for the header of the group.

***

### hint?

> `optional` **hint**: `string`

The tooltip of the header of the group, or its local text key.

***

### id?

> `optional` **id**: `string`

The id of the group, which is its path, e.g. `"2026/Q1"`. Adjacent columns whose groups have the same id share the header.

***

### title?

> `optional` **title**: `string`

The title of the group, or its local text key.
