[@serenity-is/corelib](../README.md) / MultiSelect2

# Class: MultiSelect2

Defined in: [src/ui/editors/select2.tsx:3337](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3337)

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

Defined in: [src/ui/editors/select2.tsx:1213](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1213)

Whether the results were touched, when the click that follows selects what is highlighted, see handleDropdownClick.

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`_touchEvent`](AbstractSelect2.md#_touchevent)

***

### autofocus

> `protected` **autofocus**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1216)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`autofocus`](AbstractSelect2.md#autofocus)

***

### container

> **container**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1217](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1217)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`container`](AbstractSelect2.md#container)

***

### containerEventName

> `protected` **containerEventName**: `string`

Defined in: [src/ui/editors/select2.tsx:1219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1219)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`containerEventName`](AbstractSelect2.md#containereventname)

***

### containerId

> `protected` **containerId**: `string`

Defined in: [src/ui/editors/select2.tsx:1218](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1218)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`containerId`](AbstractSelect2.md#containerid)

***

### context

> `protected` **context**: `any`

Defined in: [src/ui/editors/select2.tsx:1220](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1220)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`context`](AbstractSelect2.md#context)

***

### dropdown

> **dropdown**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1221](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1221)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`dropdown`](AbstractSelect2.md#dropdown)

***

### elementTabIndex

> `protected` **elementTabIndex**: `string`

Defined in: [src/ui/editors/select2.tsx:1222](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1222)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`elementTabIndex`](AbstractSelect2.md#elementtabindex)

***

### enabledInterface

> `protected` **enabledInterface**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1223)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`enabledInterface`](AbstractSelect2.md#enabledinterface)

***

### focusser

> `protected` **focusser**: `HTMLInputElement`

Defined in: [src/ui/editors/select2.tsx:3347](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3347)

The input that has the focus of a checklist while it is closed, see [Select2Options.checkList](../interfaces/Select2Options.md#checklist).

***

### highlightNavigated

> `protected` **highlightNavigated**: `boolean`

Defined in: [src/ui/editors/select2.tsx:2214](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2214)

Whether the highlight was moved with the arrow keys since the dropdown was opened, see [tabSelects](AbstractSelect2.md#tabselects).

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`highlightNavigated`](AbstractSelect2.md#highlightnavigated)

***

### id()

> `protected` **id**: (`item`) => `string`

Defined in: [src/ui/editors/select2.tsx:1224](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1224)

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

Defined in: [src/ui/editors/select2.tsx:1225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1225)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`nextSearchTerm`](AbstractSelect2.md#nextsearchterm)

***

### opts

> `protected` **opts**: [`Select2Options`](../interfaces/Select2Options.md)

Defined in: [src/ui/editors/select2.tsx:1226](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1226)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`opts`](AbstractSelect2.md#opts)

***

### propertyObserver

> `protected` **propertyObserver**: `MutationObserver`

Defined in: [src/ui/editors/select2.tsx:1227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1227)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`propertyObserver`](AbstractSelect2.md#propertyobserver)

***

### queryCount

> `protected` **queryCount**: `number`

Defined in: [src/ui/editors/select2.tsx:1228](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1228)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`queryCount`](AbstractSelect2.md#querycount)

***

### results

> `protected` **results**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1229](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1229)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`results`](AbstractSelect2.md#results)

***

### resultsPage

> `protected` **resultsPage**: `number`

Defined in: [src/ui/editors/select2.tsx:1230](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1230)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`resultsPage`](AbstractSelect2.md#resultspage)

***

### search

> **search**: `HTMLInputElement`

Defined in: [src/ui/editors/select2.tsx:1231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1231)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`search`](AbstractSelect2.md#search)

***

### select

> `protected` **select**: `HTMLSelectElement`

Defined in: [src/ui/editors/select2.tsx:1475](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1475)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`select`](AbstractSelect2.md#select)

***

### selection

> `protected` **selection**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1232](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1232)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`selection`](AbstractSelect2.md#selection)

***

### showSearchInput

> `protected` **showSearchInput**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1233)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`showSearchInput`](AbstractSelect2.md#showsearchinput)

## Methods

### addSelectedChoice()

> `protected` **addSelectedChoice**(`data`): `void`

Defined in: [src/ui/editors/select2.tsx:4199](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4199)

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`void`

***

### blur()

> `protected` **blur**(): `void`

Defined in: [src/ui/editors/select2.tsx:2628](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2628)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`blur`](AbstractSelect2.md#blur)

***

### buildChangeDetails()

> `protected` **buildChangeDetails**(`old`, `current`): `object`

Defined in: [src/ui/editors/select2.tsx:4659](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4659)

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

Defined in: [src/ui/editors/select2.tsx:4192](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4192)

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

Defined in: [src/ui/editors/select2.tsx:3878](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3878)

Clears the selection of a checklist, as its clear button does.

#### Returns

`void`

***

### clearDropdownAlignmentPreference()

> `protected` **clearDropdownAlignmentPreference**(): `void`

Defined in: [src/ui/editors/select2.tsx:1966](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1966)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`clearDropdownAlignmentPreference`](AbstractSelect2.md#cleardropdownalignmentpreference)

***

### clearPlaceholder()

> `protected` **clearPlaceholder**(): `void`

Defined in: [src/ui/editors/select2.tsx:3950](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3950)

#### Returns

`void`

***

### clearSearch()

> `protected` **clearSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:3920](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3920)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`clearSearch`](AbstractSelect2.md#clearsearch)

***

### clearTouchMoved()

> `protected` **clearTouchMoved**(): `void`

Defined in: [src/ui/editors/select2.tsx:2293](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2293)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`clearTouchMoved`](AbstractSelect2.md#cleartouchmoved)

***

### close()

> **close**(): `void`

Defined in: [src/ui/editors/select2.tsx:4025](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4025)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`close`](AbstractSelect2.md#close)

***

### countSelectableResults()

> `protected` **countSelectableResults**(): `number`

Defined in: [src/ui/editors/select2.tsx:2297](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2297)

#### Returns

`number`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`countSelectableResults`](AbstractSelect2.md#countselectableresults)

***

### createContainer()

> `protected` **createContainer**(): `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:3349](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3349)

#### Returns

`HTMLElement`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`createContainer`](AbstractSelect2.md#createcontainer)

***

### data()

#### Call Signature

> **data**(): [`Select2Item`](../interfaces/Select2Item.md)[]

Defined in: [src/ui/editors/select2.tsx:4759](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4759)

##### Returns

[`Select2Item`](../interfaces/Select2Item.md)[]

##### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`data`](AbstractSelect2.md#data)

#### Call Signature

> **data**(`values`, `triggerChange?`): `void`

Defined in: [src/ui/editors/select2.tsx:4760](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4760)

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

Defined in: [src/ui/editors/select2.tsx:3462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3462)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`destroy`](AbstractSelect2.md#destroy)

***

### disable()

> **disable**(): `void`

Defined in: [src/ui/editors/select2.tsx:1807](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1807)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`disable`](AbstractSelect2.md#disable)

***

### enable()

> **enable**(`enabled?`): `void`

Defined in: [src/ui/editors/select2.tsx:1798](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1798)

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

Defined in: [src/ui/editors/select2.tsx:3888](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3888)

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`enableInterface`](AbstractSelect2.md#enableinterface)

***

### ensureHighlightVisible()

> `protected` **ensureHighlightVisible**(): `void`

Defined in: [src/ui/editors/select2.tsx:2162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2162)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`ensureHighlightVisible`](AbstractSelect2.md#ensurehighlightvisible)

***

### externalSearch()

> `protected` **externalSearch**(`term`): `void`

Defined in: [src/ui/editors/select2.tsx:2130](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2130)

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

Defined in: [src/ui/editors/select2.tsx:4532](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4532)

The results that can be highlighted: a checklist keeps the ones that are selected, which a click toggles.

#### Returns

`Element`[]

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`findHighlightableChoices`](AbstractSelect2.md#findhighlightablechoices)

***

### focus()

> **focus**(): `void`

Defined in: [src/ui/editors/select2.tsx:4043](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4043)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`focus`](AbstractSelect2.md#focus)

***

### focusSearch()

> `protected` **focusSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:2640](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2640)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`focusSearch`](AbstractSelect2.md#focussearch)

***

### getMaximumSelectionSize()

> `protected` **getMaximumSelectionSize**(): `any`

Defined in: [src/ui/editors/select2.tsx:2158](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2158)

#### Returns

`any`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getMaximumSelectionSize`](AbstractSelect2.md#getmaximumselectionsize)

***

### getMaxSearchWidth()

> `protected` **getMaxSearchWidth**(): `number`

Defined in: [src/ui/editors/select2.tsx:4618](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4618)

#### Returns

`number`

***

### getPlaceholder()

> `protected` **getPlaceholder**(): `string`

Defined in: [src/ui/editors/select2.tsx:2661](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2661)

#### Returns

`string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholder`](AbstractSelect2.md#getplaceholder)

***

### getPlaceholderOption()

> `protected` **getPlaceholderOption**(): `HTMLOptionElement`

Defined in: [src/ui/editors/select2.tsx:2676](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2676)

#### Returns

`HTMLOptionElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholderOption`](AbstractSelect2.md#getplaceholderoption)

***

### getVal()

> `protected` **getVal**(): `string`[]

Defined in: [src/ui/editors/select2.tsx:4632](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4632)

#### Returns

`string`[]

***

### handleDropdownMouseUp()

> `protected` **handleDropdownMouseUp**(`e`): `void`

Defined in: [src/ui/editors/select2.tsx:4539](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4539)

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

Defined in: [src/ui/editors/select2.tsx:4483](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4483)

Enter accepts the selection of a checklist, which Space and clicks make, and closes it.

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`handleEnter`](AbstractSelect2.md#handleenter)

***

### handleRemoveKey()

> `protected` **handleRemoveKey**(`key`): `boolean`

Defined in: [src/ui/editors/select2.tsx:3857](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3857)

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

Defined in: [src/ui/editors/select2.tsx:2386](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2386)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchBlur`](AbstractSelect2.md#handlesearchblur)

***

### handleSearchFocus()

> `protected` **handleSearchFocus**(): `void`

Defined in: [src/ui/editors/select2.tsx:2382](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2382)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchFocus`](AbstractSelect2.md#handlesearchfocus)

***

### handleSearchInput()

> `protected` **handleSearchInput**(): `void`

Defined in: [src/ui/editors/select2.tsx:2378](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2378)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchInput`](AbstractSelect2.md#handlesearchinput)

***

### handleSpace()

> `protected` **handleSpace**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:4474](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4474)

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

Defined in: [src/ui/editors/select2.tsx:2257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2257)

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

Defined in: [src/ui/editors/select2.tsx:2301](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2301)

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

Defined in: [src/ui/editors/select2.tsx:1279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1279)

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

Defined in: [src/ui/editors/select2.tsx:3480](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3480)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initContainer`](AbstractSelect2.md#initcontainer)

***

### initContainerWidth()

> `protected` **initContainerWidth**(): `void`

Defined in: [src/ui/editors/select2.tsx:2696](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2696)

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

Defined in: [src/ui/editors/select2.tsx:3898](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3898)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initSelection`](AbstractSelect2.md#initselection)

***

### isChecklist()

> `protected` **isChecklist**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:4527](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4527)

Whether the selection is a checklist, which keeps the selected results in the list, and toggles them, see
[Select2Options.checkList](../interfaces/Select2Options.md#checklist).

#### Returns

`boolean`

***

### isFocused()

> **isFocused**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:4048](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4048)

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`isFocused`](AbstractSelect2.md#isfocused)

***

### isInterfaceEnabled()

> `protected` **isInterfaceEnabled**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1781](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1781)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`isInterfaceEnabled`](AbstractSelect2.md#isinterfaceenabled)

***

### isSelectAllItem()

> `protected` **isSelectAllItem**(`item`): `boolean`

Defined in: [src/ui/editors/select2.tsx:4447](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4447)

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

Defined in: [src/ui/editors/select2.tsx:2312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2312)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`loadMoreIfNeeded`](AbstractSelect2.md#loadmoreifneeded)

***

### monitorSource()

> `protected` **monitorSource**(): `void`

Defined in: [src/ui/editors/select2.tsx:1730](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1730)

Monitor the original element for changes and update select2 accordingly

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`monitorSource`](AbstractSelect2.md#monitorsource)

***

### moveHighlight()

> `protected` **moveHighlight**(`delta`): `void`

Defined in: [src/ui/editors/select2.tsx:4490](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4490)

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

Defined in: [src/ui/editors/select2.tsx:4116](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4116)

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

Defined in: [src/ui/editors/select2.tsx:4738](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4738)

#### Returns

`void`

***

### onSortStart()

> `protected` **onSortStart**(): `void`

Defined in: [src/ui/editors/select2.tsx:4727](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4727)

#### Returns

`void`

***

### open()

> **open**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1978](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1978)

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

Defined in: [src/ui/editors/select2.tsx:1820](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1820)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`opened`](AbstractSelect2.md#opened)

***

### opening()

> `protected` **opening**(): `void`

Defined in: [src/ui/editors/select2.tsx:3957](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3957)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`opening`](AbstractSelect2.md#opening)

***

### optionToData()

> **optionToData**(`element`): [`Select2Item`](../interfaces/Select2Item.md)

Defined in: [src/ui/editors/select2.tsx:1455](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1455)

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

Defined in: [src/ui/editors/select2.tsx:1824](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1824)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`positionDropdown`](AbstractSelect2.md#positiondropdown)

***

### postprocessResults()

> `protected` **postprocessResults**(`data?`, `initial?`, `noHighlightUpdate?`): `void`

Defined in: [src/ui/editors/select2.tsx:4314](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4314)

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

Defined in: [src/ui/editors/select2.tsx:3389](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3389)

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

Defined in: [src/ui/editors/select2.tsx:1811](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1811)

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

Defined in: [src/ui/editors/select2.tsx:2285](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2285)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`removeHighlight`](AbstractSelect2.md#removehighlight)

***

### resizeSearch()

> `protected` **resizeSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:4628](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4628)

Sizes the search field of the choices, which the styles do: it takes the rest of the line after the choices, and
goes to a line of its own when too little is left. It used to be given a width in pixels, from the text typed and
the width of the container, which made a container whose width is not set, e.g. in a grid of fields, grow as the
user typed, so any width it has is removed.

#### Returns

`void`

***

### selectChoice()

> `protected` **selectChoice**(`choice`): `void`

Defined in: [src/ui/editors/select2.tsx:3444](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3444)

#### Parameters

##### choice

`HTMLElement`

#### Returns

`void`

***

### selectHighlighted()

> `protected` **selectHighlighted**(`options?`): `void`

Defined in: [src/ui/editors/select2.tsx:2644](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2644)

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

Defined in: [src/ui/editors/select2.tsx:4643](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4643)

#### Parameters

##### val

`string`[]

#### Returns

`void`

***

### shouldOpen()

> `protected` **shouldOpen**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1956](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1956)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`shouldOpen`](AbstractSelect2.md#shouldopen)

***

### showSearch()

> `protected` **showSearch**(`showSearchInput`): `void`

Defined in: [src/ui/editors/select2.tsx:2146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2146)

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

Defined in: [src/ui/editors/select2.tsx:2233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2233)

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

Defined in: [src/ui/editors/select2.tsx:2222](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2222)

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

Defined in: [src/ui/editors/select2.tsx:4104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4104)

Default tokenizer function which does nothing

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`tokenize`](AbstractSelect2.md#tokenize)

***

### touchMoved()

> `protected` **touchMoved**(): `void`

Defined in: [src/ui/editors/select2.tsx:2289](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2289)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`touchMoved`](AbstractSelect2.md#touchmoved)

***

### triggerChange()

> `protected` **triggerChange**(`details?`): `void`

Defined in: [src/ui/editors/select2.tsx:1762](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1762)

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

Defined in: [src/ui/editors/select2.tsx:1753](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1753)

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

Defined in: [src/ui/editors/select2.tsx:4276](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4276)

#### Parameters

##### selected

`HTMLElement`

#### Returns

`boolean`

***

### unselectById()

> `protected` **unselectById**(`id`): `void`

Defined in: [src/ui/editors/select2.tsx:4552](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4552)

Unselects an item by its id, e.g. when the row of a checklist that is checked is clicked again.

#### Parameters

##### id

`string`

#### Returns

`void`

***

### updateResults()

> `protected` **updateResults**(`initial?`): `void`

Defined in: [src/ui/editors/select2.tsx:2454](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2454)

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

Defined in: [src/ui/editors/select2.tsx:4055](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4055)

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)[]

#### Returns

`void`

***

### val()

> **val**(`val?`, `triggerChange?`): `string`[]

Defined in: [src/ui/editors/select2.tsx:4680](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4680)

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

Defined in: [src/ui/editors/select2.tsx:4452](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L4452)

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
