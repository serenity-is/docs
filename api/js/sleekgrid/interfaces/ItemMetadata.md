[@serenity-is/sleekgrid](../README.md) / ItemMetadata

# Interface: ItemMetadata\<TItem\>

Defined in: [src/core/column.ts:181](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L181)

Row-level metadata that can influence rendering and interaction.
Returned by `DataView.getItemMetadata(row)`.

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### columns?

> `optional` **columns**: `object`

Defined in: [src/core/column.ts:185](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L185)

Per-column metadata overrides for this row.

#### Index Signature

\[`key`: `string`\]: [`ColumnMetadata`](ColumnMetadata.md)\<`TItem`\>

***

### cssClasses?

> `optional` **cssClasses**: `string`

Defined in: [src/core/column.ts:183](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L183)

Extra CSS classes applied to the row node.

***

### focusable?

> `optional` **focusable**: `boolean`

Defined in: [src/core/column.ts:187](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L187)

Whether any cell in the row can receive focus.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/column.ts:189](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L189)

Default formatter for all cells in the row.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/column.ts:194](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L194)

Legacy default formatter for the row.

#### Deprecated

Use [ItemMetadata.format](#format) instead.

***

### selectable?

> `optional` **selectable**: `boolean`

Defined in: [src/core/column.ts:196](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L196)

Whether any cell in the row can be selected.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Defined in: [src/core/column.ts:198](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L198)

Whether any cell in the row participates in tab navigation.
