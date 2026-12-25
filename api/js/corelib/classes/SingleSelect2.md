[@serenity-is/corelib](../README.md) / SingleSelect2

# Class: SingleSelect2

Defined in: [src/ui/editors/select2.tsx:2777](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2777)

## Extends

- [`AbstractSelect2`](AbstractSelect2.md)

## Constructors

### Constructor

> **new SingleSelect2**(): `SingleSelect2`

#### Returns

`SingleSelect2`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`constructor`](AbstractSelect2.md#constructor)

## Properties

### \_touchEvent

> `protected` **\_touchEvent**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1226](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1226)

Whether the results were touched, when the click that follows selects what is highlighted, see handleDropdownClick.

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`_touchEvent`](AbstractSelect2.md#_touchevent)

***

### autofocus

> `protected` **autofocus**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1229](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1229)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`autofocus`](AbstractSelect2.md#autofocus)

***

### container

> **container**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1230](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1230)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`container`](AbstractSelect2.md#container)

***

### containerEventName

> `protected` **containerEventName**: `string`

Defined in: [src/ui/editors/select2.tsx:1232](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1232)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`containerEventName`](AbstractSelect2.md#containereventname)

***

### containerId

> `protected` **containerId**: `string`

Defined in: [src/ui/editors/select2.tsx:1231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1231)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`containerId`](AbstractSelect2.md#containerid)

***

### context

> `protected` **context**: `any`

Defined in: [src/ui/editors/select2.tsx:1233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1233)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`context`](AbstractSelect2.md#context)

***

### dropdown

> **dropdown**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1234](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1234)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`dropdown`](AbstractSelect2.md#dropdown)

***

### elementTabIndex

> `protected` **elementTabIndex**: `string`

Defined in: [src/ui/editors/select2.tsx:1235](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1235)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`elementTabIndex`](AbstractSelect2.md#elementtabindex)

***

### enabledInterface

> `protected` **enabledInterface**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1236](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1236)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`enabledInterface`](AbstractSelect2.md#enabledinterface)

***

### focusser

> `protected` **focusser**: `HTMLInputElement`

Defined in: [src/ui/editors/select2.tsx:2779](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2779)

***

### highlightNavigated

> `protected` **highlightNavigated**: `boolean`

Defined in: [src/ui/editors/select2.tsx:2225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2225)

Whether the highlight was moved with the arrow keys since the dropdown was opened, see [tabSelects](AbstractSelect2.md#tabselects).

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`highlightNavigated`](AbstractSelect2.md#highlightnavigated)

***

### id()

> `protected` **id**: (`item`) => `string`

Defined in: [src/ui/editors/select2.tsx:1237](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1237)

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

Defined in: [src/ui/editors/select2.tsx:1238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1238)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`nextSearchTerm`](AbstractSelect2.md#nextsearchterm)

***

### opts

> `protected` **opts**: [`Select2Options`](../interfaces/Select2Options.md)

Defined in: [src/ui/editors/select2.tsx:1239](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1239)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`opts`](AbstractSelect2.md#opts)

***

### propertyObserver

> `protected` **propertyObserver**: `MutationObserver`

Defined in: [src/ui/editors/select2.tsx:1240](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1240)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`propertyObserver`](AbstractSelect2.md#propertyobserver)

***

### queryCount

> `protected` **queryCount**: `number`

Defined in: [src/ui/editors/select2.tsx:1241](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1241)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`queryCount`](AbstractSelect2.md#querycount)

***

### results

> `protected` **results**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1242](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1242)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`results`](AbstractSelect2.md#results)

***

### resultsPage

> `protected` **resultsPage**: `number`

Defined in: [src/ui/editors/select2.tsx:1243](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1243)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`resultsPage`](AbstractSelect2.md#resultspage)

***

### search

> **search**: `HTMLInputElement`

Defined in: [src/ui/editors/select2.tsx:1244](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1244)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`search`](AbstractSelect2.md#search)

***

### select

> `protected` **select**: `HTMLSelectElement`

Defined in: [src/ui/editors/select2.tsx:1486](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1486)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`select`](AbstractSelect2.md#select)

***

### selection

> `protected` **selection**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1245](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1245)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`selection`](AbstractSelect2.md#selection)

***

### showSearchInput

> `protected` **showSearchInput**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1246](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1246)

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`showSearchInput`](AbstractSelect2.md#showsearchinput)

## Methods

### blur()

> `protected` **blur**(): `void`

Defined in: [src/ui/editors/select2.tsx:2663](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2663)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`blur`](AbstractSelect2.md#blur)

***

### cancel()

> `protected` **cancel**(`e?`): `void`

Defined in: [src/ui/editors/select2.tsx:2874](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2874)

#### Parameters

##### e?

`Event`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`cancel`](AbstractSelect2.md#cancel)

***

### clear()

> `protected` **clear**(`triggerChange?`): `void`

Defined in: [src/ui/editors/select2.tsx:3087](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3087)

#### Parameters

##### triggerChange?

`boolean`

#### Returns

`void`

***

### clearDropdownAlignmentPreference()

> `protected` **clearDropdownAlignmentPreference**(): `void`

Defined in: [src/ui/editors/select2.tsx:1977](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1977)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`clearDropdownAlignmentPreference`](AbstractSelect2.md#cleardropdownalignmentpreference)

***

### clearSearch()

> `protected` **clearSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:3351](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3351)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`clearSearch`](AbstractSelect2.md#clearsearch)

***

### clearTouchMoved()

> `protected` **clearTouchMoved**(): `void`

Defined in: [src/ui/editors/select2.tsx:2304](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2304)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`clearTouchMoved`](AbstractSelect2.md#cleartouchmoved)

***

### close()

> **close**(): `void`

Defined in: [src/ui/editors/select2.tsx:2848](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2848)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`close`](AbstractSelect2.md#close)

***

### countSelectableResults()

> `protected` **countSelectableResults**(): `number`

Defined in: [src/ui/editors/select2.tsx:2308](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2308)

#### Returns

`number`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`countSelectableResults`](AbstractSelect2.md#countselectableresults)

***

### createContainer()

> **createContainer**(): `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:2781](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2781)

#### Returns

`HTMLElement`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`createContainer`](AbstractSelect2.md#createcontainer)

***

### data()

> **data**(`value?`): `void` \| [`Select2Item`](../interfaces/Select2Item.md)

Defined in: [src/ui/editors/select2.tsx:3356](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3356)

#### Parameters

##### value?

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`void` \| [`Select2Item`](../interfaces/Select2Item.md)

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`data`](AbstractSelect2.md#data)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/editors/select2.tsx:2883](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2883)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`destroy`](AbstractSelect2.md#destroy)

***

### disable()

> **disable**(): `void`

Defined in: [src/ui/editors/select2.tsx:1818](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1818)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`disable`](AbstractSelect2.md#disable)

***

### enable()

> **enable**(`enabled?`): `void`

Defined in: [src/ui/editors/select2.tsx:1809](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1809)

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

Defined in: [src/ui/editors/select2.tsx:2802](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2802)

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`enableInterface`](AbstractSelect2.md#enableinterface)

***

### ensureHighlightVisible()

> `protected` **ensureHighlightVisible**(): `void`

Defined in: [src/ui/editors/select2.tsx:2173](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2173)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`ensureHighlightVisible`](AbstractSelect2.md#ensurehighlightvisible)

***

### externalSearch()

> `protected` **externalSearch**(`term`): `void`

Defined in: [src/ui/editors/select2.tsx:2141](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2141)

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

Defined in: [src/ui/editors/select2.tsx:2220](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2220)

#### Returns

`Element`[]

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`findHighlightableChoices`](AbstractSelect2.md#findhighlightablechoices)

***

### focus()

> **focus**(): `void`

Defined in: [src/ui/editors/select2.tsx:2859](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2859)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`focus`](AbstractSelect2.md#focus)

***

### focusSearch()

> `protected` **focusSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:2675](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2675)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`focusSearch`](AbstractSelect2.md#focussearch)

***

### getMaximumSelectionSize()

> `protected` **getMaximumSelectionSize**(): `any`

Defined in: [src/ui/editors/select2.tsx:2169](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2169)

#### Returns

`any`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getMaximumSelectionSize`](AbstractSelect2.md#getmaximumselectionsize)

***

### getPlaceholder()

> `protected` **getPlaceholder**(): `string`

Defined in: [src/ui/editors/select2.tsx:3174](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3174)

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholder`](AbstractSelect2.md#getplaceholder)

***

### getPlaceholderOption()

> `protected` **getPlaceholderOption**(): `HTMLOptionElement`

Defined in: [src/ui/editors/select2.tsx:2711](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2711)

#### Returns

`HTMLOptionElement`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholderOption`](AbstractSelect2.md#getplaceholderoption)

***

### handleDropdownMouseUp()

> `protected` **handleDropdownMouseUp**(`e`): `void`

Defined in: [src/ui/editors/select2.tsx:1488](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1488)

#### Parameters

##### e

`Event`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleDropdownMouseUp`](AbstractSelect2.md#handledropdownmouseup)

***

### handleEnter()

> `protected` **handleEnter**(): `void`

Defined in: [src/ui/editors/select2.tsx:1278](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1278)

Handles Enter while the dropdown is open, which selects the highlighted result, unless a select does otherwise, see
[MultiSelect2](MultiSelect2.md), whose checklist accepts its selection with it, and closes.

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleEnter`](AbstractSelect2.md#handleenter)

***

### handleSearchBlur()

> `protected` **handleSearchBlur**(): `void`

Defined in: [src/ui/editors/select2.tsx:2420](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2420)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchBlur`](AbstractSelect2.md#handlesearchblur)

***

### handleSearchFocus()

> `protected` **handleSearchFocus**(): `void`

Defined in: [src/ui/editors/select2.tsx:2416](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2416)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchFocus`](AbstractSelect2.md#handlesearchfocus)

***

### handleSearchInput()

> `protected` **handleSearchInput**(): `void`

Defined in: [src/ui/editors/select2.tsx:2412](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2412)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSearchInput`](AbstractSelect2.md#handlesearchinput)

***

### handleSpace()

> `protected` **handleSpace**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1270](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1270)

Handles Space while the dropdown is open, before it is typed in the search input, which it is when this returns
false, see [MultiSelect2](MultiSelect2.md), whose checklist ticks the item that selects all the results with it.

#### Returns

`boolean`

True when Space was handled.

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`handleSpace`](AbstractSelect2.md#handlespace)

***

### highlight()

> `protected` **highlight**(`index?`): `number`

Defined in: [src/ui/editors/select2.tsx:2268](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2268)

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

Defined in: [src/ui/editors/select2.tsx:2312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2312)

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

Defined in: [src/ui/editors/select2.tsx:1292](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1292)

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`init`](AbstractSelect2.md#init)

***

### initContainer()

> **initContainer**(): `void`

Defined in: [src/ui/editors/select2.tsx:2894](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2894)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initContainer`](AbstractSelect2.md#initcontainer)

***

### initContainerWidth()

> `protected` **initContainerWidth**(): `void`

Defined in: [src/ui/editors/select2.tsx:2731](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2731)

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

Defined in: [src/ui/editors/select2.tsx:3110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3110)

Sets selection based on source element's value

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initSelection`](AbstractSelect2.md#initselection)

***

### isFocused()

> **isFocused**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:2870](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2870)

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`isFocused`](AbstractSelect2.md#isfocused)

***

### isInterfaceEnabled()

> `protected` **isInterfaceEnabled**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1792](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1792)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`isInterfaceEnabled`](AbstractSelect2.md#isinterfaceenabled)

***

### isPlaceholderOptionSelected()

> `protected` **isPlaceholderOptionSelected**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:3130](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3130)

#### Returns

`boolean`

***

### isSelectAllItem()

> `protected` **isSelectAllItem**(`item`): `boolean`

Defined in: [src/ui/editors/select2.tsx:1252](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1252)

Whether an item is the one that selects all the results that are shown, or clears them, which the select adds
itself, see [Select2Options.selectAll](../interfaces/Select2Options.md#selectall). Only a multiple select has one.

#### Parameters

##### item

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`isSelectAllItem`](AbstractSelect2.md#isselectallitem)

***

### loadMoreIfNeeded()

> `protected` **loadMoreIfNeeded**(): `void`

Defined in: [src/ui/editors/select2.tsx:2328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2328)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`loadMoreIfNeeded`](AbstractSelect2.md#loadmoreifneeded)

***

### monitorSource()

> `protected` **monitorSource**(): `void`

Defined in: [src/ui/editors/select2.tsx:1741](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1741)

Monitor the original element for changes and update select2 accordingly

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`monitorSource`](AbstractSelect2.md#monitorsource)

***

### moveHighlight()

> `protected` **moveHighlight**(`delta`): `void`

Defined in: [src/ui/editors/select2.tsx:2253](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2253)

#### Parameters

##### delta

`number`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`moveHighlight`](AbstractSelect2.md#movehighlight)

***

### onSelect()

> `protected` **onSelect**(`data`, `options`): `void`

Defined in: [src/ui/editors/select2.tsx:3243](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3243)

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

### open()

> **open**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1989](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1989)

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

Defined in: [src/ui/editors/select2.tsx:1831](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1831)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`opened`](AbstractSelect2.md#opened)

***

### opening()

> `protected` **opening**(): `void`

Defined in: [src/ui/editors/select2.tsx:2810](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2810)

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`opening`](AbstractSelect2.md#opening)

***

### optionToData()

> **optionToData**(`element`): [`Select2Item`](../interfaces/Select2Item.md)

Defined in: [src/ui/editors/select2.tsx:1466](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1466)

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

Defined in: [src/ui/editors/select2.tsx:1835](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1835)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`positionDropdown`](AbstractSelect2.md#positiondropdown)

***

### postprocessResults()

> `protected` **postprocessResults**(`data`, `initial`, `noHighlightUpdate?`): `void`

Defined in: [src/ui/editors/select2.tsx:3212](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3212)

#### Parameters

##### data

[`Select2Result`](../interfaces/Select2Result.md)

##### initial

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

Defined in: [src/ui/editors/select2.tsx:3139](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3139)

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

Defined in: [src/ui/editors/select2.tsx:1822](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1822)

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

Defined in: [src/ui/editors/select2.tsx:2296](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2296)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`removeHighlight`](AbstractSelect2.md#removehighlight)

***

### selectHighlighted()

> `protected` **selectHighlighted**(`options?`): `void`

Defined in: [src/ui/editors/select2.tsx:2679](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2679)

#### Parameters

##### options?

`any`

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`selectHighlighted`](AbstractSelect2.md#selecthighlighted)

***

### setPlaceholder()

> `protected` **setPlaceholder**(): `void`

Defined in: [src/ui/editors/select2.tsx:3185](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3185)

#### Returns

`void`

***

### shouldOpen()

> `protected` **shouldOpen**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1967](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1967)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`shouldOpen`](AbstractSelect2.md#shouldopen)

***

### showSearch()

> `protected` **showSearch**(`showSearchInput`): `void`

Defined in: [src/ui/editors/select2.tsx:2157](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2157)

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

Defined in: [src/ui/editors/select2.tsx:2244](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2244)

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

Defined in: [src/ui/editors/select2.tsx:2233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2233)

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

Defined in: [src/ui/editors/select2.tsx:2408](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2408)

Default tokenizer function which does nothing

#### Returns

`string`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`tokenize`](AbstractSelect2.md#tokenize)

***

### touchMoved()

> `protected` **touchMoved**(): `void`

Defined in: [src/ui/editors/select2.tsx:2300](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2300)

#### Returns

`void`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`touchMoved`](AbstractSelect2.md#touchmoved)

***

### triggerChange()

> `protected` **triggerChange**(`details?`): `void`

Defined in: [src/ui/editors/select2.tsx:1773](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1773)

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

Defined in: [src/ui/editors/select2.tsx:1764](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1764)

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`boolean`

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`triggerSelect`](AbstractSelect2.md#triggerselect)

***

### updateResults()

> `protected` **updateResults**(`initial?`): `void`

Defined in: [src/ui/editors/select2.tsx:2488](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2488)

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

Defined in: [src/ui/editors/select2.tsx:3267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3267)

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`void`

***

### val()

> **val**(`val?`, `triggerChange?`): `string`

Defined in: [src/ui/editors/select2.tsx:3297](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L3297)

#### Parameters

##### val?

`string`

##### triggerChange?

`boolean`

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`val`](AbstractSelect2.md#val)

***

### withSelectAllItem()

> `protected` **withSelectAllItem**(`results`, `more?`): [`Select2Item`](../interfaces/Select2Item.md)[]

Defined in: [src/ui/editors/select2.tsx:1261](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1261)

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

#### Inherited from

[`AbstractSelect2`](AbstractSelect2.md).[`withSelectAllItem`](AbstractSelect2.md#withselectallitem)
