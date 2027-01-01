[@serenity-is/corelib](../README.md) / MultiSelect2

# Class: MultiSelect2

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

## Extends

- [`AbstractSelect2`](AbstractSelect2.md)

## Properties

### focusser

> `protected` **focusser**: `HTMLInputElement`

The input that has the focus of a checklist while it is closed, see [Select2Options.checkList](../interfaces/Select2Options.md#checklist).

## Methods

### addSelectedChoice()

> `protected` **addSelectedChoice**(`data`): `void`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`void`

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

[`Select2Item`](../interfaces/Select2Item.md)[]

##### removed

[`Select2Item`](../interfaces/Select2Item.md)[]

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

### close()

> **close**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`close`](AbstractSelect2.md#close)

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

#### Call Signature

> **data**(`values`, `triggerChange?`): `void`

##### Parameters

###### values

[`Select2Item`](../interfaces/Select2Item.md)[]

###### triggerChange?

`boolean`

##### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`data`](AbstractSelect2.md#data)

***

### destroy()

> **destroy**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`destroy`](AbstractSelect2.md#destroy)

***

### enableInterface()

> `protected` **enableInterface**(): `boolean`

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`enableInterface`](AbstractSelect2.md#enableinterface)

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

### getMaxSearchWidth()

> `protected` **getMaxSearchWidth**(): `number`

#### Returns

`number`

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

### initContainer()

> `protected` **initContainer**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initContainer`](AbstractSelect2.md#initcontainer)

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

### opening()

> `protected` **opening**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`opening`](AbstractSelect2.md#opening)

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

### setVal()

> `protected` **setVal**(`val`): `void`

#### Parameters

##### val

`string`[]

#### Returns

`void`

***

### tokenize()

> `protected` **tokenize**(): `string`

Default tokenizer function which does nothing

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`tokenize`](AbstractSelect2.md#tokenize)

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

## Inherited Members

From [`AbstractSelect2`](AbstractSelect2.md): [`_touchEvent`](AbstractSelect2.md#_touchevent), [`autofocus`](AbstractSelect2.md#autofocus), [`blur`](AbstractSelect2.md#blur), [`clearDropdownAlignmentPreference`](AbstractSelect2.md#cleardropdownalignmentpreference), [`clearTouchMoved`](AbstractSelect2.md#cleartouchmoved), [`container`](AbstractSelect2.md#container), [`containerEventName`](AbstractSelect2.md#containereventname), [`containerId`](AbstractSelect2.md#containerid), [`context`](AbstractSelect2.md#context), [`countSelectableResults`](AbstractSelect2.md#countselectableresults), [`disable`](AbstractSelect2.md#disable), [`dropdown`](AbstractSelect2.md#dropdown), [`elementTabIndex`](AbstractSelect2.md#elementtabindex), [`enable`](AbstractSelect2.md#enable), [`enabledInterface`](AbstractSelect2.md#enabledinterface), [`ensureHighlightVisible`](AbstractSelect2.md#ensurehighlightvisible), [`externalSearch`](AbstractSelect2.md#externalsearch), [`focusSearch`](AbstractSelect2.md#focussearch), [`getMaximumSelectionSize`](AbstractSelect2.md#getmaximumselectionsize), [`getPlaceholder`](AbstractSelect2.md#getplaceholder), [`getPlaceholderOption`](AbstractSelect2.md#getplaceholderoption), [`handleSearchBlur`](AbstractSelect2.md#handlesearchblur), [`handleSearchFocus`](AbstractSelect2.md#handlesearchfocus), [`handleSearchInput`](AbstractSelect2.md#handlesearchinput), [`highlight`](AbstractSelect2.md#highlight), [`highlightNavigated`](AbstractSelect2.md#highlightnavigated), [`highlightUnderEvent`](AbstractSelect2.md#highlightunderevent), [`id`](AbstractSelect2.md#id), [`init`](AbstractSelect2.md#init), [`initContainerWidth`](AbstractSelect2.md#initcontainerwidth), [`isInterfaceEnabled`](AbstractSelect2.md#isinterfaceenabled), [`loadMoreIfNeeded`](AbstractSelect2.md#loadmoreifneeded), [`monitorSource`](AbstractSelect2.md#monitorsource), [`nextSearchTerm`](AbstractSelect2.md#nextsearchterm), [`open`](AbstractSelect2.md#open), [`opened`](AbstractSelect2.md#opened), [`optionToData`](AbstractSelect2.md#optiontodata), [`opts`](AbstractSelect2.md#opts), [`positionDropdown`](AbstractSelect2.md#positiondropdown), [`propertyObserver`](AbstractSelect2.md#propertyobserver), [`queryCount`](AbstractSelect2.md#querycount), [`readonly`](AbstractSelect2.md#readonly), [`removeHighlight`](AbstractSelect2.md#removehighlight), [`results`](AbstractSelect2.md#results), [`resultsPage`](AbstractSelect2.md#resultspage), [`search`](AbstractSelect2.md#search), [`select`](AbstractSelect2.md#select), [`selectHighlighted`](AbstractSelect2.md#selecthighlighted), [`selection`](AbstractSelect2.md#selection), [`shouldOpen`](AbstractSelect2.md#shouldopen), [`showSearch`](AbstractSelect2.md#showsearch), [`showSearchInput`](AbstractSelect2.md#showsearchinput), [`tabOut`](AbstractSelect2.md#tabout), [`tabSelects`](AbstractSelect2.md#tabselects), [`touchMoved`](AbstractSelect2.md#touchmoved), [`triggerChange`](AbstractSelect2.md#triggerchange), [`triggerSelect`](AbstractSelect2.md#triggerselect), [`updateResults`](AbstractSelect2.md#updateresults)
