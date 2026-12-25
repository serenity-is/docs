[@serenity-is/corelib](../README.md) / ComboboxOptions

# Interface: ComboboxOptions\<TSource\>

Defined in: [src/ui/editors/combobox.ts:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L71)

Options for the [Combobox](../classes/Combobox.md).

## Type Parameters

### TSource

`TSource` = `any`

The source item type.

## Properties

### allowClear?

> `optional` **allowClear**: `boolean`

Defined in: [src/ui/editors/combobox.ts:73](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L73)

Whether the selection can be cleared.

***

### arbitraryValues?

> `optional` **arbitraryValues**: `boolean`

Defined in: [src/ui/editors/combobox.ts:79](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L79)

Allow arbitrary values for items.

***

### checkList?

> `optional` **checkList**: `boolean`

Defined in: [src/ui/editors/combobox.ts:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L105)

See `Select2Options.checkList`.

***

### containerCssClass?

> `optional` **containerCssClass**: `string`

Defined in: [src/ui/editors/combobox.ts:109](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L109)

CSS class(es) of the control that wraps the element.

***

### createSearchChoice()?

> `optional` **createSearchChoice**: (`s`, `results?`) => [`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

Defined in: [src/ui/editors/combobox.ts:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L75)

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

Defined in: [src/ui/editors/combobox.ts:113](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L113)

See `Select2Options.dropdownAutoWidth`.

***

### dropdownCssClass?

> `optional` **dropdownCssClass**: `string`

Defined in: [src/ui/editors/combobox.ts:111](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L111)

CSS class(es) of the dropdown, which is appended to the body, not to the control.

***

### element?

> `optional` **element**: `HTMLInputElement` \| `HTMLSelectElement` \| `Element`[]

Defined in: [src/ui/editors/combobox.ts:77](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L77)

The element to attach the combobox to.

***

### formatResult()?

> `optional` **formatResult**: (`result`, `container`, `query`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

Defined in: [src/ui/editors/combobox.ts:83](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L83)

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

Defined in: [src/ui/editors/combobox.ts:115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L115)

Callback that returns the CSS class(es) of a result.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

#### Returns

`string`

***

### formatSelectAll()?

> `optional` **formatSelectAll**: (`item`, `container`, `query`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

Defined in: [src/ui/editors/combobox.ts:85](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L85)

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

Defined in: [src/ui/editors/combobox.ts:81](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L81)

Formatter for the selected item.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

#### Returns

[`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Defined in: [src/ui/editors/combobox.ts:87](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L87)

Minimum results required to show the search box.

***

### multiple?

> `optional` **multiple**: `boolean`

Defined in: [src/ui/editors/combobox.ts:89](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L89)

Whether multiple items can be selected.

***

### pageSize?

> `optional` **pageSize**: `number`

Defined in: [src/ui/editors/combobox.ts:91](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L91)

Page size to use while loading or displaying results.

***

### placeholder?

> `optional` **placeholder**: `string`

Defined in: [src/ui/editors/combobox.ts:93](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L93)

Placeholder text.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/combobox.ts:95](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L95)

See `Select2Options.placeholderIcon`.

***

### providerOptions()?

> `optional` **providerOptions**: (`type`, `opt`) => `any`

Defined in: [src/ui/editors/combobox.ts:97](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L97)

Callback to get options specific to the combobox provider type.

#### Parameters

##### type

`"select2"`

##### opt

`ComboboxOptions`

#### Returns

`any`

***

### search()?

> `optional` **search**: (`query`) => [`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\> \| `PromiseLike`\<[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>\>

Defined in: [src/ui/editors/combobox.ts:99](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L99)

Callback that performs the search.

#### Parameters

##### query

[`ComboboxSearchQuery`](ComboboxSearchQuery.md)

#### Returns

[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\> \| `PromiseLike`\<[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>\>

***

### selectAll?

> `optional` **selectAll**: `boolean` \| [`SelectAllOptions`](SelectAllOptions.md)

Defined in: [src/ui/editors/combobox.ts:103](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L103)

See `Select2Options.selectAll`.

***

### selectionSummary()?

> `optional` **selectionSummary**: (`items`, `container`) => `void`

Defined in: [src/ui/editors/combobox.ts:107](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L107)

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

Defined in: [src/ui/editors/combobox.ts:101](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L101)

Type delay for searching, default is 200.
