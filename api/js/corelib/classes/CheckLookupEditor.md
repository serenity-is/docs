[@serenity-is/corelib](../README.md) / CheckLookupEditor

# Class: CheckLookupEditor\<TItem, P\>

Defined in: [src/ui/editors/checktreeeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx)

A [CheckTreeEditor](CheckTreeEditor.md) that populates its tree from a lookup, with optional cascading, filtering and search.

## Extends

- [`CheckTreeEditor`](CheckTreeEditor.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>, `P`\>

## Type Parameters

### TItem

`TItem` *extends* [`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\> = `any`

The lookup item type.

### P

`P` *extends* [`CheckLookupEditorOptions`](../interfaces/CheckLookupEditorOptions.md) = [`CheckLookupEditorOptions`](../interfaces/CheckLookupEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new CheckLookupEditor**\<`TItem`, `P`\>(`props`): `CheckLookupEditor`\<`TItem`, `P`\>

Creates a check lookup editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`CheckLookupEditor`\<`TItem`, `P`\>

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`constructor`](CheckTreeEditor.md#constructor)

## Properties

### cascadeLink

> `protected` **cascadeLink**: [`CascadedWidgetLink`](CascadedWidgetLink.md)\<[`Widget`](Widget.md)\<`any`\>\>

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`[Symbol.typeInfo]`](CheckTreeEditor.md#symboltypeinfo)

## Accessors

### cascadeField

#### Get Signature

> **get** **cascadeField**(): `string`

Returns the field name used for cascading.

##### Returns

`string`

The cascade field.

#### Set Signature

> **set** **cascadeField**(`value`): `void`

Sets the field name used for cascading.

##### Parameters

###### value

`string`

The cascade field name.

***

### cascadeFrom

#### Get Signature

> **get** **cascadeFrom**(): `string`

Returns the id of the parent editor to cascade from.

##### Returns

`string`

The cascade source id.

#### Set Signature

> **set** **cascadeFrom**(`value`): `void`

Sets the cascade source.

##### Parameters

###### value

`string`

Id of the parent editor to cascade from.

***

### cascadeValue

#### Get Signature

> **get** **cascadeValue**(): `any`

Returns the current cascade filter value.

##### Returns

`any`

The cascade value.

#### Set Signature

> **set** **cascadeValue**(`value`): `void`

Sets the cascade filter value.

##### Parameters

###### value

`any`

The cascade value to set.

***

### filterField

#### Get Signature

> **get** **filterField**(): `string`

Returns the field name used for filtering.

##### Returns

`string`

The filter field.

#### Set Signature

> **set** **filterField**(`value`): `void`

Sets the field name used for filtering.

##### Parameters

###### value

`string`

The filter field name.

***

### filterValue

#### Get Signature

> **get** **filterValue**(): `any`

Returns the current filter value.

##### Returns

`any`

The filter value.

#### Set Signature

> **set** **filterValue**(`value`): `void`

Sets the filter value.

##### Parameters

###### value

`any`

The filter value to set.

## Methods

### cascadeItems()

> `protected` **cascadeItems**(`items`): `TItem`[]

#### Parameters

##### items

`TItem`[]

#### Returns

`TItem`[]

***

### createToolbarExtensions()

> `protected` **createToolbarExtensions**(): `void`

Hook for subclasses to add extra toolbar buttons or controls.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`createToolbarExtensions`](DataGrid.md#createtoolbarextensions)

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes an editor that defers its initialization (see Widget.isDeferredInit), e.g. as the form of a dialog that
defers its own asks for it: the grid, and then, with its lookup loaded asynchronously, what the constructor does
for the others, so that it doesn't block.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`deferredInit`](CheckTreeEditor.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Cleans up lookup change handlers, unbinds the cascade link and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`destroy`](DataGrid.md#destroy)

***

### filterItems()

> `protected` **filterItems**(`items`): `TItem`[]

#### Parameters

##### items

`TItem`[]

#### Returns

`TItem`[]

***

### get\_cascadeField()

> `protected` **get\_cascadeField**(): `string`

#### Returns

`string`

***

### get\_cascadeFrom()

> `protected` **get\_cascadeFrom**(): `string`

#### Returns

`string`

***

### get\_cascadeValue()

> `protected` **get\_cascadeValue**(): `any`

#### Returns

`any`

***

### get\_filterField()

> `protected` **get\_filterField**(): `string`

#### Returns

`string`

***

### get\_filterValue()

> `protected` **get\_filterValue**(): `any`

#### Returns

`any`

***

### getButtons()

> `protected` **getButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the toolbar buttons for the editor.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`getButtons`](CheckTreeEditor.md#getbuttons)

***

### getCascadeFromValue()

> `protected` **getCascadeFromValue**(`parent`): `any`

#### Parameters

##### parent

[`Widget`](Widget.md)\<`any`\>

#### Returns

`any`

***

### getLookupItems()

> `protected` **getLookupItems**(`lookup`): `TItem`[]

#### Parameters

##### lookup

[`Lookup`](Lookup.md)\<`TItem`\>

#### Returns

`TItem`[]

***

### getLookupKey()

> `protected` **getLookupKey**(): `string`

#### Returns

`string`

***

### getSelectAllText()

> `protected` **getSelectAllText**(): `string`

Returns the text for the select-all button.

#### Returns

`string`

The select-all text.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`getSelectAllText`](CheckTreeEditor.md#getselectalltext)

***

### getTreeItems()

> `protected` **getTreeItems**(): \{ `id`: `any`; `text`: `any`; `source`: `TItem`; \}[]

Returns the tree items to display.

#### Returns

\{ `id`: `any`; `text`: `any`; `source`: `TItem`; \}[]

The tree items.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`getTreeItems`](CheckTreeEditor.md#gettreeitems)

***

### matchesSearch()

> `protected` **matchesSearch**(`item`): `boolean`

Whether an item has the text that is searched, so that Select All selects it.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>

The item.

#### Returns

`boolean`

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`matchesSearch`](CheckTreeEditor.md#matchessearch)

***

### moveSelectedUp()

> `protected` **moveSelectedUp**(): `boolean`

Whether selected items should be moved to the top.

#### Returns

`boolean`

True when moving selected items up.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`moveSelectedUp`](CheckTreeEditor.md#moveselectedup)

***

### onViewFilter()

> `protected` **onViewFilter**(`item`): `boolean`

Filters view items for the tree hierarchy.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>

The item to filter.

#### Returns

`boolean`

True when the item matches.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`onViewFilter`](CheckTreeEditor.md#onviewfilter)

***

### set\_cascadeField()

> `protected` **set\_cascadeField**(`value`): `void`

Sets the field name used for cascading.

#### Parameters

##### value

`string`

The cascade field name.

#### Returns

`void`

***

### set\_cascadeFrom()

> `protected` **set\_cascadeFrom**(`value`): `void`

Sets the cascade source.

#### Parameters

##### value

`string`

Id of the parent editor to cascade from.

#### Returns

`void`

***

### set\_cascadeValue()

> `protected` **set\_cascadeValue**(`value`): `void`

Sets the cascade filter value and refreshes items.

#### Parameters

##### value

`any`

The cascade value to set.

#### Returns

`void`

***

### set\_filterField()

> `protected` **set\_filterField**(`value`): `void`

Sets the field name used for filtering.

#### Parameters

##### value

`string`

The filter field name.

#### Returns

`void`

***

### set\_filterValue()

> `protected` **set\_filterValue**(`value`): `void`

Sets the filter value and refreshes items.

#### Parameters

##### value

`any`

The filter value to set.

#### Returns

`void`

***

### setCascadeFrom()

> `protected` **setCascadeFrom**(`value`): `void`

#### Parameters

##### value

`string`

#### Returns

`void`

***

### updateItems()

> `protected` **updateItems**(): `void`

Loads the tree items into the view.

#### Returns

`void`

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`updateItems`](CheckTreeEditor.md#updateitems)

## Inherited Members

From [`CheckTreeEditor`](CheckTreeEditor.md): [`allDescendantsSelected`](CheckTreeEditor.md#alldescendantsselected), [`allItemsSelected`](CheckTreeEditor.md#allitemsselected), [`anyDescendantsSelected`](CheckTreeEditor.md#anydescendantsselected), [`createColumns`](CheckTreeEditor.md#createcolumns), [`get_readOnly`](CheckTreeEditor.md#get_readonly), [`getDelimited`](CheckTreeEditor.md#getdelimited), [`getDescendantsSelected`](CheckTreeEditor.md#getdescendantsselected), [`getEditValue`](CheckTreeEditor.md#geteditvalue), [`getIdProperty`](CheckTreeEditor.md#getidproperty), [`getInitialCollapse`](CheckTreeEditor.md#getinitialcollapse), [`getItemText`](CheckTreeEditor.md#getitemtext), [`getSlickOptions`](CheckTreeEditor.md#getslickoptions), [`initSleekGrid`](CheckTreeEditor.md#initsleekgrid), [`isThreeStateHierarchy`](CheckTreeEditor.md#isthreestatehierarchy), [`itemSelectedChanged`](CheckTreeEditor.md#itemselectedchanged), [`onClick`](CheckTreeEditor.md#onclick), [`onViewProcessData`](CheckTreeEditor.md#onviewprocessdata), [`set_readOnly`](CheckTreeEditor.md#set_readonly), [`setAllSubTreeSelected`](CheckTreeEditor.md#setallsubtreeselected), [`setEditValue`](CheckTreeEditor.md#seteditvalue), [`sortItems`](CheckTreeEditor.md#sortitems), [`updateFlags`](CheckTreeEditor.md#updateflags), [`updateSelectAll`](CheckTreeEditor.md#updateselectall), [`value`](CheckTreeEditor.md#value), [`createDefaultElement`](CheckTreeEditor.md#createdefaultelement)

From [`DataGrid`](DataGrid.md): [`addBooleanFilter`](DataGrid.md#addbooleanfilter), [`addDateRangeFilter`](DataGrid.md#adddaterangefilter), [`addDateTimeRangeFilter`](DataGrid.md#adddatetimerangefilter), [`addFilterSeparator`](DataGrid.md#addfilterseparator), [`addQuickFilter`](DataGrid.md#addquickfilter), [`afterInit`](DataGrid.md#afterinit), [`allColumns`](DataGrid.md#allcolumns), [`autoRegisteringPlugin`](DataGrid.md#autoregisteringplugin), [`bindToSlickEvents`](DataGrid.md#bindtoslickevents), [`bindToViewEvents`](DataGrid.md#bindtoviewevents), [`booleanQuickFilter`](DataGrid.md#booleanquickfilter), [`canFilterColumn`](DataGrid.md#canfiltercolumn), [`columns`](DataGrid.md#columns), [`createFilterBar`](DataGrid.md#createfilterbar), [`createIncludeDeletedButton`](DataGrid.md#createincludedeletedbutton), [`createPager`](DataGrid.md#createpager), [`createQuickFilters`](DataGrid.md#createquickfilters), [`createQuickSearchInput`](DataGrid.md#createquicksearchinput), [`createSleekColumns`](DataGrid.md#createsleekcolumns), [`createSlickContainer`](DataGrid.md#createslickcontainer), [`createSlickGrid`](DataGrid.md#createslickgrid), [`createToolbar`](DataGrid.md#createtoolbar), [`createView`](DataGrid.md#createview), [`dateRangeQuickFilter`](DataGrid.md#daterangequickfilter), [`dateTimeRangeQuickFilter`](DataGrid.md#datetimerangequickfilter), [`determineText`](DataGrid.md#determinetext), [`editItem`](DataGrid.md#edititem), [`editItemOfType`](DataGrid.md#edititemoftype), [`EditLink`](DataGrid.md#editlink), [`enableAdvancedFiltering`](DataGrid.md#enableadvancedfiltering), [`ensureQuickFilterBar`](DataGrid.md#ensurequickfilterbar), [`filterBar`](DataGrid.md#filterbar), [`filterStoreChanged`](DataGrid.md#filterstorechanged), [`findQuickFilter`](DataGrid.md#findquickfilter), [`getAddButtonCaption`](DataGrid.md#getaddbuttoncaption), [`getAdjacentRecordId`](DataGrid.md#getadjacentrecordid), ~~[`getColumns`](DataGrid.md#getcolumns)~~, [`getColumnsKey`](DataGrid.md#getcolumnskey), [`getColumnsRevision`](DataGrid.md#getcolumnsrevision), [`getColumnWidthDelta`](DataGrid.md#getcolumnwidthdelta), [`getColumnWidthScale`](DataGrid.md#getcolumnwidthscale), [`getCurrentSettings`](DataGrid.md#getcurrentsettings), [`getDefaultSortBy`](DataGrid.md#getdefaultsortby), [`getEditLinks`](DataGrid.md#geteditlinks), [`getElement`](DataGrid.md#getelement), [`getFilterStore`](DataGrid.md#getfilterstore), [`getGrid`](DataGrid.md#getgrid), [`getGridCanLoad`](DataGrid.md#getgridcanload), [`getIncludeColumns`](DataGrid.md#getincludecolumns), [`getIncludeDeletedToggle`](DataGrid.md#getincludedeletedtoggle), [`getInitialGridStyle`](DataGrid.md#getinitialgridstyle), [`getInitialTitle`](DataGrid.md#getinitialtitle), [`getIsActiveProperty`](DataGrid.md#getisactiveproperty), [`getIsDeletedProperty`](DataGrid.md#getisdeletedproperty), [`getItemCssClass`](DataGrid.md#getitemcssclass), [`getItemMetadata`](DataGrid.md#getitemmetadata), [`getItems`](DataGrid.md#getitems), [`getItemType`](DataGrid.md#getitemtype), [`getLocalTextDbPrefix`](DataGrid.md#getlocaltextdbprefix), [`getLocalTextPrefix`](DataGrid.md#getlocaltextprefix), [`getPagerOptions`](DataGrid.md#getpageroptions), [`getPersistedSettings`](DataGrid.md#getpersistedsettings), [`getPersistenceKey`](DataGrid.md#getpersistencekey), [`getPersistenceStorage`](DataGrid.md#getpersistencestorage), [`getPrimaryEditLinkColumn`](DataGrid.md#getprimaryeditlinkcolumn), [`getPropertyItems`](DataGrid.md#getpropertyitems), [`getPropertyItemsData`](DataGrid.md#getpropertyitemsdata), [`getPropertyItemsDataAsync`](DataGrid.md#getpropertyitemsdataasync), [`getQuickFilters`](DataGrid.md#getquickfilters), [`getQuickSearchFields`](DataGrid.md#getquicksearchfields), [`getRecordNavigationSource`](DataGrid.md#getrecordnavigationsource), [`getRecordPosition`](DataGrid.md#getrecordposition), [`getRecordViews`](DataGrid.md#getrecordviews), [`getRowDefinition`](DataGrid.md#getrowdefinition), [`getTitle`](DataGrid.md#gettitle), [`getView`](DataGrid.md#getview), [`getViewOptions`](DataGrid.md#getviewoptions), [`gridPersistenceFlags`](DataGrid.md#gridpersistenceflags), [`handleGridClick`](DataGrid.md#handlegridclick), [`handleGridColumnsReordered`](DataGrid.md#handlegridcolumnsreordered), [`handleGridColumnsResized`](DataGrid.md#handlegridcolumnsresized), [`handleGridKeyDown`](DataGrid.md#handlegridkeydown), [`handleGridSort`](DataGrid.md#handlegridsort), [`handleViewFilter`](DataGrid.md#handleviewfilter), [`handleViewProcessData`](DataGrid.md#handleviewprocessdata), [`handleViewSubmit`](DataGrid.md#handleviewsubmit), [`hideRefreshWithPager`](DataGrid.md#hiderefreshwithpager), [`initializeFilterBar`](DataGrid.md#initializefilterbar), [`initialPopulate`](DataGrid.md#initialpopulate), [`initialSettings`](DataGrid.md#initialsettings), [`initRowSelector`](DataGrid.md#initrowselector), [`internalRefresh`](DataGrid.md#internalrefresh), [`invokeSubmitHandlers`](DataGrid.md#invokesubmithandlers), [`isQuietEditLinkColumn`](DataGrid.md#isquieteditlinkcolumn), [`itemAt`](DataGrid.md#itemat), [`itemId`](DataGrid.md#itemid), [`itemLink`](DataGrid.md#itemlink), [`layout`](DataGrid.md#layout), [`markupReady`](DataGrid.md#markupready), [`matchesFilters`](DataGrid.md#matchesfilters), [`onAfterInit`](DataGrid.md#onafterinit), [`onCanSubmit`](DataGrid.md#oncansubmit), [`onDataChanged`](DataGrid.md#ondatachanged), [`onFiltering`](DataGrid.md#onfiltering), [`onKeyDown`](DataGrid.md#onkeydown), [`onPersistence`](DataGrid.md#onpersistence), [`onProcessData`](DataGrid.md#onprocessdata), [`onSetViewParams`](DataGrid.md#onsetviewparams), [`onSubmitting`](DataGrid.md#onsubmitting), [`onViewSubmit`](DataGrid.md#onviewsubmit), [`openDialogsAsPanel`](DataGrid.md#opendialogsaspanel), [`persistenceLock`](DataGrid.md#persistencelock), [`persistenceUnlock`](DataGrid.md#persistenceunlock), [`persistSettings`](DataGrid.md#persistsettings), [`placeTitle`](DataGrid.md#placetitle), [`populateLock`](DataGrid.md#populatelock), [`populateUnlock`](DataGrid.md#populateunlock), [`populateWhenVisible`](DataGrid.md#populatewhenvisible), [`postProcessColumns`](DataGrid.md#postprocesscolumns), [`prepareSubmit`](DataGrid.md#preparesubmit), [`propertyItemsData`](DataGrid.md#propertyitemsdata), [`propertyItemsReady`](DataGrid.md#propertyitemsready), [`propertyItemsToColumns`](DataGrid.md#propertyitemstocolumns), [`quickFilterChange`](DataGrid.md#quickfilterchange), [`quickFiltersBar`](DataGrid.md#quickfiltersbar), [`quickFiltersDiv`](DataGrid.md#quickfiltersdiv), [`readOnly`](DataGrid.md#readonly), [`refresh`](DataGrid.md#refresh), [`refreshIfNeeded`](DataGrid.md#refreshifneeded), [`resetSettings`](DataGrid.md#resetsettings), [`resizeCanvas`](DataGrid.md#resizecanvas), [`restoreSettings`](DataGrid.md#restoresettings), [`restoreSettingsFrom`](DataGrid.md#restoresettingsfrom), [`restoringSettings`](DataGrid.md#restoringsettings), [`rowCount`](DataGrid.md#rowcount), [`rowSelector`](DataGrid.md#rowselector), [`setCriteriaParameter`](DataGrid.md#setcriteriaparameter), [`setEquality`](DataGrid.md#setequality), [`setGridStyle`](DataGrid.md#setgridstyle), [`setIncludeColumnsParameter`](DataGrid.md#setincludecolumnsparameter), [`setInitialSortOrder`](DataGrid.md#setinitialsortorder), [`setItems`](DataGrid.md#setitems), [`setSubtitle`](DataGrid.md#setsubtitle), [`setTitle`](DataGrid.md#settitle), [`setViewParams`](DataGrid.md#setviewparams), [`sleekGrid`](DataGrid.md#sleekgrid), [`slickContainer`](DataGrid.md#slickcontainer), ~~[`slickGrid`](DataGrid.md#slickgrid)~~, [`subDialogDataChange`](DataGrid.md#subdialogdatachange), [`subscribeRecordsChanged`](DataGrid.md#subscriberecordschanged), [`titleDiv`](DataGrid.md#titlediv), [`toolbar`](DataGrid.md#toolbar), [`tryFindQuickFilter`](DataGrid.md#tryfindquickfilter), [`updateInterface`](DataGrid.md#updateinterface), ~~[`useAsync`](DataGrid.md#useasync)~~, [`useLayoutTimer`](DataGrid.md#uselayouttimer), [`useNarrowAutoHeight`](DataGrid.md#usenarrowautoheight), [`usePager`](DataGrid.md#usepager), [`view`](DataGrid.md#view), [`viewDataChanged`](DataGrid.md#viewdatachanged), [`wrapFormatterWithEditLink`](DataGrid.md#wrapformatterwitheditlink), [`defaultColumnWidthDelta`](DataGrid.md#defaultcolumnwidthdelta), [`defaultColumnWidthScale`](DataGrid.md#defaultcolumnwidthscale), [`defaultOptions`](DataGrid.md#defaultoptions), ~~[`defaultPersistanceStorage`](DataGrid.md#defaultpersistancestorage)~~, [`defaultPersistenceStorage`](DataGrid.md#defaultpersistencestorage), [`defaultRowHeight`](DataGrid.md#defaultrowheight), [`onAfterInit`](DataGrid.md#onafterinit-1), [`propertyItemToQuickFilter`](DataGrid.md#propertyitemtoquickfilter)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
