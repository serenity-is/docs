[@serenity-is/corelib](../README.md) / ComboboxItem

# Interface: ComboboxItem\<TSource\>

Defined in: [src/ui/editors/combobox.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts)

A single item in a combobox.

## Type Parameters

### TSource

`TSource` = `any`

The source item type.

## Properties

### cssClass?

> `optional` **cssClass**: `string`

The CSS class of the item, e.g. "text-danger", which the editors that show the class of an item add to it.

***

### disabled?

> `optional` **disabled**: `boolean`

Whether the item is disabled.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Icon class for the item.

***

### id?

> `optional` **id**: `string`

Unique identifier of the combobox item.

***

### source?

> `optional` **source**: `TSource`

The source item.

***

### text?

> `optional` **text**: `string`

Display text.

***

### textKey?

> `optional` **textKey**: `string`

The local text key of the text of the item, which the editor localizes when it is told which field of an item
holds it, see `ComboboxCommonOptions.textKeyField`. An item whose text is not given has the text of its key.

***

### unlisted?

> `optional` **unlisted**: `boolean`

Whether the item only stands for a value that the source doesn't have, see `ComboboxOptions.keepUnlistedValues`.
