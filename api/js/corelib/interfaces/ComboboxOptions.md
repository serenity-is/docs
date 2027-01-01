[@serenity-is/corelib](../README.md) / ComboboxOptions

# Interface: ComboboxOptions\<TSource\>

Defined in: [src/ui/editors/combobox.ts:73](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L73)

Options for the [Combobox](../classes/Combobox.md).

## Type Parameters

### TSource

`TSource` = `any`

The source item type.

## Properties

### allowClear?

> `optional` **allowClear**: `boolean`

Defined in: [src/ui/editors/combobox.ts:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L75)

Whether the selection can be cleared.

***

### arbitraryValues?

> `optional` **arbitraryValues**: `boolean`

Defined in: [src/ui/editors/combobox.ts:81](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L81)

Allow arbitrary values for items.

***

### checkList?

> `optional` **checkList**: `boolean`

Defined in: [src/ui/editors/combobox.ts:112](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L112)

See `Select2Options.checkList`.

***

### containerCssClass?

> `optional` **containerCssClass**: `string`

Defined in: [src/ui/editors/combobox.ts:116](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L116)

CSS class(es) of the control that wraps the element.

***

### createSearchChoice()?

> `optional` **createSearchChoice**: (`s`, `results?`) => [`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

Defined in: [src/ui/editors/combobox.ts:77](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L77)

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

Defined in: [src/ui/editors/combobox.ts:120](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L120)

See `Select2Options.dropdownAutoWidth`.

***

### dropdownCssClass?

> `optional` **dropdownCssClass**: `string`

Defined in: [src/ui/editors/combobox.ts:118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L118)

CSS class(es) of the dropdown, which is appended to the body, not to the control.

***

### element?

> `optional` **element**: `HTMLInputElement` \| `HTMLSelectElement` \| `Element`[]

Defined in: [src/ui/editors/combobox.ts:79](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L79)

The element to attach the combobox to.

***

### formatResult()?

> `optional` **formatResult**: (`result`, `container`, `query`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

Defined in: [src/ui/editors/combobox.ts:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L90)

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

Defined in: [src/ui/editors/combobox.ts:122](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L122)

Callback that returns the CSS class(es) of a result.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

#### Returns

`string`

***

### formatSelectAll()?

> `optional` **formatSelectAll**: (`item`, `container`, `query`) => [`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

Defined in: [src/ui/editors/combobox.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L92)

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

Defined in: [src/ui/editors/combobox.ts:88](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L88)

Formatter for the selected item.

#### Parameters

##### item

[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>

#### Returns

[`ComboboxFormatResult`](../type-aliases/ComboboxFormatResult.md)

***

### keepUnlistedValues?

> `optional` **keepUnlistedValues**: `boolean`

Defined in: [src/ui/editors/combobox.ts:86](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L86)

Whether a value that is set and is not found in the source is kept, and shown as it is with an exclamation icon, in
an `s-unlisted-value` element. Otherwise it is cleared.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Defined in: [src/ui/editors/combobox.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L94)

Minimum results required to show the search box.

***

### multiple?

> `optional` **multiple**: `boolean`

Defined in: [src/ui/editors/combobox.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L96)

Whether multiple items can be selected.

***

### pageSize?

> `optional` **pageSize**: `number`

Defined in: [src/ui/editors/combobox.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L98)

Page size to use while loading or displaying results.

***

### placeholder?

> `optional` **placeholder**: `string`

Defined in: [src/ui/editors/combobox.ts:100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L100)

Placeholder text.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/combobox.ts:102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L102)

See `Select2Options.placeholderIcon`.

***

### providerOptions()?

> `optional` **providerOptions**: (`type`, `opt`) => `any`

Defined in: [src/ui/editors/combobox.ts:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L104)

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

Defined in: [src/ui/editors/combobox.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L106)

Callback that performs the search.

#### Parameters

##### query

[`ComboboxSearchQuery`](ComboboxSearchQuery.md)

#### Returns

[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\> \| `PromiseLike`\<[`ComboboxSearchResult`](ComboboxSearchResult.md)\<[`ComboboxItem`](ComboboxItem.md)\<`TSource`\>\>\>

***

### selectAll?

> `optional` **selectAll**: `boolean` \| [`SelectAllOptions`](SelectAllOptions.md)

Defined in: [src/ui/editors/combobox.ts:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L110)

See `Select2Options.selectAll`.

***

### selectionSummary()?

> `optional` **selectionSummary**: (`items`, `container`) => `void`

Defined in: [src/ui/editors/combobox.ts:114](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L114)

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

Defined in: [src/ui/editors/combobox.ts:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L108)

Type delay for searching, default is 200.
