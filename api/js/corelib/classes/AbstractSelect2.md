[@serenity-is/corelib](../README.md) / AbstractSelect2

# Abstract Class: AbstractSelect2

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

## Extended by

- [`SingleSelect2`](SingleSelect2.md)
- [`MultiSelect2`](MultiSelect2.md)

## Constructors

### Constructor

> **new AbstractSelect2**(): `AbstractSelect2`

#### Returns

`AbstractSelect2`

## Properties

### \_touchEvent

> `protected` **\_touchEvent**: `boolean`

Whether the results were touched, when the click that follows selects what is highlighted, see handleDropdownClick.

***

### autofocus

> `protected` **autofocus**: `boolean`

***

### container

> **container**: `HTMLElement`

***

### containerEventName

> `protected` **containerEventName**: `string`

***

### containerId

> `protected` **containerId**: `string`

***

### context

> `protected` **context**: `any`

***

### dropdown

> **dropdown**: `HTMLElement`

***

### elementTabIndex

> `protected` **elementTabIndex**: `string`

***

### enabledInterface

> `protected` **enabledInterface**: `boolean`

***

### highlightNavigated

> `protected` **highlightNavigated**: `boolean`

Whether the highlight was moved with the arrow keys since the dropdown was opened, see [tabSelects](#tabselects).

***

### id()

> `protected` **id**: (`item`) => `string`

#### Parameters

##### item

`any`

#### Returns

`string`

***

### nextSearchTerm

> `protected` **nextSearchTerm**: `string`

***

### opts

> `protected` **opts**: [`Select2Options`](../interfaces/Select2Options.md)

***

### propertyObserver

> `protected` **propertyObserver**: `MutationObserver`

***

### queryCount

> `protected` **queryCount**: `number`

***

### results

> `protected` **results**: `HTMLElement`

***

### resultsPage

> `protected` **resultsPage**: `number`

***

### search

> **search**: `HTMLInputElement`

***

### select

> `protected` **select**: `HTMLSelectElement`

***

### selection

> `protected` **selection**: `HTMLElement`

***

### showSearchInput

> `protected` **showSearchInput**: `boolean`

## Methods

### blur()

> `protected` **blur**(): `void`

#### Returns

`void`

***

### cancel()

> `protected` **cancel**(`e?`): `void`

#### Parameters

##### e?

`Event`

#### Returns

`void`

***

### clearDropdownAlignmentPreference()

> `protected` **clearDropdownAlignmentPreference**(): `void`

#### Returns

`void`

***

### clearSearch()

> `protected` **clearSearch**(): `void`

#### Returns

`void`

***

### clearTouchMoved()

> `protected` **clearTouchMoved**(): `void`

#### Returns

`void`

***

### close()

> **close**(): `void`

#### Returns

`void`

***

### countSelectableResults()

> `protected` **countSelectableResults**(): `number`

#### Returns

`number`

***

### createContainer()

> `abstract` `protected` **createContainer**(): `HTMLElement`

#### Returns

`HTMLElement`

***

### data()

> `abstract` **data**(`value?`, `triggerChange?`): `void` \| [`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

#### Parameters

##### value?

[`Select2Item`](../interfaces/Select2Item.md) | [`Select2Item`](../interfaces/Select2Item.md)[]

##### triggerChange?

`boolean`

#### Returns

`void` \| [`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

***

### destroy()

> **destroy**(): `void`

#### Returns

`void`

***

### disable()

> **disable**(): `void`

#### Returns

`void`

***

### enable()

> **enable**(`enabled?`): `void`

#### Parameters

##### enabled?

`boolean`

#### Returns

`void`

***

### enableInterface()

> `protected` **enableInterface**(): `boolean`

#### Returns

`boolean`

***

### ensureHighlightVisible()

> `protected` **ensureHighlightVisible**(): `void`

#### Returns

`void`

***

### externalSearch()

> `protected` **externalSearch**(`term`): `void`

Opens control, sets input value, and updates results.

#### Parameters

##### term

`string`

#### Returns

`void`

***

### findHighlightableChoices()

> `protected` **findHighlightableChoices**(): `Element`[]

#### Returns

`Element`[]

***

### focus()

> `abstract` **focus**(): `void`

#### Returns

`void`

***

### focusSearch()

> `protected` **focusSearch**(): `void`

#### Returns

`void`

***

### getMaximumSelectionSize()

> `protected` **getMaximumSelectionSize**(): `any`

#### Returns

`any`

***

### getPlaceholder()

> `protected` **getPlaceholder**(): `string`

#### Returns

`string`

***

### getPlaceholderOption()

> `protected` **getPlaceholderOption**(): `HTMLOptionElement`

#### Returns

`HTMLOptionElement`

***

### handleDropdownMouseUp()

> `protected` **handleDropdownMouseUp**(`e`): `void`

#### Parameters

##### e

`Event`

#### Returns

`void`

***

### handleEnter()

> `protected` **handleEnter**(): `void`

Handles Enter while the dropdown is open, which selects the highlighted result, unless a select does otherwise, see
[MultiSelect2](MultiSelect2.md), whose checklist accepts its selection with it, and closes.

#### Returns

`void`

***

### handleSearchBlur()

> `protected` **handleSearchBlur**(): `void`

#### Returns

`void`

***

### handleSearchFocus()

> `protected` **handleSearchFocus**(): `void`

#### Returns

`void`

***

### handleSearchInput()

> `protected` **handleSearchInput**(): `void`

#### Returns

`void`

***

### handleSpace()

> `protected` **handleSpace**(): `boolean`

Handles Space while the dropdown is open, before it is typed in the search input, which it is when this returns
false, see [MultiSelect2](MultiSelect2.md), whose checklist ticks the item that selects all the results with it.

#### Returns

`boolean`

True when Space was handled.

***

### highlight()

> `protected` **highlight**(`index?`): `number`

#### Parameters

##### index?

`number`

#### Returns

`number`

***

### highlightUnderEvent()

> `protected` **highlightUnderEvent**(`event`): `void`

#### Parameters

##### event

`Event`

#### Returns

`void`

***

### init()

> **init**(`opts`): `void`

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

`void`

***

### initContainer()

> `abstract` `protected` **initContainer**(): `void`

#### Returns

`void`

***

### initContainerWidth()

> `protected` **initContainerWidth**(): `void`

Get the desired width for the container element.  This is
derived first from option `width` passed to select2, then
the inline 'style' on the original element, and finally
falls back to the jQuery calculated element width.

#### Returns

`void`

***

### initSelection()

> `abstract` `protected` **initSelection**(): `void`

#### Returns

`void`

***

### isFocused()

> `abstract` **isFocused**(): `boolean`

#### Returns

`boolean`

***

### isInterfaceEnabled()

> `protected` **isInterfaceEnabled**(): `boolean`

#### Returns

`boolean`

***

### isSelectAllItem()

> `protected` **isSelectAllItem**(`item`): `boolean`

Whether an item is the one that selects all the results that are shown, or clears them, which the select adds
itself, see [Select2Options.selectAll](../interfaces/Select2Options.md#selectall). Only a multiple select has one.

#### Parameters

##### item

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`boolean`

***

### loadMoreIfNeeded()

> `protected` **loadMoreIfNeeded**(): `void`

#### Returns

`void`

***

### monitorSource()

> `protected` **monitorSource**(): `void`

Monitor the original element for changes and update select2 accordingly

#### Returns

`void`

***

### moveHighlight()

> `protected` **moveHighlight**(`delta`): `void`

#### Parameters

##### delta

`number`

#### Returns

`void`

***

### onSelect()

> `abstract` `protected` **onSelect**(`item`, `options?`): `void`

#### Parameters

##### item

[`Select2Item`](../interfaces/Select2Item.md)

##### options?

###### noFocus

`boolean`

#### Returns

`void`

***

### open()

> **open**(): `boolean`

Opens the dropdown

#### Returns

`boolean`

whether or not dropdown was opened. This method will return false if, for example,
the dropdown is already open, or if the 'open' event listener on the element called preventDefault().

***

### opened()

> **opened**(): `boolean`

#### Returns

`boolean`

***

### opening()

> `protected` **opening**(): `void`

#### Returns

`void`

***

### optionToData()

> **optionToData**(`element`): [`Select2Item`](../interfaces/Select2Item.md)

#### Parameters

##### element

`HTMLOptGroupElement` | `HTMLOptionElement`

#### Returns

[`Select2Item`](../interfaces/Select2Item.md)

***

### positionDropdown()

> **positionDropdown**(): `void`

#### Returns

`void`

***

### postprocessResults()

> `abstract` `protected` **postprocessResults**(`data`, `initial`, `noHighlightUpdate?`): `void`

#### Parameters

##### data

[`Select2Result`](../interfaces/Select2Result.md)

##### initial

`boolean`

##### noHighlightUpdate?

`boolean`

#### Returns

`void`

***

### prepareOpts()

> `protected` **prepareOpts**(`opts`): [`Select2Options`](../interfaces/Select2Options.md)

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

[`Select2Options`](../interfaces/Select2Options.md)

***

### readonly()

> **readonly**(`enabled?`): `void`

#### Parameters

##### enabled?

`boolean`

#### Returns

`void`

***

### removeHighlight()

> `protected` **removeHighlight**(): `void`

#### Returns

`void`

***

### selectHighlighted()

> `protected` **selectHighlighted**(`options?`): `void`

#### Parameters

##### options?

`any`

#### Returns

`void`

***

### shouldOpen()

> `protected` **shouldOpen**(): `boolean`

#### Returns

`boolean`

***

### showSearch()

> `protected` **showSearch**(`showSearchInput`): `void`

Shows or hides the search box of the dropdown, which stays focusable when it is hidden, so that the keys still
reach the results. Only a select that has its search box in the dropdown has one, e.g. a single select, or a
checklist, see [Select2Options.checkList](../interfaces/Select2Options.md#checklist).

#### Parameters

##### showSearchInput

`boolean`

Whether to show the search box.

#### Returns

`void`

***

### tabOut()

> `protected` **tabOut**(`e`, `from`): `void`

Leaves the control with Tab, or Shift+Tab, from its dropdown: closes it, which the select does before, and moves
the focus to the next element, or the previous one, from the control, as the search input is in the dropdown, at
the end of the page, from which the browser would move it.

#### Parameters

##### e

`KeyboardEvent`

The key event.

##### from

`HTMLElement`

The element of the control that takes the focus, from which the focus moves.

#### Returns

`void`

***

### tabSelects()

> `protected` **tabSelects**(): `boolean`

Whether Tab selects the highlighted result as it leaves the control: only when the user pointed at it, by typing a
search, which highlights a result that is found, or by moving the highlight with the arrow keys, so that opening
the dropdown and leaving it with Tab does not change the value to the result that happens to be highlighted. The
mouse does not count, as it often rests over the results by chance.

#### Returns

`boolean`

***

### tokenize()

> `protected` **tokenize**(): `string`

Default tokenizer function which does nothing

#### Returns

`string`

***

### touchMoved()

> `protected` **touchMoved**(): `void`

#### Returns

`void`

***

### triggerChange()

> `protected` **triggerChange**(`details?`): `void`

Triggers the change event on the source element

#### Parameters

##### details?

`any`

#### Returns

`void`

***

### triggerSelect()

> `protected` **triggerSelect**(`data`): `boolean`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`boolean`

***

### updateResults()

> `protected` **updateResults**(`initial?`): `void`

#### Parameters

##### initial?

`boolean`

whether or not this is the call to this method right after the dropdown has been opened

#### Returns

`void`

***

### val()

> `abstract` **val**(`value?`): `string` \| `string`[]

#### Parameters

##### value?

`string` | `string`[]

#### Returns

`string` \| `string`[]

***

### withSelectAllItem()

> `protected` **withSelectAllItem**(`results`, `more?`): [`Select2Item`](../interfaces/Select2Item.md)[]

Returns the first page of results with the item that selects them all, when the select has one, see
[Select2Options.selectAll](../interfaces/Select2Options.md#selectall). The results are not changed.

#### Parameters

##### results

[`Select2Item`](../interfaces/Select2Item.md)[]

The first page of results.

##### more?

`boolean`

#### Returns

[`Select2Item`](../interfaces/Select2Item.md)[]
