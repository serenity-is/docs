[@serenity-is/corelib](../README.md) / findComboboxItem

# Function: findComboboxItem()

> **findComboboxItem**\<`TItem`\>(`items`, `id`): `TItem`

Defined in: [src/ui/editors/combobox.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts)

Finds an item by its ID, whose case can differ, as it doesn't matter for some databases.

## Type Parameters

### TItem

`TItem` *extends* \{ `id?`: `any`; \}

## Parameters

### items

`TItem`[]

The items.

### id

`string`

The ID.

## Returns

`TItem`
