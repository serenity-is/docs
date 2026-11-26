[@serenity-is/sleekgrid](../README.md) / ColumnMetadata

# Interface: ColumnMetadata\<TItem\>

Defined in: [src/core/column.ts:120](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L120)

Per-cell metadata that can override column-level settings for a specific row.

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### colspan?

> `optional` **colspan**: `number` \| `"*"`

Defined in: [src/core/column.ts:122](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L122)

Column span for this cell. Use `"*"` to span to the end of the row.

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/core/column.ts:128](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L128)

Extra CSS classes applied to the cell node, like `Column.cssClass` which applies to every
cell of the column. Note that the row level [ItemMetadata.cssClasses](ItemMetadata.md#cssclasses) is plural, as in
SlickGrid, but this one is singular.

***

### ~~cssClasses?~~

> `optional` **cssClasses**: `string`

Defined in: [src/core/column.ts:134](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L134)

Extra CSS classes applied to the cell node.

#### Deprecated

Use [ColumnMetadata.cssClass](#cssclass) instead, which is what the renderer reads and
what SlickGrid uses. It still works as a fallback.

***

### editor?

> `optional` **editor**: [`EditorClass`](EditorClass.md)

Defined in: [src/core/column.ts:138](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L138)

Editor class override for this cell.

***

### focusable?

> `optional` **focusable**: `boolean`

Defined in: [src/core/column.ts:136](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L136)

Whether the cell can receive focus.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/column.ts:140](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L140)

Formatter override for this cell.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/column.ts:145](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L145)

Legacy formatter override.

#### Deprecated

Use [ColumnMetadata.format](#format) instead.

***

### selectable?

> `optional` **selectable**: `boolean`

Defined in: [src/core/column.ts:147](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L147)

Whether the cell can be selected.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Defined in: [src/core/column.ts:149](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L149)

Whether the cell participates in tab navigation.
