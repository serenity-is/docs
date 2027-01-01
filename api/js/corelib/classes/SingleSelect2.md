[@serenity-is/corelib](../README.md) / SingleSelect2

# Class: SingleSelect2

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

## Extends

- [`AbstractSelect2`](AbstractSelect2.md)

## Properties

### focusser

> `protected` **focusser**: `HTMLInputElement`

## Methods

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

### clear()

> `protected` **clear**(`triggerChange?`): `void`

#### Parameters

##### triggerChange?

`boolean`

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

> **createContainer**(): `HTMLElement`

#### Returns

`HTMLElement`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`createContainer`](AbstractSelect2.md#createcontainer)

***

### data()

> **data**(`value?`): `void` \| [`Select2Item`](../interfaces/Select2Item.md)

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

### focus()

> **focus**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`focus`](AbstractSelect2.md#focus)

***

### getPlaceholder()

> `protected` **getPlaceholder**(): `string`

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`getPlaceholder`](AbstractSelect2.md#getplaceholder)

***

### initContainer()

> **initContainer**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initContainer`](AbstractSelect2.md#initcontainer)

***

### initSelection()

> `protected` **initSelection**(): `void`

Sets selection based on source element's value

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`initSelection`](AbstractSelect2.md#initselection)

***

### isFocused()

> **isFocused**(): `boolean`

#### Returns

`boolean`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`isFocused`](AbstractSelect2.md#isfocused)

***

### isPlaceholderOptionSelected()

> `protected` **isPlaceholderOptionSelected**(): `boolean`

#### Returns

`boolean`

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

### opening()

> `protected` **opening**(): `void`

#### Returns

`void`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`opening`](AbstractSelect2.md#opening)

***

### postprocessResults()

> `protected` **postprocessResults**(`data`, `initial`, `noHighlightUpdate?`): `void`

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

#### Parameters

##### opts

[`Select2Options`](../interfaces/Select2Options.md)

#### Returns

[`Select2Options`](../interfaces/Select2Options.md)

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`prepareOpts`](AbstractSelect2.md#prepareopts)

***

### setPlaceholder()

> `protected` **setPlaceholder**(): `void`

#### Returns

`void`

***

### updateSelection()

> `protected` **updateSelection**(`data`): `void`

#### Parameters

##### data

[`Select2Item`](../interfaces/Select2Item.md)

#### Returns

`void`

***

### val()

> **val**(`val?`, `triggerChange?`): `string`

#### Parameters

##### val?

`string`

##### triggerChange?

`boolean`

#### Returns

`string`

#### Overrides

[`AbstractSelect2`](AbstractSelect2.md).[`val`](AbstractSelect2.md#val)

## Inherited Members

From [`AbstractSelect2`](AbstractSelect2.md): [`_touchEvent`](AbstractSelect2.md#_touchevent), [`autofocus`](AbstractSelect2.md#autofocus), [`blur`](AbstractSelect2.md#blur), [`clearDropdownAlignmentPreference`](AbstractSelect2.md#cleardropdownalignmentpreference), [`clearTouchMoved`](AbstractSelect2.md#cleartouchmoved), [`container`](AbstractSelect2.md#container), [`containerEventName`](AbstractSelect2.md#containereventname), [`containerId`](AbstractSelect2.md#containerid), [`context`](AbstractSelect2.md#context), [`countSelectableResults`](AbstractSelect2.md#countselectableresults), [`disable`](AbstractSelect2.md#disable), [`dropdown`](AbstractSelect2.md#dropdown), [`elementTabIndex`](AbstractSelect2.md#elementtabindex), [`enable`](AbstractSelect2.md#enable), [`enabledInterface`](AbstractSelect2.md#enabledinterface), [`ensureHighlightVisible`](AbstractSelect2.md#ensurehighlightvisible), [`externalSearch`](AbstractSelect2.md#externalsearch), [`findHighlightableChoices`](AbstractSelect2.md#findhighlightablechoices), [`focusSearch`](AbstractSelect2.md#focussearch), [`getMaximumSelectionSize`](AbstractSelect2.md#getmaximumselectionsize), [`getPlaceholderOption`](AbstractSelect2.md#getplaceholderoption), [`handleDropdownMouseUp`](AbstractSelect2.md#handledropdownmouseup), [`handleEnter`](AbstractSelect2.md#handleenter), [`handleSearchBlur`](AbstractSelect2.md#handlesearchblur), [`handleSearchFocus`](AbstractSelect2.md#handlesearchfocus), [`handleSearchInput`](AbstractSelect2.md#handlesearchinput), [`handleSpace`](AbstractSelect2.md#handlespace), [`highlight`](AbstractSelect2.md#highlight), [`highlightNavigated`](AbstractSelect2.md#highlightnavigated), [`highlightUnderEvent`](AbstractSelect2.md#highlightunderevent), [`id`](AbstractSelect2.md#id), [`init`](AbstractSelect2.md#init), [`initContainerWidth`](AbstractSelect2.md#initcontainerwidth), [`isInterfaceEnabled`](AbstractSelect2.md#isinterfaceenabled), [`isSelectAllItem`](AbstractSelect2.md#isselectallitem), [`loadMoreIfNeeded`](AbstractSelect2.md#loadmoreifneeded), [`monitorSource`](AbstractSelect2.md#monitorsource), [`moveHighlight`](AbstractSelect2.md#movehighlight), [`nextSearchTerm`](AbstractSelect2.md#nextsearchterm), [`open`](AbstractSelect2.md#open), [`opened`](AbstractSelect2.md#opened), [`optionToData`](AbstractSelect2.md#optiontodata), [`opts`](AbstractSelect2.md#opts), [`positionDropdown`](AbstractSelect2.md#positiondropdown), [`propertyObserver`](AbstractSelect2.md#propertyobserver), [`queryCount`](AbstractSelect2.md#querycount), [`readonly`](AbstractSelect2.md#readonly), [`removeHighlight`](AbstractSelect2.md#removehighlight), [`results`](AbstractSelect2.md#results), [`resultsPage`](AbstractSelect2.md#resultspage), [`search`](AbstractSelect2.md#search), [`select`](AbstractSelect2.md#select), [`selectHighlighted`](AbstractSelect2.md#selecthighlighted), [`selection`](AbstractSelect2.md#selection), [`shouldOpen`](AbstractSelect2.md#shouldopen), [`showSearch`](AbstractSelect2.md#showsearch), [`showSearchInput`](AbstractSelect2.md#showsearchinput), [`tabOut`](AbstractSelect2.md#tabout), [`tabSelects`](AbstractSelect2.md#tabselects), [`tokenize`](AbstractSelect2.md#tokenize), [`touchMoved`](AbstractSelect2.md#touchmoved), [`triggerChange`](AbstractSelect2.md#triggerchange), [`triggerSelect`](AbstractSelect2.md#triggerselect), [`updateResults`](AbstractSelect2.md#updateresults), [`withSelectAllItem`](AbstractSelect2.md#withselectallitem)
