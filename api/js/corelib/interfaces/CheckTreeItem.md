[@serenity-is/corelib](../README.md) / CheckTreeItem

# Interface: CheckTreeItem\<TSource\>

Defined in: [src/ui/editors/checktreeeditor.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L23)

A single item in a check tree editor.

## Type Parameters

### TSource

`TSource`

The source item type.

## Properties

### children?

> `optional` **children**: `CheckTreeItem`\<`TSource`\>[]

Defined in: [src/ui/editors/checktreeeditor.tsx:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L37)

Child items.

***

### hideCheckBox?

> `optional` **hideCheckBox**: `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L27)

Whether to hide the checkbox for this item.

***

### id?

> `optional` **id**: `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L31)

Unique identifier of the tree item, used as the node key and selection value.

***

### isAllDescendantsSelected?

> `optional` **isAllDescendantsSelected**: `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:29](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L29)

Whether all descendants are selected.

***

### isSelected?

> `optional` **isSelected**: `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L25)

Whether the item is selected.

***

### parentId?

> `optional` **parentId**: `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L35)

Parent item id.

***

### source?

> `optional` **source**: `TSource`

Defined in: [src/ui/editors/checktreeeditor.tsx:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L39)

The source item.

***

### text?

> `optional` **text**: `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L33)

Display text.
