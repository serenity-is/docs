[@serenity-is/corelib](../README.md) / CheckTreeEditor

# Class: CheckTreeEditor\<TItem, P\>

Defined in: [src/ui/editors/checktreeeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx)

A grid-based editor that renders a hierarchical tree of checkboxes.

## Extends

- [`DataGrid`](DataGrid.md)\<`TItem`, `P`\>

## Extended by

- [`CheckLookupEditor`](CheckLookupEditor.md)

## Implements

- [`IGetEditValue`](IGetEditValue.md)
- [`ISetEditValue`](ISetEditValue.md)
- [`IReadOnly`](IReadOnly.md)

## Type Parameters

### TItem

`TItem` *extends* [`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>

The tree item type.

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new CheckTreeEditor**\<`TItem`, `P`\>(`props`): `CheckTreeEditor`\<`TItem`, `P`\>

Creates a check tree editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`CheckTreeEditor`\<`TItem`, `P`\>

#### Overrides

[`DataGrid`](DataGrid.md).[`constructor`](DataGrid.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IGetEditValue`](IGetEditValue.md).[`[Symbol.typeInfo]`](IGetEditValue.md#symboltypeinfo)

#### Overrides

[`DataGrid`](DataGrid.md).[`[Symbol.typeInfo]`](DataGrid.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `string`[]

Returns the selected item ids.

##### Returns

`string`[]

Array of selected ids.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the selected item ids.

##### Parameters

###### v

`string`[]

Array of ids to select.

## Methods

### allDescendantsSelected()

> `protected` **allDescendantsSelected**(`item`): `boolean`

Whether all descendants of an item are selected.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`boolean`

True when all descendants are selected.

***

### allItemsSelected()

> `protected` **allItemsSelected**(): `boolean`

Whether all items are selected.

#### Returns

`boolean`

True when all items are selected.

***

### anyDescendantsSelected()

> `protected` **anyDescendantsSelected**(`item`): `boolean`

Whether any descendant of an item is selected.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`boolean`

True when any descendant is selected.

***

### createColumns()

> `protected` **createColumns**(): `Column`[]

Creates the grid columns for the tree.

#### Returns

`Column`[]

The columns.

#### Overrides

[`DataGrid`](DataGrid.md).[`createColumns`](DataGrid.md#createcolumns)

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes an editor that defers its initialization (see Widget.isDeferredInit): the grid, and then what the
constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`DataGrid`](DataGrid.md).[`deferredInit`](DataGrid.md#deferredinit)

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

#### Overrides

[`DataGrid`](DataGrid.md).[`get_readOnly`](DataGrid.md#get_readonly)

***

### getButtons()

> `protected` **getButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the toolbar buttons for the editor.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Overrides

[`DataGrid`](DataGrid.md).[`getButtons`](DataGrid.md#getbuttons)

***

### getDelimited()

> `protected` **getDelimited**(): `boolean`

Returns whether the value is delimited.

#### Returns

`boolean`

True when delimited.

***

### getDescendantsSelected()

> `protected` **getDescendantsSelected**(`item`): `boolean`

Whether all descendants of an item are selected.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`boolean`

True when all descendants are selected.

***

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Gets the edit value into a target object.

#### Parameters

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

##### target

`any`

The target object.

#### Returns

`void`

#### Implementation of

[`IGetEditValue`](IGetEditValue.md).[`getEditValue`](IGetEditValue.md#geteditvalue)

***

### getIdProperty()

> `protected` **getIdProperty**(): `string`

Returns the id property name.

#### Returns

`string`

"id".

#### Overrides

[`DataGrid`](DataGrid.md).[`getIdProperty`](DataGrid.md#getidproperty)

***

### getInitialCollapse()

> `protected` **getInitialCollapse**(): `boolean`

Returns the initial collapse state for tree rows.

#### Returns

`boolean`

True when collapsed.

***

### getItemText()

> `protected` **getItemText**(`ctx`): `FormatterResult`

Returns the display text for an item.

#### Parameters

##### ctx

`FormatterContext`

The formatter context.

#### Returns

`FormatterResult`

The item text.

***

### getSelectAllText()

> `protected` **getSelectAllText**(): `string`

Returns the text for the select-all button.

#### Returns

`string`

The select-all text.

***

### getSlickOptions()

> `protected` **getSlickOptions**(): `GridOptions`

Returns the grid options for the editor.

#### Returns

`GridOptions`

Grid options.

#### Overrides

[`DataGrid`](DataGrid.md).[`getSlickOptions`](DataGrid.md#getslickoptions)

***

### getTreeItems()

> `protected` **getTreeItems**(): `TItem`[]

Returns the tree items to display.

#### Returns

`TItem`[]

The tree items.

***

### initSleekGrid()

> `protected` **initSleekGrid**(): `void`

Initializes the grid with tree-specific styling.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`initSleekGrid`](DataGrid.md#initsleekgrid)

***

### isThreeStateHierarchy()

> `protected` **isThreeStateHierarchy**(): `boolean`

Whether the tree uses a three-state hierarchy.

#### Returns

`boolean`

True when three-state.

***

### itemSelectedChanged()

> `protected` **itemSelectedChanged**(`item`): `void`

Hook invoked when an item's selection changes.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`void`

***

### matchesSearch()

> `protected` **matchesSearch**(`item`): `boolean`

Whether an item has the text that is searched, so that Select All selects it.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`boolean`

***

### moveSelectedUp()

> `protected` **moveSelectedUp**(): `boolean`

Whether selected items should be moved to the top.

#### Returns

`boolean`

True when moving selected items up.

***

### onClick()

> `protected` **onClick**(`e`, `row`, `cell`): `void`

Handles cell clicks, toggling checkboxes and tree expansion.

#### Parameters

##### e

`Event`

Click event.

##### row

`number`

Row index.

##### cell

`number`

Cell index.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`onClick`](DataGrid.md#onclick)

***

### onViewFilter()

> `protected` **onViewFilter**(`item`): `boolean`

Filters view items for the tree hierarchy.

#### Parameters

##### item

`TItem`

The item to filter.

#### Returns

`boolean`

True when the item matches.

#### Overrides

[`DataGrid`](DataGrid.md).[`onViewFilter`](DataGrid.md#onviewfilter)

***

### onViewProcessData()

> `protected` **onViewProcessData**(`response`): [`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

Processes the list response, setting tree indents.

#### Parameters

##### response

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The list response.

#### Returns

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The processed response.

#### Overrides

[`DataGrid`](DataGrid.md).[`onViewProcessData`](DataGrid.md#onviewprocessdata)

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`set_readOnly`](IReadOnly.md#set_readonly)

#### Overrides

[`DataGrid`](DataGrid.md).[`set_readOnly`](DataGrid.md#set_readonly)

***

### setAllSubTreeSelected()

> `protected` **setAllSubTreeSelected**(`item`, `selected`): `boolean`

Sets the selection state of all descendants of an item.

#### Parameters

##### item

`TItem`

The item.

##### selected

`boolean`

The selection state.

#### Returns

`boolean`

True when any item changed.

***

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

Sets the edit value from a source object.

#### Parameters

##### source

`any`

The source object.

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

#### Returns

`void`

#### Implementation of

[`ISetEditValue`](ISetEditValue.md).[`setEditValue`](ISetEditValue.md#seteditvalue)

***

### sortItems()

> `protected` **sortItems**(): `void`

Sorts items, moving selected items to the top.

#### Returns

`void`

***

### updateFlags()

> `protected` **updateFlags**(): `void`

Updates the selection flags for all items.

#### Returns

`void`

***

### updateItems()

> `protected` **updateItems**(): `void`

Loads the tree items into the view.

#### Returns

`void`

***

### updateSelectAll()

> `protected` **updateSelectAll**(): `void`

Updates the select-all button state.

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLDivElement`

Creates the default div element for the check tree editor.

#### Returns

`HTMLDivElement`

The div element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`DataGrid`](DataGrid.md): [`addBooleanFilter`](DataGrid.md#addbooleanfilter), [`addDateRangeFilter`](DataGrid.md#adddaterangefilter), [`addDateTimeRangeFilter`](DataGrid.md#adddatetimerangefilter), [`addFilterSeparator`](DataGrid.md#addfilterseparator), [`addQuickFilter`](DataGrid.md#addquickfilter), [`afterInit`](DataGrid.md#afterinit), [`allColumns`](DataGrid.md#allcolumns), [`autoRegisteringPlugin`](DataGrid.md#autoregisteringplugin), [`bindToSlickEvents`](DataGrid.md#bindtoslickevents), [`bindToViewEvents`](DataGrid.md#bindtoviewevents), [`booleanQuickFilter`](DataGrid.md#booleanquickfilter), [`canFilterColumn`](DataGrid.md#canfiltercolumn), [`columns`](DataGrid.md#columns), [`createFilterBar`](DataGrid.md#createfilterbar), [`createIncludeDeletedButton`](DataGrid.md#createincludedeletedbutton), [`createPager`](DataGrid.md#createpager), [`createQuickFilters`](DataGrid.md#createquickfilters), [`createQuickSearchInput`](DataGrid.md#createquicksearchinput), [`createSleekColumns`](DataGrid.md#createsleekcolumns), [`createSlickContainer`](DataGrid.md#createslickcontainer), [`createSlickGrid`](DataGrid.md#createslickgrid), [`createToolbar`](DataGrid.md#createtoolbar), [`createToolbarExtensions`](DataGrid.md#createtoolbarextensions), [`createView`](DataGrid.md#createview), [`dateRangeQuickFilter`](DataGrid.md#daterangequickfilter), [`dateTimeRangeQuickFilter`](DataGrid.md#datetimerangequickfilter), [`destroy`](DataGrid.md#destroy), [`determineText`](DataGrid.md#determinetext), [`editItem`](DataGrid.md#edititem), [`editItemOfType`](DataGrid.md#edititemoftype), [`EditLink`](DataGrid.md#editlink), [`enableAdvancedFiltering`](DataGrid.md#enableadvancedfiltering), [`ensureQuickFilterBar`](DataGrid.md#ensurequickfilterbar), [`filterBar`](DataGrid.md#filterbar), [`filterStoreChanged`](DataGrid.md#filterstorechanged), [`findQuickFilter`](DataGrid.md#findquickfilter), [`getAddButtonCaption`](DataGrid.md#getaddbuttoncaption), [`getAdjacentRecordId`](DataGrid.md#getadjacentrecordid), ~~[`getColumns`](DataGrid.md#getcolumns)~~, [`getColumnsKey`](DataGrid.md#getcolumnskey), [`getColumnsRevision`](DataGrid.md#getcolumnsrevision), [`getColumnWidthDelta`](DataGrid.md#getcolumnwidthdelta), [`getColumnWidthScale`](DataGrid.md#getcolumnwidthscale), [`getCurrentSettings`](DataGrid.md#getcurrentsettings), [`getDefaultSortBy`](DataGrid.md#getdefaultsortby), [`getEditLinks`](DataGrid.md#geteditlinks), [`getElement`](DataGrid.md#getelement), [`getFilterStore`](DataGrid.md#getfilterstore), [`getGrid`](DataGrid.md#getgrid), [`getGridCanLoad`](DataGrid.md#getgridcanload), [`getIncludeColumns`](DataGrid.md#getincludecolumns), [`getIncludeDeletedToggle`](DataGrid.md#getincludedeletedtoggle), [`getInitialGridStyle`](DataGrid.md#getinitialgridstyle), [`getInitialTitle`](DataGrid.md#getinitialtitle), [`getIsActiveProperty`](DataGrid.md#getisactiveproperty), [`getIsDeletedProperty`](DataGrid.md#getisdeletedproperty), [`getItemCssClass`](DataGrid.md#getitemcssclass), [`getItemMetadata`](DataGrid.md#getitemmetadata), [`getItems`](DataGrid.md#getitems), [`getItemType`](DataGrid.md#getitemtype), [`getLocalTextDbPrefix`](DataGrid.md#getlocaltextdbprefix), [`getLocalTextPrefix`](DataGrid.md#getlocaltextprefix), [`getPagerOptions`](DataGrid.md#getpageroptions), [`getPersistedSettings`](DataGrid.md#getpersistedsettings), [`getPersistenceKey`](DataGrid.md#getpersistencekey), [`getPersistenceStorage`](DataGrid.md#getpersistencestorage), [`getPrimaryEditLinkColumn`](DataGrid.md#getprimaryeditlinkcolumn), [`getPropertyItems`](DataGrid.md#getpropertyitems), [`getPropertyItemsData`](DataGrid.md#getpropertyitemsdata), [`getPropertyItemsDataAsync`](DataGrid.md#getpropertyitemsdataasync), [`getQuickFilters`](DataGrid.md#getquickfilters), [`getQuickSearchFields`](DataGrid.md#getquicksearchfields), [`getRecordNavigationSource`](DataGrid.md#getrecordnavigationsource), [`getRecordPosition`](DataGrid.md#getrecordposition), [`getRecordViews`](DataGrid.md#getrecordviews), [`getRowDefinition`](DataGrid.md#getrowdefinition), [`getTitle`](DataGrid.md#gettitle), [`getView`](DataGrid.md#getview), [`getViewOptions`](DataGrid.md#getviewoptions), [`gridPersistenceFlags`](DataGrid.md#gridpersistenceflags), [`handleGridClick`](DataGrid.md#handlegridclick), [`handleGridColumnsReordered`](DataGrid.md#handlegridcolumnsreordered), [`handleGridColumnsResized`](DataGrid.md#handlegridcolumnsresized), [`handleGridKeyDown`](DataGrid.md#handlegridkeydown), [`handleGridSort`](DataGrid.md#handlegridsort), [`handleViewFilter`](DataGrid.md#handleviewfilter), [`handleViewProcessData`](DataGrid.md#handleviewprocessdata), [`handleViewSubmit`](DataGrid.md#handleviewsubmit), [`hideRefreshWithPager`](DataGrid.md#hiderefreshwithpager), [`initializeFilterBar`](DataGrid.md#initializefilterbar), [`initialPopulate`](DataGrid.md#initialpopulate), [`initialSettings`](DataGrid.md#initialsettings), [`initRowSelector`](DataGrid.md#initrowselector), [`internalRefresh`](DataGrid.md#internalrefresh), [`invokeSubmitHandlers`](DataGrid.md#invokesubmithandlers), [`isQuietEditLinkColumn`](DataGrid.md#isquieteditlinkcolumn), [`itemAt`](DataGrid.md#itemat), [`itemId`](DataGrid.md#itemid), [`itemLink`](DataGrid.md#itemlink), [`layout`](DataGrid.md#layout), [`markupReady`](DataGrid.md#markupready), [`matchesFilters`](DataGrid.md#matchesfilters), [`onAfterInit`](DataGrid.md#onafterinit), [`onCanSubmit`](DataGrid.md#oncansubmit), [`onDataChanged`](DataGrid.md#ondatachanged), [`onFiltering`](DataGrid.md#onfiltering), [`onKeyDown`](DataGrid.md#onkeydown), [`onPersistence`](DataGrid.md#onpersistence), [`onProcessData`](DataGrid.md#onprocessdata), [`onSetViewParams`](DataGrid.md#onsetviewparams), [`onSubmitting`](DataGrid.md#onsubmitting), [`onViewSubmit`](DataGrid.md#onviewsubmit), [`openDialogsAsPanel`](DataGrid.md#opendialogsaspanel), [`persistenceLock`](DataGrid.md#persistencelock), [`persistenceUnlock`](DataGrid.md#persistenceunlock), [`persistSettings`](DataGrid.md#persistsettings), [`placeTitle`](DataGrid.md#placetitle), [`populateLock`](DataGrid.md#populatelock), [`populateUnlock`](DataGrid.md#populateunlock), [`populateWhenVisible`](DataGrid.md#populatewhenvisible), [`postProcessColumns`](DataGrid.md#postprocesscolumns), [`prepareSubmit`](DataGrid.md#preparesubmit), [`propertyItemsData`](DataGrid.md#propertyitemsdata), [`propertyItemsReady`](DataGrid.md#propertyitemsready), [`propertyItemsToColumns`](DataGrid.md#propertyitemstocolumns), [`quickFilterChange`](DataGrid.md#quickfilterchange), [`quickFiltersBar`](DataGrid.md#quickfiltersbar), [`quickFiltersDiv`](DataGrid.md#quickfiltersdiv), [`readOnly`](DataGrid.md#readonly), [`refresh`](DataGrid.md#refresh), [`refreshIfNeeded`](DataGrid.md#refreshifneeded), [`resetSettings`](DataGrid.md#resetsettings), [`resizeCanvas`](DataGrid.md#resizecanvas), [`restoreSettings`](DataGrid.md#restoresettings), [`restoreSettingsFrom`](DataGrid.md#restoresettingsfrom), [`restoringSettings`](DataGrid.md#restoringsettings), [`rowCount`](DataGrid.md#rowcount), [`rowSelector`](DataGrid.md#rowselector), [`setCriteriaParameter`](DataGrid.md#setcriteriaparameter), [`setEquality`](DataGrid.md#setequality), [`setGridStyle`](DataGrid.md#setgridstyle), [`setIncludeColumnsParameter`](DataGrid.md#setincludecolumnsparameter), [`setInitialSortOrder`](DataGrid.md#setinitialsortorder), [`setItems`](DataGrid.md#setitems), [`setSubtitle`](DataGrid.md#setsubtitle), [`setTitle`](DataGrid.md#settitle), [`setViewParams`](DataGrid.md#setviewparams), [`sleekGrid`](DataGrid.md#sleekgrid), [`slickContainer`](DataGrid.md#slickcontainer), ~~[`slickGrid`](DataGrid.md#slickgrid)~~, [`subDialogDataChange`](DataGrid.md#subdialogdatachange), [`subscribeRecordsChanged`](DataGrid.md#subscriberecordschanged), [`titleDiv`](DataGrid.md#titlediv), [`toolbar`](DataGrid.md#toolbar), [`tryFindQuickFilter`](DataGrid.md#tryfindquickfilter), [`updateInterface`](DataGrid.md#updateinterface), ~~[`useAsync`](DataGrid.md#useasync)~~, [`useLayoutTimer`](DataGrid.md#uselayouttimer), [`useNarrowAutoHeight`](DataGrid.md#usenarrowautoheight), [`usePager`](DataGrid.md#usepager), [`view`](DataGrid.md#view), [`viewDataChanged`](DataGrid.md#viewdatachanged), [`wrapFormatterWithEditLink`](DataGrid.md#wrapformatterwitheditlink), [`defaultColumnWidthDelta`](DataGrid.md#defaultcolumnwidthdelta), [`defaultColumnWidthScale`](DataGrid.md#defaultcolumnwidthscale), [`defaultOptions`](DataGrid.md#defaultoptions), ~~[`defaultPersistanceStorage`](DataGrid.md#defaultpersistancestorage)~~, [`defaultPersistenceStorage`](DataGrid.md#defaultpersistencestorage), [`defaultRowHeight`](DataGrid.md#defaultrowheight), [`onAfterInit`](DataGrid.md#onafterinit-1), [`propertyItemToQuickFilter`](DataGrid.md#propertyitemtoquickfilter)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
