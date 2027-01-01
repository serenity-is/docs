[@serenity-is/corelib](../README.md) / QuickFilterItemData

# Interface: QuickFilterItemData\<TWidget\>

Defined in: [src/ui/datagrid/quickfilterbar.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilterbar.tsx)

Per-item data attached to a quick filter element for state persistence and display.

## Type Parameters

### TWidget

`TWidget`

Widget type that backs the quick filter.

## Properties

### displayText()?

> `optional` **displayText**: (`w`, `l`) => `string`

Returns the human-readable text for the active filter display.

#### Parameters

##### w

`TWidget`

##### l

`string`

#### Returns

`string`

***

### loadState()?

> `optional` **loadState**: (`w`, `state`) => `void`

Restores persisted widget state.

#### Parameters

##### w

`TWidget`

##### state

`any`

#### Returns

`void`

***

### saveState()?

> `optional` **saveState**: (`w`) => `any`

Persists the widget state for grid settings.

#### Parameters

##### w

`TWidget`

#### Returns

`any`
