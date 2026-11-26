[@serenity-is/corelib](../README.md) / AbstractSelect2

# Abstract Class: AbstractSelect2

Defined in: [src/ui/editors/select2.tsx:1208](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1208)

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

Defined in: [src/ui/editors/select2.tsx:1213](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1213)

Whether the results were touched, when the click that follows selects what is highlighted, see handleDropdownClick.

***

### autofocus

> `protected` **autofocus**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1216)

***

### container

> **container**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1217](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1217)

***

### containerEventName

> `protected` **containerEventName**: `string`

Defined in: [src/ui/editors/select2.tsx:1219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1219)

***

### containerId

> `protected` **containerId**: `string`

Defined in: [src/ui/editors/select2.tsx:1218](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1218)

***

### context

> `protected` **context**: `any`

Defined in: [src/ui/editors/select2.tsx:1220](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1220)

***

### dropdown

> **dropdown**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1221](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1221)

***

### elementTabIndex

> `protected` **elementTabIndex**: `string`

Defined in: [src/ui/editors/select2.tsx:1222](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1222)

***

### enabledInterface

> `protected` **enabledInterface**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1223)

***

### highlightNavigated

> `protected` **highlightNavigated**: `boolean`

Defined in: [src/ui/editors/select2.tsx:2214](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2214)

Whether the highlight was moved with the arrow keys since the dropdown was opened, see [tabSelects](#tabselects).

***

### id()

> `protected` **id**: (`item`) => `string`

Defined in: [src/ui/editors/select2.tsx:1224](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1224)

#### Parameters

##### item

`any`

#### Returns

`string`

***

### nextSearchTerm

> `protected` **nextSearchTerm**: `string`

Defined in: [src/ui/editors/select2.tsx:1225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1225)

***

### opts

> `protected` **opts**: [`Select2Options`](../interfaces/Select2Options.md)

Defined in: [src/ui/editors/select2.tsx:1226](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1226)

***

### propertyObserver

> `protected` **propertyObserver**: `MutationObserver`

Defined in: [src/ui/editors/select2.tsx:1227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1227)

***

### queryCount

> `protected` **queryCount**: `number`

Defined in: [src/ui/editors/select2.tsx:1228](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1228)

***

### results

> `protected` **results**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1229](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1229)

***

### resultsPage

> `protected` **resultsPage**: `number`

Defined in: [src/ui/editors/select2.tsx:1230](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1230)

***

### search

> **search**: `HTMLInputElement`

Defined in: [src/ui/editors/select2.tsx:1231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1231)

***

### select

> `protected` **select**: `HTMLSelectElement`

Defined in: [src/ui/editors/select2.tsx:1475](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1475)

***

### selection

> `protected` **selection**: `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1232](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1232)

***

### showSearchInput

> `protected` **showSearchInput**: `boolean`

Defined in: [src/ui/editors/select2.tsx:1233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1233)

## Methods

### blur()

> `protected` **blur**(): `void`

Defined in: [src/ui/editors/select2.tsx:2628](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2628)

#### Returns

`void`

***

### cancel()

> `protected` **cancel**(`e?`): `void`

Defined in: [src/ui/editors/select2.tsx:2624](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2624)

#### Parameters

##### e?

`Event`

#### Returns

`void`

***

### clearDropdownAlignmentPreference()

> `protected` **clearDropdownAlignmentPreference**(): `void`

Defined in: [src/ui/editors/select2.tsx:1966](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1966)

#### Returns

`void`

***

### clearSearch()

> `protected` **clearSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:2136](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2136)

#### Returns

`void`

***

### clearTouchMoved()

> `protected` **clearTouchMoved**(): `void`

Defined in: [src/ui/editors/select2.tsx:2293](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2293)

#### Returns

`void`

***

### close()

> **close**(): `void`

Defined in: [src/ui/editors/select2.tsx:2088](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2088)

#### Returns

`void`

***

### countSelectableResults()

> `protected` **countSelectableResults**(): `number`

Defined in: [src/ui/editors/select2.tsx:2297](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2297)

#### Returns

`number`

***

### createContainer()

> `abstract` `protected` **createContainer**(): `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:1269](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1269)

#### Returns

`HTMLElement`

***

### data()

> `abstract` **data**(`value?`, `triggerChange?`): `void` \| [`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

Defined in: [src/ui/editors/select2.tsx:1270](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1270)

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

Defined in: [src/ui/editors/select2.tsx:1405](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1405)

#### Returns

`void`

***

### disable()

> **disable**(): `void`

Defined in: [src/ui/editors/select2.tsx:1807](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1807)

#### Returns

`void`

***

### enable()

> **enable**(`enabled?`): `void`

Defined in: [src/ui/editors/select2.tsx:1798](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1798)

#### Parameters

##### enabled?

`boolean`

#### Returns

`void`

***

### enableInterface()

> `protected` **enableInterface**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1785](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1785)

#### Returns

`boolean`

***

### ensureHighlightVisible()

> `protected` **ensureHighlightVisible**(): `void`

Defined in: [src/ui/editors/select2.tsx:2162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2162)

#### Returns

`void`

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

***

### findHighlightableChoices()

> `protected` **findHighlightableChoices**(): `Element`[]

Defined in: [src/ui/editors/select2.tsx:2209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2209)

#### Returns

`Element`[]

***

### focus()

> `abstract` **focus**(): `void`

Defined in: [src/ui/editors/select2.tsx:1271](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1271)

#### Returns

`void`

***

### focusSearch()

> `protected` **focusSearch**(): `void`

Defined in: [src/ui/editors/select2.tsx:2640](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2640)

#### Returns

`void`

***

### getMaximumSelectionSize()

> `protected` **getMaximumSelectionSize**(): `any`

Defined in: [src/ui/editors/select2.tsx:2158](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2158)

#### Returns

`any`

***

### getPlaceholder()

> `protected` **getPlaceholder**(): `string`

Defined in: [src/ui/editors/select2.tsx:2661](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2661)

#### Returns

`string`

***

### getPlaceholderOption()

> `protected` **getPlaceholderOption**(): `HTMLOptionElement`

Defined in: [src/ui/editors/select2.tsx:2676](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2676)

#### Returns

`HTMLOptionElement`

***

### handleDropdownMouseUp()

> `protected` **handleDropdownMouseUp**(`e`): `void`

Defined in: [src/ui/editors/select2.tsx:1477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1477)

#### Parameters

##### e

`Event`

#### Returns

`void`

***

### handleEnter()

> `protected` **handleEnter**(): `void`

Defined in: [src/ui/editors/select2.tsx:1265](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1265)

Handles Enter while the dropdown is open, which selects the highlighted result, unless a select does otherwise, see
[MultiSelect2](MultiSelect2.md), whose checklist accepts its selection with it, and closes.

#### Returns

`void`

***

### handleSearchBlur()

> `protected` **handleSearchBlur**(): `void`

Defined in: [src/ui/editors/select2.tsx:2386](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2386)

#### Returns

`void`

***

### handleSearchFocus()

> `protected` **handleSearchFocus**(): `void`

Defined in: [src/ui/editors/select2.tsx:2382](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2382)

#### Returns

`void`

***

### handleSearchInput()

> `protected` **handleSearchInput**(): `void`

Defined in: [src/ui/editors/select2.tsx:2378](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2378)

#### Returns

`void`

***

### handleSpace()

> `protected` **handleSpace**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1257)

Handles Space while the dropdown is open, before it is typed in the search input, which it is when this returns
false, see [MultiSelect2](MultiSelect2.md), whose checklist ticks the item that selects all the results with it.

#### Returns

`boolean`

True when Space was handled.

***

### highlight()

> `protected` **highlight**(`index?`): `number`

Defined in: [src/ui/editors/select2.tsx:2257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2257)

#### Parameters

##### index?

`number`

#### Returns

`number`

***

### highlightUnderEvent()

> `protected` **highlightUnderEvent**(`event`): `void`

Defined in: [src/ui/editors/select2.tsx:2301](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2301)

#### Parameters

##### event

`Event`

#### Returns

`void`

***

### init()

> **init**(`opts`): `void`

Defined in: [src/ui/editors/select2.tsx:1279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1279)

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

`void`

***

### initContainer()

> `abstract` `protected` **initContainer**(): `void`

Defined in: [src/ui/editors/select2.tsx:1273](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1273)

#### Returns

`void`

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

***

### initSelection()

> `abstract` `protected` **initSelection**(): `void`

Defined in: [src/ui/editors/select2.tsx:1274](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1274)

#### Returns

`void`

***

### isFocused()

> `abstract` **isFocused**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1272](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1272)

#### Returns

`boolean`

***

### isInterfaceEnabled()

> `protected` **isInterfaceEnabled**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1781](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1781)

#### Returns

`boolean`

***

### isSelectAllItem()

> `protected` **isSelectAllItem**(`item`): `boolean`

Defined in: [src/ui/editors/select2.tsx:1239](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1239)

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

Defined in: [src/ui/editors/select2.tsx:2312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2312)

#### Returns

`void`

***

### monitorSource()

> `protected` **monitorSource**(): `void`

Defined in: [src/ui/editors/select2.tsx:1730](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1730)

Monitor the original element for changes and update select2 accordingly

#### Returns

`void`

***

### moveHighlight()

> `protected` **moveHighlight**(`delta`): `void`

Defined in: [src/ui/editors/select2.tsx:2242](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2242)

#### Parameters

##### delta

`number`

#### Returns

`void`

***

### onSelect()

> `abstract` `protected` **onSelect**(`item`, `options?`): `void`

Defined in: [src/ui/editors/select2.tsx:1275](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1275)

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

Defined in: [src/ui/editors/select2.tsx:1978](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1978)

Opens the dropdown

#### Returns

`boolean`

whether or not dropdown was opened. This method will return false if, for example,
the dropdown is already open, or if the 'open' event listener on the element called preventDefault().

***

### opened()

> **opened**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1820](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1820)

#### Returns

`boolean`

***

### opening()

> `protected` **opening**(): `void`

Defined in: [src/ui/editors/select2.tsx:2003](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2003)

#### Returns

`void`

***

### optionToData()

> **optionToData**(`element`): [`Select2Item`](../interfaces/Select2Item.md)

Defined in: [src/ui/editors/select2.tsx:1455](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1455)

#### Parameters

##### element

`HTMLOptGroupElement` | `HTMLOptionElement`

#### Returns

[`Select2Item`](../interfaces/Select2Item.md)

***

### positionDropdown()

> **positionDropdown**(): `void`

Defined in: [src/ui/editors/select2.tsx:1824](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1824)

#### Returns

`void`

***

### postprocessResults()

> `abstract` `protected` **postprocessResults**(`data`, `initial`, `noHighlightUpdate?`): `void`

Defined in: [src/ui/editors/select2.tsx:1276](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1276)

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

Defined in: [src/ui/editors/select2.tsx:1508](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1508)

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

[`Select2Options`](../interfaces/Select2Options.md)

***

### readonly()

> **readonly**(`enabled?`): `void`

Defined in: [src/ui/editors/select2.tsx:1811](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1811)

#### Parameters

##### enabled?

`boolean`

#### Returns

`void`

***

### removeHighlight()

> `protected` **removeHighlight**(): `void`

Defined in: [src/ui/editors/select2.tsx:2285](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2285)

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

***

### shouldOpen()

> `protected` **shouldOpen**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:1956](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1956)

#### Returns

`boolean`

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

***

### tokenize()

> `protected` **tokenize**(): `string`

Defined in: [src/ui/editors/select2.tsx:2374](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2374)

Default tokenizer function which does nothing

#### Returns

`string`

***

### touchMoved()

> `protected` **touchMoved**(): `void`

Defined in: [src/ui/editors/select2.tsx:2289](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L2289)

#### Returns

`void`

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

***

### triggerSelect()

> `protected` **triggerSelect**(`data`): `boolean`

Defined in: [src/ui/editors/select2.tsx:1753](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1753)

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`boolean`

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

***

### val()

> `abstract` **val**(`value?`): `string` \| `string`[]

Defined in: [src/ui/editors/select2.tsx:1277](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1277)

#### Parameters

##### value?

`string` | `string`[]

#### Returns

`string` \| `string`[]

***

### withSelectAllItem()

> `protected` **withSelectAllItem**(`results`, `more?`): [`Select2Item`](../interfaces/Select2Item.md)[]

Defined in: [src/ui/editors/select2.tsx:1248](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L1248)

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
