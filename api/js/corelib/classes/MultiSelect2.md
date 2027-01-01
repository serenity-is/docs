[@serenity-is/corelib](../README.md) / MultiSelect2

# Class: MultiSelect2

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

## Extends

- [`AbstractSelect2`](AbstractSelect2.md)

## Constructors

### Constructor

> **new MultiSelect2**(): `MultiSelect2`

#### Returns

`MultiSelect2`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`constructor`](AbstractSelect2.md#constructor)

## Properties

### \_touchEvent

> `protected` **\_touchEvent**: `boolean`

Whether the results were touched, when the click that follows selects what is highlighted, see handleDropdownClick.

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`_touchEvent`](AbstractSelect2.md#_touchevent)

***

### autofocus

> `protected` **autofocus**: `boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`autofocus`](AbstractSelect2.md#autofocus)

***

### container

> **container**: `HTMLElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`container`](AbstractSelect2.md#container)

***

### containerEventName

> `protected` **containerEventName**: `string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`containerEventName`](AbstractSelect2.md#containereventname)

***

### containerId

> `protected` **containerId**: `string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`containerId`](AbstractSelect2.md#containerid)

***

### context

> `protected` **context**: `any`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`context`](AbstractSelect2.md#context)

***

### dropdown

> **dropdown**: `HTMLElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`dropdown`](AbstractSelect2.md#dropdown)

***

### elementTabIndex

> `protected` **elementTabIndex**: `string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`elementTabIndex`](AbstractSelect2.md#elementtabindex)

***

### enabledInterface

> `protected` **enabledInterface**: `boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`enabledInterface`](AbstractSelect2.md#enabledinterface)

***

### focusser

> `protected` **focusser**: `HTMLInputElement`

The input that has the focus of a checklist while it is closed, see [Select2Options.checkList](../interfaces/Select2Options.md#checklist).

***

### highlightNavigated

> `protected` **highlightNavigated**: `boolean`

Whether the highlight was moved with the arrow keys since the dropdown was opened, see [tabSelects](AbstractSelect2.md#tabselects).

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`highlightNavigated`](AbstractSelect2.md#highlightnavigated)

***

### id()

> `protected` **id**: (`item`) => `string`

#### Parameters

##### item

`any`

#### Returns

`string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`id`](AbstractSelect2.md#id)

***

### nextSearchTerm

> `protected` **nextSearchTerm**: `string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`nextSearchTerm`](AbstractSelect2.md#nextsearchterm)

***

### opts

> `protected` **opts**: [`Select2Options`](../interfaces/Select2Options.md)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`opts`](AbstractSelect2.md#opts)

***

### propertyObserver

> `protected` **propertyObserver**: `MutationObserver`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`propertyObserver`](AbstractSelect2.md#propertyobserver)

***

### queryCount

> `protected` **queryCount**: `number`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`queryCount`](AbstractSelect2.md#querycount)

***

### results

> `protected` **results**: `HTMLElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`results`](AbstractSelect2.md#results)

***

### resultsPage

> `protected` **resultsPage**: `number`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`resultsPage`](AbstractSelect2.md#resultspage)

***

### search

> **search**: `HTMLInputElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`search`](AbstractSelect2.md#search)

***

### select

> `protected` **select**: `HTMLSelectElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`select`](AbstractSelect2.md#select)

***

### selection

> `protected` **selection**: `HTMLElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`selection`](AbstractSelect2.md#selection)

***

### showSearchInput

> `protected` **showSearchInput**: `boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`showSearchInput`](AbstractSelect2.md#showsearchinput)

## Methods

### addSelectedChoice()

> `protected` **addSelectedChoice**(`data`): `void`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`void`

***

### blur()

> `protected` **blur**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`blur`](AbstractSelect2.md#blur)

***

### buildChangeDetails()

> `protected` **buildChangeDetails**(`old`, `current`): `object`

#### Parameters

##### old

[`Select2Item`](../interfaces/Select2Item.md)[]

##### current

[`Select2Item`](../interfaces/Select2Item.md)[]

#### Returns

`object`

##### added

> **added**: [`Select2Item`](../interfaces/Select2Item.md)[] = `currentCopy`

##### removed

> **removed**: [`Select2Item`](../interfaces/Select2Item.md)[] = `oldCopy`

***

### cancel()

> `protected` **cancel**(`e?`): `void`

#### Parameters

##### e?

`Event`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`cancel`](AbstractSelect2.md#cancel)

***

### clearCheckList()

> `protected` **clearCheckList**(): `void`

Clears the selection of a checklist, as its clear button does.

#### Returns

`void`

***

### clearDropdownAlignmentPreference()

> `protected` **clearDropdownAlignmentPreference**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`clearDropdownAlignmentPreference`](AbstractSelect2.md#cleardropdownalignmentpreference)

***

### clearPlaceholder()

> `protected` **clearPlaceholder**(): `void`

#### Returns

`void`

***

### clearSearch()

> `protected` **clearSearch**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`clearSearch`](AbstractSelect2.md#clearsearch)

***

### clearTouchMoved()

> `protected` **clearTouchMoved**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`clearTouchMoved`](AbstractSelect2.md#cleartouchmoved)

***

### close()

> **close**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`close`](AbstractSelect2.md#close)

***

### countSelectableResults()

> `protected` **countSelectableResults**(): `number`

#### Returns

`number`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`countSelectableResults`](AbstractSelect2.md#countselectableresults)

***

### createContainer()

> `protected` **createContainer**(): `HTMLElement`

#### Returns

`HTMLElement`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`createContainer`](AbstractSelect2.md#createcontainer)

***

### data()

#### Call Signature

> **data**(): [`Select2Item`](../interfaces/Select2Item.md)[]

##### Returns

[`Select2Item`](../interfaces/Select2Item.md)[]

##### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`data`](AbstractSelect2.md#data)

#### Call Signature

> **data**(`values`, `triggerChange?`): `void`

##### Parameters

###### values

[`Select2Item`](../interfaces/Select2Item.md)[]

###### triggerChange?

`boolean`

##### Returns

`void`

##### Overrides

`AbstractSelect2.data`

***

### destroy()

> **destroy**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`destroy`](AbstractSelect2.md#destroy)

***

### disable()

> **disable**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`disable`](AbstractSelect2.md#disable)

***

### enable()

> **enable**(`enabled?`): `void`

#### Parameters

##### enabled?

`boolean`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`enable`](AbstractSelect2.md#enable)

***

### enableInterface()

> `protected` **enableInterface**(): `boolean`

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`enableInterface`](AbstractSelect2.md#enableinterface)

***

### ensureHighlightVisible()

> `protected` **ensureHighlightVisible**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`ensureHighlightVisible`](AbstractSelect2.md#ensurehighlightvisible)

***

### externalSearch()

> `protected` **externalSearch**(`term`): `void`

Opens control, sets input value, and updates results.

#### Parameters

##### term

`string`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`externalSearch`](AbstractSelect2.md#externalsearch)

***

### findHighlightableChoices()

> `protected` **findHighlightableChoices**(): `Element`[]

The results that can be highlighted: a checklist keeps the ones that are selected, which a click toggles.

#### Returns

`Element`[]

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`findHighlightableChoices`](AbstractSelect2.md#findhighlightablechoices)

***

### focus()

> **focus**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`focus`](AbstractSelect2.md#focus)

***

### focusSearch()

> `protected` **focusSearch**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`focusSearch`](AbstractSelect2.md#focussearch)

***

### getMaximumSelectionSize()

> `protected` **getMaximumSelectionSize**(): `any`

#### Returns

`any`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getMaximumSelectionSize`](AbstractSelect2.md#getmaximumselectionsize)

***

### getMaxSearchWidth()

> `protected` **getMaxSearchWidth**(): `number`

#### Returns

`number`

***

### getPlaceholder()

> `protected` **getPlaceholder**(): `string`

#### Returns

`string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholder`](AbstractSelect2.md#getplaceholder)

***

### getPlaceholderOption()

> `protected` **getPlaceholderOption**(): `HTMLOptionElement`

#### Returns

`HTMLOptionElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholderOption`](AbstractSelect2.md#getplaceholderoption)

***

### getVal()

> `protected` **getVal**(): `string`[]

#### Returns

`string`[]

***

### handleDropdownMouseUp()

> `protected` **handleDropdownMouseUp**(`e`): `void`

#### Parameters

##### e

`Event`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`handleDropdownMouseUp`](AbstractSelect2.md#handledropdownmouseup)

***

### handleEnter()

> `protected` **handleEnter**(): `void`

Enter accepts the selection of a checklist, which Space and clicks make, and closes it.

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`handleEnter`](AbstractSelect2.md#handleenter)

***

### handleRemoveKey()

> `protected` **handleRemoveKey**(`key`): `boolean`

Handles Backspace and Delete on a checklist, which has no choice for each item to remove one by one: Backspace
unticks the last item that was ticked, and Delete clears them all, as the clear button does, when the select allows
it, see [Select2Options.allowClear](../interfaces/Select2Options.md#allowclear).

#### Parameters

##### key

`string`

The key.

#### Returns

`boolean`

True when the key was handled.

***

### handleSearchBlur()

> `protected` **handleSearchBlur**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchBlur`](AbstractSelect2.md#handlesearchblur)

***

### handleSearchFocus()

> `protected` **handleSearchFocus**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchFocus`](AbstractSelect2.md#handlesearchfocus)

***

### handleSearchInput()

> `protected` **handleSearchInput**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchInput`](AbstractSelect2.md#handlesearchinput)

***

### handleSpace()

> `protected` **handleSpace**(): `boolean`

Space ticks, or unticks, the highlighted result of a checklist, as for a check box, and is typed in the search when
no result is highlighted, which is the case after something is typed, see postprocessResults, so that a space can
still be searched for after a word, e.g. "Dairy Products". It is the same whether the search input has the focus
or not, e.g. on a touch device with a hardware keyboard, where it does not get the focus on opening.

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`handleSpace`](AbstractSelect2.md#handlespace)

***

### highlight()

> `protected` **highlight**(`index?`): `number`

#### Parameters

##### index?

`number`

#### Returns

`number`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`highlight`](AbstractSelect2.md#highlight)

***

### highlightUnderEvent()

> `protected` **highlightUnderEvent**(`event`): `void`

#### Parameters

##### event

`Event`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`highlightUnderEvent`](AbstractSelect2.md#highlightunderevent)

***

### init()

> **init**(`opts`): `void`

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`init`](AbstractSelect2.md#init)

***

### initContainer()

> `protected` **initContainer**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initContainer`](AbstractSelect2.md#initcontainer)

***

### initContainerWidth()

> `protected` **initContainerWidth**(): `void`

Get the desired width for the container element.  This is
derived first from option `width` passed to select2, then
the inline 'style' on the original element, and finally
falls back to the jQuery calculated element width.

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`initContainerWidth`](AbstractSelect2.md#initcontainerwidth)

***

### initSelection()

> `protected` **initSelection**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initSelection`](AbstractSelect2.md#initselection)

***

### isChecklist()

> `protected` **isChecklist**(): `boolean`

Whether the selection is a checklist, which keeps the selected results in the list, and toggles them, see
[Select2Options.checkList](../interfaces/Select2Options.md#checklist).

#### Returns

`boolean`

***

### isFocused()

> **isFocused**(): `boolean`

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`isFocused`](AbstractSelect2.md#isfocused)

***

### isInterfaceEnabled()

> `protected` **isInterfaceEnabled**(): `boolean`

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`isInterfaceEnabled`](AbstractSelect2.md#isinterfaceenabled)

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

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`isSelectAllItem`](AbstractSelect2.md#isselectallitem)

***

### loadMoreIfNeeded()

> `protected` **loadMoreIfNeeded**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`loadMoreIfNeeded`](AbstractSelect2.md#loadmoreifneeded)

***

### mergeSelection()

> **mergeSelection**(`loaded`): `void`

Shows the items whose names are loaded, after the user selected or removed others while they were loading.

#### Parameters

##### loaded

[`Select2Item`](../interfaces/Select2Item.md)[]

The items that are loaded.

#### Returns

`void`

***

### monitorSource()

> `protected` **monitorSource**(): `void`

Monitor the original element for changes and update select2 accordingly

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`monitorSource`](AbstractSelect2.md#monitorsource)

***

### moveHighlight()

> `protected` **moveHighlight**(`delta`): `void`

#### Parameters

##### delta

`number`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`moveHighlight`](AbstractSelect2.md#movehighlight)

***

### onSelect()

> `protected` **onSelect**(`data`, `options`): `void`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

##### options

`any`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`onSelect`](AbstractSelect2.md#onselect)

***

### onSortEnd()

> `protected` **onSortEnd**(): `void`

#### Returns

`void`

***

### onSortStart()

> `protected` **onSortStart**(): `void`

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

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`open`](AbstractSelect2.md#open)

***

### opened()

> **opened**(): `boolean`

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`opened`](AbstractSelect2.md#opened)

***

### opening()

> `protected` **opening**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`opening`](AbstractSelect2.md#opening)

***

### optionToData()

> **optionToData**(`element`): [`Select2Item`](../interfaces/Select2Item.md)

#### Parameters

##### element

`HTMLOptGroupElement` | `HTMLOptionElement`

#### Returns

[`Select2Item`](../interfaces/Select2Item.md)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`optionToData`](AbstractSelect2.md#optiontodata)

***

### positionDropdown()

> **positionDropdown**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`positionDropdown`](AbstractSelect2.md#positiondropdown)

***

### postprocessResults()

> `protected` **postprocessResults**(`data?`, `initial?`, `noHighlightUpdate?`): `void`

#### Parameters

##### data?

[`Select2Result`](../interfaces/Select2Result.md)

##### initial?

`boolean`

##### noHighlightUpdate?

`boolean`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`postprocessResults`](AbstractSelect2.md#postprocessresults)

***

### prepareOpts()

> `protected` **prepareOpts**(`opts`): [`Select2Options`](../interfaces/Select2Options.md)

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

[`Select2Options`](../interfaces/Select2Options.md)

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`prepareOpts`](AbstractSelect2.md#prepareopts)

***

### readonly()

> **readonly**(`enabled?`): `void`

#### Parameters

##### enabled?

`boolean`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`readonly`](AbstractSelect2.md#readonly)

***

### removeHighlight()

> `protected` **removeHighlight**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`removeHighlight`](AbstractSelect2.md#removehighlight)

***

### resizeSearch()

> `protected` **resizeSearch**(): `void`

Sizes the search field of the choices, which the styles do: it takes the rest of the line after the choices, and
goes to a line of its own when too little is left. It used to be given a width in pixels, from the text typed and
the width of the container, which made a container whose width is not set, e.g. in a grid of fields, grow as the
user typed, so any width it has is removed.

#### Returns

`void`

***

### selectChoice()

> `protected` **selectChoice**(`choice`): `void`

#### Parameters

##### choice

`HTMLElement`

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

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`selectHighlighted`](AbstractSelect2.md#selecthighlighted)

***

### setVal()

> `protected` **setVal**(`val`): `void`

#### Parameters

##### val

`string`[]

#### Returns

`void`

***

### shouldOpen()

> `protected` **shouldOpen**(): `boolean`

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`shouldOpen`](AbstractSelect2.md#shouldopen)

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

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`showSearch`](AbstractSelect2.md#showsearch)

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

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`tabOut`](AbstractSelect2.md#tabout)

***

### tabSelects()

> `protected` **tabSelects**(): `boolean`

Whether Tab selects the highlighted result as it leaves the control: only when the user pointed at it, by typing a
search, which highlights a result that is found, or by moving the highlight with the arrow keys, so that opening
the dropdown and leaving it with Tab does not change the value to the result that happens to be highlighted. The
mouse does not count, as it often rests over the results by chance.

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`tabSelects`](AbstractSelect2.md#tabselects)

***

### tokenize()

> `protected` **tokenize**(): `string`

Default tokenizer function which does nothing

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`tokenize`](AbstractSelect2.md#tokenize)

***

### touchMoved()

> `protected` **touchMoved**(): `void`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`touchMoved`](AbstractSelect2.md#touchmoved)

***

### triggerChange()

> `protected` **triggerChange**(`details?`): `void`

Triggers the change event on the source element

#### Parameters

##### details?

`any`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`triggerChange`](AbstractSelect2.md#triggerchange)

***

### triggerSelect()

> `protected` **triggerSelect**(`data`): `boolean`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`triggerSelect`](AbstractSelect2.md#triggerselect)

***

### unselect()

> `protected` **unselect**(`selected`): `boolean`

#### Parameters

##### selected

`HTMLElement`

#### Returns

`boolean`

***

### unselectById()

> `protected` **unselectById**(`id`): `void`

Unselects an item by its id, e.g. when the row of a checklist that is checked is clicked again.

#### Parameters

##### id

`string`

#### Returns

`void`

***

### updateResults()

> `protected` **updateResults**(`initial?`): `void`

#### Parameters

##### initial?

`boolean`

whether or not this is the call to this method right after the dropdown has been opened

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`updateResults`](AbstractSelect2.md#updateresults)

***

### updateSelection()

> `protected` **updateSelection**(`data`): `void`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)[]

#### Returns

`void`

***

### val()

> **val**(`val?`, `triggerChange?`): `string`[]

#### Parameters

##### val?

`string`[]

##### triggerChange?

`boolean`

#### Returns

`string`[]

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`val`](AbstractSelect2.md#val)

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

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`withSelectAllItem`](AbstractSelect2.md#withselectallitem)
