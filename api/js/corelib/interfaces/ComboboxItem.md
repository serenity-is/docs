[@serenity-is/corelib](../README.md) / ComboboxItem

# Interface: ComboboxItem\<TSource\>

Defined in: [src/ui/editors/combobox.ts:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L14)

A single item in a combobox.

## Type Parameters

### TSource

`TSource` = `any`

The source item type.

## Properties

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/ui/editors/combobox.ts:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L31)

The CSS class of the item, e.g. "text-danger", which the editors that show the class of an item add to it.

***

### disabled?

> `optional` **disabled**: `boolean`

Defined in: [src/ui/editors/combobox.ts:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L33)

Whether the item is disabled.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/combobox.ts:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L20)

Icon class for the item.

***

### id?

> `optional` **id**: `string`

Defined in: [src/ui/editors/combobox.ts:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L16)

Unique identifier of the combobox item.

***

### source?

> `optional` **source**: `TSource`

Defined in: [src/ui/editors/combobox.ts:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L22)

The source item.

***

### text?

> `optional` **text**: `string`

Defined in: [src/ui/editors/combobox.ts:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L18)

Display text.

***

### textKey?

> `optional` **textKey**: `string`

Defined in: [src/ui/editors/combobox.ts:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L27)

The local text key of the text of the item, which the editor localizes when it is told which field of an item
holds it, see `ComboboxCommonOptions.textKeyField`. An item whose text is not given has the text of its key.

***

### unlisted?

> `optional` **unlisted**: `boolean`

Defined in: [src/ui/editors/combobox.ts:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L35)

Whether the item only stands for a value that the source doesn't have, see `ComboboxOptions.keepUnlistedValues`.
