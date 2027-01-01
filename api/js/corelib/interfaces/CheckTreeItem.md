[@serenity-is/corelib](../README.md) / CheckTreeItem

# Interface: CheckTreeItem\<TSource\>

Defined in: [src/ui/editors/checktreeeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx)

A single item in a check tree editor.

## Type Parameters

### TSource

`TSource`

The source item type.

## Properties

### children?

> `optional` **children**: `CheckTreeItem`\<`TSource`\>[]

Child items.

***

### hideCheckBox?

> `optional` **hideCheckBox**: `boolean`

Whether to hide the checkbox for this item.

***

### id?

> `optional` **id**: `string`

Unique identifier of the tree item, used as the node key and selection value.

***

### isAllDescendantsSelected?

> `optional` **isAllDescendantsSelected**: `boolean`

Whether all descendants are selected.

***

### isSelected?

> `optional` **isSelected**: `boolean`

Whether the item is selected.

***

### parentId?

> `optional` **parentId**: `string`

Parent item id.

***

### source?

> `optional` **source**: `TSource`

The source item.

***

### text?

> `optional` **text**: `string`

Display text.
