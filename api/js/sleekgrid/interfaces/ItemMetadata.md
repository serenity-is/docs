[@serenity-is/sleekgrid](../README.md) / ItemMetadata

# Interface: ItemMetadata\<TItem\>

Defined in: [src/core/column.ts:238](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L238)

Row-level metadata that can influence rendering and interaction.
Returned by `DataView.getItemMetadata(row)`.

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### columns?

> `optional` **columns**: `object`

Defined in: [src/core/column.ts:242](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L242)

Per-column metadata overrides for this row.

#### Index Signature

\[`key`: `string`\]: [`ColumnMetadata`](ColumnMetadata.md)\<`TItem`\>

***

### cssClasses?

> `optional` **cssClasses**: `string`

Defined in: [src/core/column.ts:240](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L240)

Extra CSS classes applied to the row node.

***

### focusable?

> `optional` **focusable**: `boolean`

Defined in: [src/core/column.ts:244](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L244)

Whether any cell in the row can receive focus.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/column.ts:246](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L246)

Default formatter for all cells in the row.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/column.ts:251](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L251)

Legacy default formatter for the row.

#### Deprecated

Use [ItemMetadata.format](#format) instead.

***

### selectable?

> `optional` **selectable**: `boolean`

Defined in: [src/core/column.ts:253](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L253)

Whether any cell in the row can be selected.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Defined in: [src/core/column.ts:255](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L255)

Whether any cell in the row participates in tab navigation.
