[@serenity-is/corelib](../README.md) / Select2Options

# Interface: Select2Options

Defined in: [src/ui/editors/select2.tsx:117](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L117)

Options for the [Select2](../classes/Select2.md) widget.

## Properties

### adaptContainerCssClass()?

> `optional` **adaptContainerCssClass**: (`cls`) => `string`

Defined in: [src/ui/editors/select2.tsx:245](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L245)

Callback that adapts the container CSS class.

#### Parameters

##### cls

`string`

#### Returns

`string`

***

### adaptDropdownCssClass()?

> `optional` **adaptDropdownCssClass**: (`cls`) => `string`

Defined in: [src/ui/editors/select2.tsx:247](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L247)

Callback that adapts the dropdown CSS class.

#### Parameters

##### cls

`string`

#### Returns

`string`

***

### ajax?

> `optional` **ajax**: [`Select2AjaxOptions`](Select2AjaxOptions.md)

Defined in: [src/ui/editors/select2.tsx:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L223)

Ajax options.

***

### allowClear?

> `optional` **allowClear**: `boolean`

Defined in: [src/ui/editors/select2.tsx:142](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L142)

Whether the selection can be cleared.

***

### blurOnChange?

> `optional` **blurOnChange**: `boolean`

Defined in: [src/ui/editors/select2.tsx:255](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L255)

Whether to blur on change.

***

### checkList?

> `optional` **checkList**: `boolean`

Defined in: [src/ui/editors/select2.tsx:203](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L203)

Makes a multiple select a checklist: the results that are selected stay in the list, marked as selected, see
the `aria-selected` attribute of the results, e.g. for a check box that the styles or [formatResult](#formatresult) draw,
and a click on one of them unselects it, instead of selecting it again. It is usually used with
[selectionSummary](#selectionsummary), as the choices of the selection would repeat the list, and [selectAll](#selectall).

***

### closeOnSelect?

> `optional` **closeOnSelect**: `boolean`

Defined in: [src/ui/editors/select2.tsx:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L146)

Whether to close the dropdown on select.

***

### containerCss?

> `optional` **containerCss**: `Record`\<`string`, `string`\> \| () => `Record`\<`string`, `string`\>

Defined in: [src/ui/editors/select2.tsx:229](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L229)

Container CSS.

***

### containerCssClass?

> `optional` **containerCssClass**: `string` \| () => `string`

Defined in: [src/ui/editors/select2.tsx:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L231)

Container CSS class.

***

### createSearchChoice()?

> `optional` **createSearchChoice**: (`term`) => [`Select2Item`](Select2Item.md)

Defined in: [src/ui/editors/select2.tsx:185](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L185)

Callback that creates a search choice.

#### Parameters

##### term

`string`

#### Returns

[`Select2Item`](Select2Item.md)

***

### createSearchChoicePosition?

> `optional` **createSearchChoicePosition**: `string` \| (`list`, `item`) => `void`

Defined in: [src/ui/editors/select2.tsx:213](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L213)

Position of the create-search-choice item.

***

### data?

> `optional` **data**: `any`

Defined in: [src/ui/editors/select2.tsx:225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L225)

Static data.

***

### dropdownAutoWidth?

> `optional` **dropdownAutoWidth**: `boolean`

Defined in: [src/ui/editors/select2.tsx:241](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L241)

Whether the dropdown is as wide as its widest result, instead of as wide as the control, though never narrower
than the control, nor wider than the `max-width` that the styles give the `select2-drop-auto-width` class. It
keeps the widest width it took while it is open, so that it does not shrink as what is typed filters the results.

***

### dropdownCss?

> `optional` **dropdownCss**: `Record`\<`string`, `string`\> \| () => `Record`\<`string`, `string`\>

Defined in: [src/ui/editors/select2.tsx:233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L233)

Dropdown CSS.

***

### dropdownCssClass?

> `optional` **dropdownCssClass**: `string` \| () => `string`

Defined in: [src/ui/editors/select2.tsx:235](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L235)

Dropdown CSS class.

***

### dropdownParent()?

> `optional` **dropdownParent**: (`input`) => `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:243](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L243)

Callback that returns the dropdown parent.

#### Parameters

##### input

`HTMLElement`

#### Returns

`HTMLElement`

***

### element?

> `optional` **element**: [`Select2Element`](../type-aliases/Select2Element.md)

Defined in: [src/ui/editors/select2.tsx:119](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L119)

The element to attach Select2 to.

***

### escapeMarkup()?

> `optional` **escapeMarkup**: (`markup`) => `string`

Defined in: [src/ui/editors/select2.tsx:249](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L249)

Callback that escapes markup.

#### Parameters

##### markup

`string`

#### Returns

`string`

***

### formatAjaxError()?

> `optional` **formatAjaxError**: (`data`, `info?`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Defined in: [src/ui/editors/select2.tsx:156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L156)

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

Defined in: [src/ui/editors/select2.tsx:179](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L179)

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

Defined in: [src/ui/editors/select2.tsx:181](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L181)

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

Defined in: [src/ui/editors/select2.tsx:175](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L175)

Formatter for load-more text.

#### Parameters

##### pageNumber

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatMatches()?

> `optional` **formatMatches**: (`matches`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Defined in: [src/ui/editors/select2.tsx:158](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L158)

Formatter for the matches count.

#### Parameters

##### matches

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatNoMatches()?

> `optional` **formatNoMatches**: (`input`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Defined in: [src/ui/editors/select2.tsx:173](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L173)

Formatter for no-matches text.

#### Parameters

##### input

`string`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatResult()?

> `optional` **formatResult**: (`result`, `container`, `query`, `escapeMarkup`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Defined in: [src/ui/editors/select2.tsx:162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L162)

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

Defined in: [src/ui/editors/select2.tsx:169](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L169)

Formatter for result CSS classes.

#### Parameters

##### data

[`Select2Item`](Select2Item.md)

#### Returns

`string`

***

### formatSearching()?

> `optional` **formatSearching**: () => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Defined in: [src/ui/editors/select2.tsx:177](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L177)

Formatter for searching text.

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### formatSelectAll()?

> `optional` **formatSelectAll**: (`item`, `container`, `query`) => [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Defined in: [src/ui/editors/select2.tsx:167](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L167)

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

Defined in: [src/ui/editors/select2.tsx:160](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L160)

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

Defined in: [src/ui/editors/select2.tsx:171](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L171)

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

Defined in: [src/ui/editors/select2.tsx:183](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L183)

Formatter for selection-too-big text.

#### Parameters

##### limit

`number`

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

***

### id()?

> `optional` **id**: (`item`) => `string`

Defined in: [src/ui/editors/select2.tsx:150](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L150)

Callback that returns the id of an item.

#### Parameters

##### item

`any`

#### Returns

`string`

***

### initSelection()?

> `optional` **initSelection**: (`element`, `callback`) => `void`

Defined in: [src/ui/editors/select2.tsx:215](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L215)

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

Defined in: [src/ui/editors/select2.tsx:257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L257)

Padding for load-more.

***

### matcher()?

> `optional` **matcher**: (`term`, `text`, `data?`) => `boolean`

Defined in: [src/ui/editors/select2.tsx:152](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L152)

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

Defined in: [src/ui/editors/select2.tsx:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L125)

Maximum input length.

***

### maximumSelectionSize?

> `optional` **maximumSelectionSize**: `number` \| () => `number`

Defined in: [src/ui/editors/select2.tsx:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L129)

Maximum number of selectable items.

***

### minimumInputLength?

> `optional` **minimumInputLength**: `number`

Defined in: [src/ui/editors/select2.tsx:123](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L123)

Minimum input length before searching.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `number`

Defined in: [src/ui/editors/select2.tsx:127](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L127)

Minimum results required to show the search box.

***

### multiple?

> `optional` **multiple**: `boolean`

Defined in: [src/ui/editors/select2.tsx:144](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L144)

Whether multiple items can be selected.

***

### nextSearchTerm()?

> `optional` **nextSearchTerm**: (`selectedObject`, `currentSearchTerm`) => `string`

Defined in: [src/ui/editors/select2.tsx:259](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L259)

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

Defined in: [src/ui/editors/select2.tsx:148](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L148)

Whether to open the dropdown on enter.

***

### placeholder?

> `optional` **placeholder**: `string`

Defined in: [src/ui/editors/select2.tsx:131](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L131)

Placeholder text.

***

### placeholderIcon?

> `optional` **placeholderIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/select2.tsx:136](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L136)

Icon of the placeholder, e.g. the icon of the field or of the filter of an editor, which the control shows before
the placeholder text when nothing is selected.

***

### placeholderOption?

> `optional` **placeholderOption**: `"first"` \| (`select`) => `HTMLOptionElement`

Defined in: [src/ui/editors/select2.tsx:138](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L138)

Placeholder option.

***

### populateResults()?

> `optional` **populateResults**: (`container`, `results`, `query`) => `void`

Defined in: [src/ui/editors/select2.tsx:261](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L261)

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

Defined in: [src/ui/editors/select2.tsx:221](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L221)

Query callback.

#### Parameters

##### query

[`Select2QueryOptions`](Select2QueryOptions.md)

#### Returns

`void`

***

### searchInputPlaceholder?

> `optional` **searchInputPlaceholder**: `string`

Defined in: [src/ui/editors/select2.tsx:251](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L251)

Placeholder for the search input.

***

### selectAll?

> `optional` **selectAll**: `boolean` \| [`SelectAllOptions`](SelectAllOptions.md)

Defined in: [src/ui/editors/select2.tsx:196](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L196)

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

Defined in: [src/ui/editors/select2.tsx:211](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L211)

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

Defined in: [src/ui/editors/select2.tsx:253](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L253)

Whether to select on blur.

***

### separator?

> `optional` **separator**: `string`

Defined in: [src/ui/editors/select2.tsx:140](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L140)

Separator for multiple values.

***

### shouldFocusInput()?

> `optional` **shouldFocusInput**: (`instance`) => `boolean`

Defined in: [src/ui/editors/select2.tsx:265](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L265)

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

Defined in: [src/ui/editors/select2.tsx:154](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L154)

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

> `optional` **tags**: (`string` \| [`Select2Item`](Select2Item.md))[] \| () => (`string` \| [`Select2Item`](Select2Item.md))[]

Defined in: [src/ui/editors/select2.tsx:227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L227)

Tags for tag mode.

***

### tokenizer()?

> `optional` **tokenizer**: (`input`, `selection`, `selectCallback`, `opts`) => `string`

Defined in: [src/ui/editors/select2.tsx:217](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L217)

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

Defined in: [src/ui/editors/select2.tsx:219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L219)

Token separators.

***

### width?

> `optional` **width**: `string` \| () => `string`

Defined in: [src/ui/editors/select2.tsx:121](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L121)

Width of the widget.
