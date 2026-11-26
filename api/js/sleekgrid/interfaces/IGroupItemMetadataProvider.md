[@serenity-is/sleekgrid](../README.md) / IGroupItemMetadataProvider

# Interface: IGroupItemMetadataProvider

Defined in: [src/core/group.ts:10](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L10)

The metadata hooks of a group item metadata provider, i.e. what a view and a grid need from it to
render the rows of a grouping. Implemented by `GroupItemMetadataProvider`, which is a grid plugin,
so the grid and the view can share the same instance.

## Methods

### getDataRowMetadata()?

> `optional` **getDataRowMetadata**(`row`, `level`, `baseMetadata?`): [`ItemMetadata`](ItemMetadata.md)

Defined in: [src/core/group.ts:30](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L30)

Returns the metadata of a data row that is inside a group, e.g. its indentation.

#### Parameters

##### row

`number`

The row index in the view.

##### level

`number`

The grouping level of the row.

##### baseMetadata?

[`ItemMetadata`](ItemMetadata.md)

The metadata the view has already built for the row, if any.

#### Returns

[`ItemMetadata`](ItemMetadata.md)

Metadata for the row, or `null` when there is none.

***

### getGroupRowMetadata()

> **getGroupRowMetadata**(`item`): [`ItemMetadata`](ItemMetadata.md)

Defined in: [src/core/group.ts:16](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L16)

Returns the metadata of the row of a group.

#### Parameters

##### item

[`Group`](../classes/Group.md)

The group of the row.

#### Returns

[`ItemMetadata`](ItemMetadata.md)

Metadata describing how the row should be rendered.

***

### getTotalsRowMetadata()

> **getTotalsRowMetadata**(`item`): [`ItemMetadata`](ItemMetadata.md)

Defined in: [src/core/group.ts:22](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/group.ts#L22)

Returns the metadata of the row that shows the totals of a group.

#### Parameters

##### item

[`IGroupTotals`](IGroupTotals.md)

The totals of the row.

#### Returns

[`ItemMetadata`](ItemMetadata.md)

Metadata describing how the row should be rendered.
