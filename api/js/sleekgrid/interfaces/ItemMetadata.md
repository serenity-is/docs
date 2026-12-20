[@serenity-is/sleekgrid](../README.md) / ItemMetadata

# Interface: ItemMetadata\<TItem\>

Defined in: [src/core/column.ts:200](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L200)

Row-level metadata that can influence rendering and interaction.
Returned by `DataView.getItemMetadata(row)`.

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### columns?

> `optional` **columns**: `object`

Defined in: [src/core/column.ts:204](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L204)

Per-column metadata overrides for this row.

#### Index Signature

\[`key`: `string`\]: [`ColumnMetadata`](ColumnMetadata.md)\<`TItem`\>

***

### cssClasses?

> `optional` **cssClasses**: `string`

Defined in: [src/core/column.ts:202](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L202)

Extra CSS classes applied to the row node.

***

### focusable?

> `optional` **focusable**: `boolean`

Defined in: [src/core/column.ts:206](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L206)

Whether any cell in the row can receive focus.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/column.ts:208](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L208)

Default formatter for all cells in the row.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/column.ts:213](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L213)

Legacy default formatter for the row.

#### Deprecated

Use [ItemMetadata.format](#format) instead.

***

### selectable?

> `optional` **selectable**: `boolean`

Defined in: [src/core/column.ts:215](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L215)

Whether any cell in the row can be selected.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Defined in: [src/core/column.ts:217](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L217)

Whether any cell in the row participates in tab navigation.
