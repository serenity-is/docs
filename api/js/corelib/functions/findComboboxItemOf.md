[@serenity-is/corelib](../README.md) / findComboboxItemOf

# Function: findComboboxItemOf()

> **findComboboxItemOf**\<`TItem`\>(`items`, `id`, `idList`): `TItem`

Defined in: [src/ui/editors/combobox.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts)

Finds the item of an ID among several, which can differ only by case, so the item of another one of them is not its item.

## Type Parameters

### TItem

`TItem` *extends* \{ `id?`: `any`; \}

## Parameters

### items

`TItem`[]

### id

`string`

### idList

`string`[]

## Returns

`TItem`
