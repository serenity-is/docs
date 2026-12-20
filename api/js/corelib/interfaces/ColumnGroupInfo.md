[@serenity-is/corelib](../README.md) / ColumnGroupInfo

# Interface: ColumnGroupInfo

Defined in: [src/base/propertyitem.ts:70](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L70)

A group of columns that the column of a [PropertyItem](PropertyItem.md) is in, see [PropertyItem.columnGroups](PropertyItem.md#columngroups).

## Properties

### headerCssClass?

> `optional` **headerCssClass**: `string`

Defined in: [src/base/propertyitem.ts:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L78)

CSS class for the header of the group.

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/base/propertyitem.ts:76](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L76)

The tooltip of the header of the group, or its local text key.

***

### id?

> `optional` **id**: `string`

Defined in: [src/base/propertyitem.ts:72](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L72)

The id of the group, which is its path, e.g. `"2026/Q1"`. Adjacent columns whose groups have the same id share the header.

***

### title?

> `optional` **title**: `string`

Defined in: [src/base/propertyitem.ts:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/propertyitem.ts#L74)

The title of the group, or its local text key.
