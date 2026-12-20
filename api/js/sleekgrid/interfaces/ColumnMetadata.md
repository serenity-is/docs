[@serenity-is/sleekgrid](../README.md) / ColumnMetadata

# Interface: ColumnMetadata\<TItem\>

Defined in: [src/core/column.ts:153](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L153)

Per-cell metadata that can override column-level settings for a specific row.

## Type Parameters

### TItem

`TItem` = `any`

Row item type.

## Properties

### colspan?

> `optional` **colspan**: `number` \| `"*"`

Defined in: [src/core/column.ts:155](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L155)

Column span for this cell. Use `"*"` to span to the end of the row.

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/core/column.ts:161](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L161)

Extra CSS classes applied to the cell node, like `Column.cssClass` which applies to every
cell of the column. Note that the row level [ItemMetadata.cssClasses](ItemMetadata.md#cssclasses) is plural, as in
SlickGrid, but this one is singular.

***

### ~~cssClasses?~~

> `optional` **cssClasses**: `string`

Defined in: [src/core/column.ts:167](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L167)

Extra CSS classes applied to the cell node.

#### Deprecated

Use [ColumnMetadata.cssClass](#cssclass) instead, which is what the renderer reads and
what SlickGrid uses. It still works as a fallback.

***

### editor?

> `optional` **editor**: [`EditorClass`](EditorClass.md)

Defined in: [src/core/column.ts:171](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L171)

Editor class override for this cell.

***

### focusable?

> `optional` **focusable**: `boolean`

Defined in: [src/core/column.ts:169](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L169)

Whether the cell can receive focus.

***

### format?

> `optional` **format**: [`ColumnFormat`](../type-aliases/ColumnFormat.md)\<`TItem`\>

Defined in: [src/core/column.ts:173](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L173)

Formatter override for this cell.

***

### ~~formatter?~~

> `optional` **formatter**: [`CompatFormatter`](../type-aliases/CompatFormatter.md)\<`TItem`\>

Defined in: [src/core/column.ts:178](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L178)

Legacy formatter override.

#### Deprecated

Use [ColumnMetadata.format](#format) instead.

***

### selectable?

> `optional` **selectable**: `boolean`

Defined in: [src/core/column.ts:180](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L180)

Whether the cell can be selected.

***

### tabbable?

> `optional` **tabbable**: `boolean`

Defined in: [src/core/column.ts:182](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/column.ts#L182)

Whether the cell participates in tab navigation.
