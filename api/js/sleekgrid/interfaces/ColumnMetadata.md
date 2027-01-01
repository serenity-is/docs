[@serenity-is/sleekgrid](../README.md) / ColumnMetadata

# Interface: ColumnMetadata\<TItem\>

Defined in: [src/core/column.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts)

Per-cell metadata that can override column-level settings for a specific row.

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### colspan?

> `optional` **colspan**: `number` \| `"*"`

Column span for this cell. Use `"*"` to span to the end of the row.

***

### cssClass?

> `optional` **cssClass**: `string`

Extra CSS classes applied to the cell node, like `Column.cssClass` which applies to every
cell of the column. Note that the row level [ItemMetadata.cssClasses](ItemMetadata.md#cssclasses) is plural, as in
SlickGrid, but this one is singular.

***

### ~~cssClasses?~~

> `optional` **cssClasses**: `string`

Extra CSS classes applied to the cell node.

#### Deprecated

Use [ColumnMetadata.cssClass](#cssclass) instead, which is what the renderer reads and
what SlickGrid uses. It still works as a fallback.

***

### editor?

> `optional` **editor**: [`EditorClass`](EditorClass.md)

Editor class override for this cell.

***

### focusable?

> `optional` **focusable**: `boolean`

Whether the cell can receive focus.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Formatter override for this cell.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Legacy formatter override.

#### Deprecated

Use [ColumnMetadata.format](#format) instead.

***

### selectable?

> `optional` **selectable**: `boolean`

Whether the cell can be selected.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Whether the cell participates in tab navigation.
