[@serenity-is/corelib](../README.md) / ComboboxOptions

# Interface: ComboboxOptions\<TSource\>

Defined in: [src/ui/editors/combobox.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts)

Options for the [Combobox](../classes/Combobox.md).

## Type Parameters

### TSource

`TSource` = `any`

The source item type.

## Properties

### allowClear?

> `optional` **allowClear**: `boolean`

Whether the selection can be cleared.

***

### arbitraryValues?

> `optional` **arbitraryValues**: `boolean`

Allow arbitrary values for items.

***

### checkList?

> `optional` **checkList**: `boolean`

See `Select2Options.checkList`.

***

### containerCssClass?

> `optional` **containerCssClass**: `string`

CSS class(es) of the control that wraps the element.

***

### createSearchChoice()?

> `optional` **createSearchChoice**: (`s`, `results?`) => [`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

Callback that creates a search choice for arbitrary values.

#### Parameters

##### s

`string`

##### results?

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>[]

#### Returns

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

See `Select2Options.dropdownAutoWidth`.

***

### dropdownCssClass?

> `optional` **dropdownCssClass**: `string`

CSS class(es) of the dropdown, which is appended to the body, not to the control.

***

### element?

> `optional` **element**: `HTMLInputElement` \| `HTMLSelectElement` \| `Element`[]

The element to attach the combobox to.

***

### formatResult()?

> `optional` **formatResult**: (`result`, `container`, `query`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

Formatter for result items.

#### Parameters

##### result

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

[`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

***

### formatResultCssClass()?

> `optional` **formatResultCssClass**: (`item`) => `string`

Callback that returns the CSS class(es) of a result.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

#### Returns

`string`

***

### formatSelectAll()?

> `optional` **formatSelectAll**: (`item`, `container`, `query`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

See `Select2Options.formatSelectAll`.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

[`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

***

### formatSelection()?

> `optional` **formatSelection**: (`item`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

Formatter for the selected item.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

#### Returns

[`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

***

### keepUnlistedValues?

> `optional` **keepUnlistedValues**: `boolean`

Whether a value that is set and is not found in the source is kept, and shown as it is with an exclamation icon, in
an `s-unlisted-value` element. Otherwise it is cleared.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Minimum results required to show the search box.

***

### multiple?

> `optional` **multiple**: `boolean`

Whether multiple items can be selected.

***

### pageSize?

> `optional` **pageSize**: `number`

Page size to use while loading or displaying results.

***

### placeholder?

> `optional` **placeholder**: `string`

Placeholder text.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

See `Select2Options.placeholderIcon`.

***

### providerOptions()?

> `optional` **providerOptions**: (`type`, `opt`) => `any`

Callback to get options specific to the combobox provider type.

#### Parameters

##### type

[`ComboboxType`](../type-aliases/ComboboxType.md)

##### opt

`ComboboxOptions`

#### Returns

`any`

***

### search()?

> `optional` **search**: (`query`) => `PromiseLike`\<[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>\> \| [`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>

Callback that performs the search.

#### Parameters

##### query

[`ComboboxSearchQuery`](ComboboxSearchQuery.md)

#### Returns

`PromiseLike`\<[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>\> \| [`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>

***

### selectAll?

> `optional` **selectAll**: `boolean` \| [`SelectAllOptions`](SelectAllOptions.md)

See `Select2Options.selectAll`.

***

### selectionSummary()?

> `optional` **selectionSummary**: (`items`, `container`) => `void`

See `Select2Options.selectionSummary`.

#### Parameters

##### items

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>[]

##### container

`HTMLElement`

#### Returns

`void`

***

### typeDelay?

> `optional` **typeDelay**: `number`

Type delay for searching, default is 200.
