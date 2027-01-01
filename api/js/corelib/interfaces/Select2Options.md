[@serenity-is/corelib](../README.md) / Select2Options

# Interface: Select2Options

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

Options for the [Select2](../classes/Select2.md) widget.

## Properties

### adaptContainerCssClass()?

> `optional` **adaptContainerCssClass**: (`cls`) => `string`

Callback that adapts the container CSS class.

#### Parameters

##### cls

`string`

#### Returns

`string`

***

### adaptDropdownCssClass()?

> `optional` **adaptDropdownCssClass**: (`cls`) => `string`

Callback that adapts the dropdown CSS class.

#### Parameters

##### cls

`string`

#### Returns

`string`

***

### ajax?

> `optional` **ajax**: [`Select2AjaxOptions`](Select2AjaxOptions.md)

Ajax options.

***

### allowClear?

> `optional` **allowClear**: `boolean`

Whether the selection can be cleared.

***

### blurOnChange?

> `optional` **blurOnChange**: `boolean`

Whether to blur on change.

***

### checkList?

> `optional` **checkList**: `boolean`

Makes a multiple select a checklist: the results that are selected stay in the list, marked as selected, see
the `aria-selected` attribute of the results, e.g. for a check box that the styles or [formatResult](#formatresult) draw,
and a click on one of them unselects it, instead of selecting it again. It is usually used with
[selectionSummary](#selectionsummary), as the choices of the selection would repeat the list, and [selectAll](#selectall).

***

### closeOnSelect?

> `optional` **closeOnSelect**: `boolean`

Whether to close the dropdown on select.

***

### containerCss?

> `optional` **containerCss**: `Record`\<`string`, `string`\> \| (() => `Record`\<`string`, `string`\>)

Container CSS.

***

### containerCssClass?

> `optional` **containerCssClass**: `string` \| (() => `string`)

Container CSS class.

***

### createSearchChoice()?

> `optional` **createSearchChoice**: (`term`) => [`Select2Item`](Select2Item.md)

Callback that creates a search choice.

#### Parameters

##### term

`string`

#### Returns

[`Select2Item`](Select2Item.md)

***

### createSearchChoicePosition?

> `optional` **createSearchChoicePosition**: `string` \| ((`list`, `item`) => `void`)

Position of the create-search-choice item.

***

### data?

> `optional` **data**: `any`

Static data.

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

Whether the dropdown is as wide as its widest result, instead of as wide as the control, though never narrower
than the control, nor wider than the `max-width` that the styles give the `select2-drop-auto-width` class. It
keeps the widest width it took while it is open, so that it does not shrink as what is typed filters the results.

***

### dropdownCss?

> `optional` **dropdownCss**: `Record`\<`string`, `string`\> \| (() => `Record`\<`string`, `string`\>)

Dropdown CSS.

***

### dropdownCssClass?

> `optional` **dropdownCssClass**: `string` \| (() => `string`)

Dropdown CSS class.

***

### dropdownParent()?

> `optional` **dropdownParent**: (`input`) => `HTMLElement`

Callback that returns the dropdown parent.

#### Parameters

##### input

`HTMLElement`

#### Returns

`HTMLElement`

***

### element?

> `optional` **element**: [`Select2Element`](../type-aliases/Select2Element.md)

The element to attach Select2 to.

***

### escapeMarkup()?

> `optional` **escapeMarkup**: (`markup`) => `string`

Callback that escapes markup.

#### Parameters

##### markup

`string`

#### Returns

`string`

***

### formatAjaxError()?

> `optional` **formatAjaxError**: (`data`, `info?`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for ajax errors.

#### Parameters

##### data

[`Select2Result`](Select2Result.md)

##### info?

`any`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatInputTooLong()?

> `optional` **formatInputTooLong**: (`input`, `max`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for input-too-long text.

#### Parameters

##### input

`string`

##### max

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatInputTooShort()?

> `optional` **formatInputTooShort**: (`input`, `min`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for input-too-short text.

#### Parameters

##### input

`string`

##### min

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatLoadMore()?

> `optional` **formatLoadMore**: (`pageNumber`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for load-more text.

#### Parameters

##### pageNumber

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatMatches()?

> `optional` **formatMatches**: (`matches`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for the matches count.

#### Parameters

##### matches

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatNoMatches()?

> `optional` **formatNoMatches**: (`input`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for no-matches text.

#### Parameters

##### input

`string`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatResult()?

> `optional` **formatResult**: (`result`, `container`, `query`, `escapeMarkup`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for result items.

#### Parameters

##### result

[`Select2Item`](Select2Item.md)

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

##### escapeMarkup

(`markup`) => `string`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatResultCssClass()?

> `optional` **formatResultCssClass**: (`data`) => `string`

Formatter for result CSS classes.

#### Parameters

##### data

[`Select2Item`](Select2Item.md)

#### Returns

`string`

***

### formatSearching()?

> `optional` **formatSearching**: () => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for searching text.

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatSelectAll()?

> `optional` **formatSelectAll**: (`item`, `container`, `query`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for the item that selects all the results of a checklist, or clears them when they are all selected,
see [selectAll](#selectall). It defaults to [formatResult](#formatresult).

#### Parameters

##### item

[`Select2Item`](Select2Item.md)

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatSelection()?

> `optional` **formatSelection**: (`data`, `container`, `escapeMarkup`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for selected items.

#### Parameters

##### data

[`Select2Item`](Select2Item.md)

##### container

`HTMLElement`

##### escapeMarkup

(`markup`) => `string`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatSelectionCssClass()?

> `optional` **formatSelectionCssClass**: (`item`, `container`) => `string`

Formatter for selection CSS classes.

#### Parameters

##### item

[`Select2Item`](Select2Item.md)

##### container

`HTMLElement`

#### Returns

`string`

***

### formatSelectionTooBig()?

> `optional` **formatSelectionTooBig**: (`limit`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Formatter for selection-too-big text.

#### Parameters

##### limit

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### id()?

> `optional` **id**: (`item`) => `string`

Callback that returns the id of an item.

#### Parameters

##### item

`any`

#### Returns

`string`

***

### initSelection()?

> `optional` **initSelection**: (`element`, `callback`) => `void`

Callback that initializes the selection.

#### Parameters

##### element

`HTMLElement`

##### callback

(`data`) => `void`

#### Returns

`void`

***

### loadMorePadding?

> `optional` **loadMorePadding**: `number`

Padding for load-more.

***

### matcher()?

> `optional` **matcher**: (`term`, `text`, `data?`) => `boolean`

Custom matcher function.

#### Parameters

##### term

`string`

##### text

`string`

##### data?

`any`

#### Returns

`boolean`

***

### maximumInputLength?

> `optional` **maximumInputLength**: `number`

Maximum input length.

***

### maximumSelectionSize?

> `optional` **maximumSelectionSize**: `number` \| (() => `number`)

Maximum number of selectable items.

***

### minimumInputLength?

> `optional` **minimumInputLength**: `number`

Minimum input length before searching.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Minimum results required to show the search box.

***

### multiple?

> `optional` **multiple**: `boolean`

Whether multiple items can be selected.

***

### nextSearchTerm()?

> `optional` **nextSearchTerm**: (`selectedObject`, `currentSearchTerm`) => `string`

Callback that returns the next search term.

#### Parameters

##### selectedObject

[`Select2Item`](Select2Item.md)

##### currentSearchTerm

`string`

#### Returns

`string`

***

### openOnEnter?

> `optional` **openOnEnter**: `boolean`

Whether to open the dropdown on enter.

***

### placeholder?

> `optional` **placeholder**: `string`

Placeholder text.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Icon of the placeholder, e.g. the icon of the field or of the filter of an editor, which the control shows before
the placeholder text when nothing is selected.

***

### placeholderOption?

> `optional` **placeholderOption**: `"first"` \| ((`select`) => `HTMLOptionElement`)

Placeholder option.

***

### populateResults()?

> `optional` **populateResults**: (`container`, `results`, `query`) => `void`

Callback that populates results.

#### Parameters

##### container

`HTMLElement`

##### results

[`Select2Item`](Select2Item.md)[]

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

`void`

***

### query()?

> `optional` **query**: (`query`) => `void`

Query callback.

#### Parameters

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

`void`

***

### searchInputPlaceholder?

> `optional` **searchInputPlaceholder**: `string`

Placeholder for the search input.

***

### selectAll?

> `optional` **selectAll**: `boolean` \| [`SelectAllOptions`](SelectAllOptions.md)

Adds an item at the top of the results of a multiple select, which selects them all, or clears the ones it shows
when they are all selected. The select adds the item itself, to the first page of results, when there is a result
it can select, and tells it apart by its identity, not by its id. It is rendered with [formatSelectAll](#formatselectall).

It acts on the results that are loaded, which a search term filters, and its text tells which, see
[SelectAllOptions](SelectAllOptions.md): "Select all" when nothing is typed, "Select all matching" when something is, and
"Select shown" when the source pages its results, see `Select2Result.more`, and the pages that are not loaded yet
are not selected. The texts default to the ones of `SelectEditorTexts`.

***

### selectionSummary()?

> `optional` **selectionSummary**: (`items`, `container`) => `void`

Renders the selection of a multiple select as one element, e.g. a summary of the selected items, instead of a
choice for each item, which keeps the search field of the control after it. The items are kept for
[AbstractSelect2.data](../classes/AbstractSelect2.md#data). It does not change how the results behave, see [checkList](#checklist).

#### Parameters

##### items

[`Select2Item`](Select2Item.md)[]

The selected items.

##### container

`HTMLElement`

The element to render the selection in.

#### Returns

`void`

***

### selectOnBlur?

> `optional` **selectOnBlur**: `boolean`

Whether to select on blur.

***

### separator?

> `optional` **separator**: `string`

Separator for multiple values.

***

### shouldFocusInput()?

> `optional` **shouldFocusInput**: (`instance`) => `boolean`

Callback that determines whether to focus the input. Defaults to not focusing the input
on touch devices, so that the virtual keyboard does not cover the dropdown. Hardware
keyboard input is still routed to the widget.

#### Parameters

##### instance

[`AbstractSelect2`](../classes/AbstractSelect2.md)

#### Returns

`boolean`

***

### sortResults()?

> `optional` **sortResults**: (`results`, `container`, `query`) => [`Select2Item`](Select2Item.md)[]

Callback that sorts results.

#### Parameters

##### results

[`Select2Item`](Select2Item.md)[]

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

[`Select2Item`](Select2Item.md)[]

***

### tags?

> `optional` **tags**: (`string` \| [`Select2Item`](Select2Item.md))[] \| (() => (`string` \| [`Select2Item`](Select2Item.md))[])

Tags for tag mode.

***

### tokenizer()?

> `optional` **tokenizer**: (`input`, `selection`, `selectCallback`, `opts`) => `string`

Tokenizer function.

#### Parameters

##### input

`string`

##### selection

[`Select2Item`](Select2Item.md)[]

##### selectCallback

(`data`) => `void`

##### opts

`Select2Options`

#### Returns

`string`

***

### tokenSeparators?

> `optional` **tokenSeparators**: `string`[]

Token separators.

***

### width?

> `optional` **width**: `string` \| (() => `string`)

Width of the widget.
