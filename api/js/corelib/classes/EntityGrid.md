[@serenity-is/corelib](../README.md) / EntityGrid

# Class: EntityGrid\<TItem, P\>

Defined in: [src/ui/datagrid/entitygrid.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/entitygrid.ts)

Base grid for entity-bound data; integrates routing, permissions, dialogs,
toolbar buttons, filtering and service integration on top of [DataGrid](DataGrid.md).
Registered via modern `static override [Symbol.typeInfo] = this.registerClass(...)`.

## Extends

- [`DataGrid`](DataGrid.md)\<`TItem`, `P`\>

## Type Parameters

### TItem

`TItem`

Entity row type.

### P

`P` = [`DataGridOptions`](../interfaces/DataGridOptions.md)

Widget props type.

## Constructors

### Constructor

> **new EntityGrid**\<`TItem`, `P`\>(`props`): `EntityGrid`\<`TItem`, `P`\>

Creates an entity grid and wires the route handler.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to [DataGrid](DataGrid.md).

#### Returns

`EntityGrid`\<`TItem`, `P`\>

#### Overrides

[`DataGrid`](DataGrid.md).[`constructor`](DataGrid.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`DataGrid`](DataGrid.md).[`[Symbol.typeInfo]`](DataGrid.md#symboltypeinfo)

## Methods

### addButtonClick()

> `protected` **addButtonClick**(): `void`

Handles the add button click by opening a new-item dialog.

#### Returns

`void`

***

### createEntityDialog()

> `protected` **createEntityDialog**(`itemType`, `callback?`): [`Widget`](Widget.md)\<`any`\> \| `PromiseLike`\<[`Widget`](Widget.md)\<`any`\>\>

Creates a dialog widget for the specified item type, initializing and routing it.

#### Parameters

##### itemType

`string`

Entity type key whose dialog type will be resolved.

##### callback?

(`dlg`) => `void`

Optional callback invoked with the created dialog.

#### Returns

[`Widget`](Widget.md)\<`any`\> \| `PromiseLike`\<[`Widget`](Widget.md)\<`any`\>\>

The dialog instance or a promise that resolves to it.

***

### createFilterBar()

> `protected` **createFilterBar**(): `void`

Creates the filter bar and syncs its visibility.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`createFilterBar`](DataGrid.md#createfilterbar)

***

### createIncludeDeletedButton()

> `protected` **createIncludeDeletedButton**(): `void`

Creates the include-deleted toggle button when the row type supports it
and the current user is allowed to undelete rows.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`createIncludeDeletedButton`](DataGrid.md#createincludedeletedbutton)

***

### createToolbarExtensions()

> `protected` **createToolbarExtensions**(): `void`

Creates standard toolbar extensions such as the include-deleted toggle and quick search.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`createToolbarExtensions`](DataGrid.md#createtoolbarextensions)

***

### destroy()

> **destroy**(): `void`

Cleans up the route-fixup handler and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`destroy`](DataGrid.md#destroy)

***

### editItem()

> `protected` **editItem**(`entityOrId`): `void`

Opens an edit dialog for an existing entity or a new instance.

#### Parameters

##### entityOrId

`any`

Entity instance or identifier to edit.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`editItem`](DataGrid.md#edititem)

***

### editItemOfType()

> `protected` **editItemOfType**(`itemType`, `entityOrId`): `void`

Opens an edit dialog for a specific item type, used for polymorphic entities.

#### Parameters

##### itemType

`string`

Entity type key.

##### entityOrId

`any`

Entity instance or identifier to edit.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`editItemOfType`](DataGrid.md#edititemoftype)

***

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Invoked when the filter store changes; refreshes the filter bar visibility.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`filterStoreChanged`](DataGrid.md#filterstorechanged)

***

### getAddButtonCaption()

> `protected` **getAddButtonCaption**(): `string`

Returns the caption for the add/new button.

#### Returns

`string`

Localized add button text.

#### Overrides

[`DataGrid`](DataGrid.md).[`getAddButtonCaption`](DataGrid.md#getaddbuttoncaption)

***

### getButtons()

> `protected` **getButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Builds the grid toolbar buttons including add, refresh, column picker and filter bar.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Array of tool button definitions.

#### Overrides

[`DataGrid`](DataGrid.md).[`getButtons`](DataGrid.md#getbuttons)

***

### getDeletePermission()

> `protected` **getDeletePermission**(): `string`

Returns the permission key required to delete a row.

#### Returns

`string`

Delete permission or undefined.

***

### getDialogOptions()

> `protected` **getDialogOptions**(): `any`

Returns default options for the primary entity dialog.

#### Returns

`any`

Dialog options.

***

### getDialogOptionsFor()

> `protected` **getDialogOptionsFor**(`itemType`): `any`

Returns dialog options for a specific item type.

#### Parameters

##### itemType

`string`

Entity type key.

#### Returns

`any`

Dialog options for that type.

***

### getDialogType()

> `protected` **getDialogType**(): [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Resolves the dialog type for the primary entity; cached and may be loaded lazily.

#### Returns

[`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Dialog constructor or a promise that resolves to it.

***

### getDialogTypeFor()

> `protected` **getDialogTypeFor**(`itemType`): [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Resolves the dialog type for the given item type.

#### Parameters

##### itemType

`string`

Entity type key.

#### Returns

[`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Dialog constructor or a promise that resolves to it.

***

### getDisplayName()

> `protected` **getDisplayName**(): `string`

Returns the localized plural display name for the entity.

#### Returns

`string`

Display name for the grid title.

***

### getEntityType()

> `protected` **getEntityType**(): `string`

Returns the entity type name derived from the grid class name.

#### Returns

`string`

Entity type (e.g. "Administration.User").

***

### getInitialTitle()

> `protected` **getInitialTitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Returns the initial title for the grid panel.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

Localized plural display name.

#### Overrides

[`DataGrid`](DataGrid.md).[`getInitialTitle`](DataGrid.md#getinitialtitle)

***

### getInsertPermission()

> `protected` **getInsertPermission**(): `string`

Returns the permission key required to insert a row.

#### Returns

`string`

Insert permission or undefined if none is configured.

***

### getItemName()

> `protected` **getItemName**(): `string`

Returns the localized singular name for a single entity item.

#### Returns

`string`

Singular display name.

***

### getItemType()

> `protected` **getItemType**(): `string`

Returns the entity item type key used to resolve dialogs and row definitions.

#### Returns

`string`

Item type key.

#### Overrides

[`DataGrid`](DataGrid.md).[`getItemType`](DataGrid.md#getitemtype)

***

### getLocalTextPrefix()

> `protected` **getLocalTextPrefix**(): `string`

Resolves the local text prefix for this grid; falls back to the entity type.

#### Returns

`string`

Local text prefix key.

#### Overrides

[`DataGrid`](DataGrid.md).[`getLocalTextPrefix`](DataGrid.md#getlocaltextprefix)

***

### getService()

> `protected` **getService**(): `string`

Returns the service endpoint path for the entity (e.g. "Administration/User").

#### Returns

`string`

Service path derived from the entity type.

***

### getServiceMethod()

> `protected` **getServiceMethod**(): `string`

Returns the service method name for listing entities.

#### Returns

`string`

Service method (defaults to "<service>/List").

***

### getServiceUrl()

> `protected` **getServiceUrl**(): `string`

Returns the absolute URL for the list service endpoint.

#### Returns

`string`

Resolved service URL.

***

### getUndeletePermission()

> `protected` **getUndeletePermission**(): `string`

Returns the permission key required to undelete a row.

#### Returns

`string`

Undelete permission or undefined.

***

### getUpdatePermission()

> `protected` **getUpdatePermission**(): `string`

Returns the permission key required to update a row.

#### Returns

`string`

Update permission or undefined.

***

### getViewOptions()

> `protected` **getViewOptions**(): [`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)

Returns view options including the service URL.

#### Returns

[`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)

Remote view options with URL populated.

#### Overrides

[`DataGrid`](DataGrid.md).[`getViewOptions`](DataGrid.md#getviewoptions)

***

### handleRoute()

> `protected` **handleRoute**(`e`): `void`

Handles hash-based routing for new/edit dialog invocations.

#### Parameters

##### e

[`HandleRouteEvent`](../interfaces/HandleRouteEvent.md)

Route event containing the hash fragment and navigation metadata.

#### Returns

`void`

***

### hasDeletePermission()

> `protected` **hasDeletePermission**(): `boolean`

Checks whether the current user may delete rows.

#### Returns

`boolean`

True when deletion is allowed.

***

### hasInsertPermission()

> `protected` **hasInsertPermission**(): `boolean`

Checks whether the current user may insert rows.

#### Returns

`boolean`

True when insertion is allowed.

***

### hasUndeletePermission()

> `protected` **hasUndeletePermission**(): `boolean`

Checks whether the current user may undelete rows.

#### Returns

`boolean`

True when undeletion is allowed.

***

### hasUpdatePermission()

> `protected` **hasUpdatePermission**(): `boolean`

Checks whether the current user may update rows.

#### Returns

`boolean`

True when updates are allowed.

***

### initDialog()

> `protected` **initDialog**(`dialog`): `void`

Initializes a dialog bound to the primary item type.

#### Parameters

##### dialog

[`Widget`](Widget.md)\<`any`\>

Dialog instance to initialize.

#### Returns

`void`

***

### initEntityDialog()

> `protected` **initEntityDialog**(`itemType`, `dialog`): `void`

Initializes a dialog for the given item type, wiring data-change and routing.

#### Parameters

##### itemType

`string`

Entity type key.

##### dialog

[`Widget`](Widget.md)\<`any`\>

Dialog instance to initialize.

#### Returns

`void`

***

### newRefreshButton()

> `protected` **newRefreshButton**(`noText?`): [`ToolButton`](../interfaces/ToolButton.md)

Creates a refresh toolbar button.

#### Parameters

##### noText?

`boolean`

When true, only an icon with a hint is shown.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)

Tool button definition for refreshing the grid.

***

### onKeyDown()

> `protected` **onKeyDown**(`e`, `row`, `cell`): `void`

Opens the dialog of the row of the cursor on Enter, like a click on its edit link, when the grid navigates
rows (`enableCellNavigation: "row"`), e.g. a list whose rows open a dialog. A grid whose cells are edited
in place leaves Enter to its cell editors.

#### Parameters

##### e

`CellKeyboardEvent`

Cell keyboard event.

##### row

`number`

Row index of the cursor.

##### cell

`number`

Cell index of the cursor.

#### Returns

`void`

#### Overrides

[`DataGrid`](DataGrid.md).[`onKeyDown`](DataGrid.md#onkeydown)

***

### routeDialog()

> `protected` **routeDialog**(`itemType`, `dialog`): `void`

Registers hash-based routing for the specified dialog.

#### Parameters

##### itemType

`string`

Entity type key for the dialog.

##### dialog

[`Widget`](Widget.md)\<`any`\>

Dialog widget to route.

#### Returns

`void`

***

### setFilterBarVisibility()

> `protected` **setFilterBarVisibility**(): `void`

Shows or hides the filter bar depending on whether active filters exist.

#### Returns

`void`

***

### transferDialogReadOnly()

> `protected` **transferDialogReadOnly**(`dialog`): `void`

Propagates the grid read-only state to a newly created dialog.

#### Parameters

##### dialog

[`Widget`](Widget.md)\<`any`\>

Dialog instance to configure.

#### Returns

`void`

***

### usePager()

> `protected` **usePager**(): `boolean`

Indicates whether a pager should be rendered; entity grids use a pager by default.

#### Returns

`boolean`

True when paging is enabled.

#### Overrides

[`DataGrid`](DataGrid.md).[`usePager`](DataGrid.md#usepager)

## Inherited Members

From [`DataGrid`](DataGrid.md): [`addBooleanFilter`](DataGrid.md#addbooleanfilter), [`addDateRangeFilter`](DataGrid.md#adddaterangefilter), [`addDateTimeRangeFilter`](DataGrid.md#adddatetimerangefilter), [`addFilterSeparator`](DataGrid.md#addfilterseparator), [`addQuickFilter`](DataGrid.md#addquickfilter), [`afterInit`](DataGrid.md#afterinit), [`allColumns`](DataGrid.md#allcolumns), [`autoRegisteringPlugin`](DataGrid.md#autoregisteringplugin), [`bindToSlickEvents`](DataGrid.md#bindtoslickevents), [`bindToViewEvents`](DataGrid.md#bindtoviewevents), [`booleanQuickFilter`](DataGrid.md#booleanquickfilter), [`canFilterColumn`](DataGrid.md#canfiltercolumn), [`columns`](DataGrid.md#columns), [`createColumns`](DataGrid.md#createcolumns), [`createPager`](DataGrid.md#createpager), [`createQuickFilters`](DataGrid.md#createquickfilters), [`createQuickSearchInput`](DataGrid.md#createquicksearchinput), [`createSleekColumns`](DataGrid.md#createsleekcolumns), [`createSlickContainer`](DataGrid.md#createslickcontainer), [`createSlickGrid`](DataGrid.md#createslickgrid), [`createToolbar`](DataGrid.md#createtoolbar), [`createView`](DataGrid.md#createview), [`dateRangeQuickFilter`](DataGrid.md#daterangequickfilter), [`dateTimeRangeQuickFilter`](DataGrid.md#datetimerangequickfilter), [`deferredInit`](DataGrid.md#deferredinit), [`determineText`](DataGrid.md#determinetext), [`EditLink`](DataGrid.md#editlink), [`enableAdvancedFiltering`](DataGrid.md#enableadvancedfiltering), [`ensureQuickFilterBar`](DataGrid.md#ensurequickfilterbar), [`filterBar`](DataGrid.md#filterbar), [`findQuickFilter`](DataGrid.md#findquickfilter), [`get_readOnly`](DataGrid.md#get_readonly), [`getAdjacentRecordId`](DataGrid.md#getadjacentrecordid), ~~[`getColumns`](DataGrid.md#getcolumns)~~, [`getColumnsKey`](DataGrid.md#getcolumnskey), [`getColumnsRevision`](DataGrid.md#getcolumnsrevision), [`getColumnWidthDelta`](DataGrid.md#getcolumnwidthdelta), [`getColumnWidthScale`](DataGrid.md#getcolumnwidthscale), [`getCurrentSettings`](DataGrid.md#getcurrentsettings), [`getDefaultSortBy`](DataGrid.md#getdefaultsortby), [`getEditLinks`](DataGrid.md#geteditlinks), [`getElement`](DataGrid.md#getelement), [`getFilterStore`](DataGrid.md#getfilterstore), [`getGrid`](DataGrid.md#getgrid), [`getGridCanLoad`](DataGrid.md#getgridcanload), [`getIdProperty`](DataGrid.md#getidproperty), [`getIncludeColumns`](DataGrid.md#getincludecolumns), [`getIncludeDeletedToggle`](DataGrid.md#getincludedeletedtoggle), [`getInitialGridStyle`](DataGrid.md#getinitialgridstyle), [`getIsActiveProperty`](DataGrid.md#getisactiveproperty), [`getIsDeletedProperty`](DataGrid.md#getisdeletedproperty), [`getItemCssClass`](DataGrid.md#getitemcssclass), [`getItemMetadata`](DataGrid.md#getitemmetadata), [`getItems`](DataGrid.md#getitems), [`getLocalTextDbPrefix`](DataGrid.md#getlocaltextdbprefix), [`getPagerOptions`](DataGrid.md#getpageroptions), [`getPersistedSettings`](DataGrid.md#getpersistedsettings), [`getPersistenceKey`](DataGrid.md#getpersistencekey), [`getPersistenceStorage`](DataGrid.md#getpersistencestorage), [`getPrimaryEditLinkColumn`](DataGrid.md#getprimaryeditlinkcolumn), [`getPropertyItems`](DataGrid.md#getpropertyitems), [`getPropertyItemsData`](DataGrid.md#getpropertyitemsdata), [`getPropertyItemsDataAsync`](DataGrid.md#getpropertyitemsdataasync), [`getQuickFilters`](DataGrid.md#getquickfilters), [`getQuickSearchFields`](DataGrid.md#getquicksearchfields), [`getRecordNavigationSource`](DataGrid.md#getrecordnavigationsource), [`getRecordPosition`](DataGrid.md#getrecordposition), [`getRecordViews`](DataGrid.md#getrecordviews), [`getRowDefinition`](DataGrid.md#getrowdefinition), [`getSlickOptions`](DataGrid.md#getslickoptions), [`getTitle`](DataGrid.md#gettitle), [`getView`](DataGrid.md#getview), [`gridPersistenceFlags`](DataGrid.md#gridpersistenceflags), [`handleGridClick`](DataGrid.md#handlegridclick), [`handleGridColumnsReordered`](DataGrid.md#handlegridcolumnsreordered), [`handleGridColumnsResized`](DataGrid.md#handlegridcolumnsresized), [`handleGridKeyDown`](DataGrid.md#handlegridkeydown), [`handleGridSort`](DataGrid.md#handlegridsort), [`handleViewFilter`](DataGrid.md#handleviewfilter), [`handleViewProcessData`](DataGrid.md#handleviewprocessdata), [`handleViewSubmit`](DataGrid.md#handleviewsubmit), [`hideRefreshWithPager`](DataGrid.md#hiderefreshwithpager), [`initializeFilterBar`](DataGrid.md#initializefilterbar), [`initialPopulate`](DataGrid.md#initialpopulate), [`initialSettings`](DataGrid.md#initialsettings), [`initRowSelector`](DataGrid.md#initrowselector), [`initSleekGrid`](DataGrid.md#initsleekgrid), [`internalRefresh`](DataGrid.md#internalrefresh), [`invokeSubmitHandlers`](DataGrid.md#invokesubmithandlers), [`isQuietEditLinkColumn`](DataGrid.md#isquieteditlinkcolumn), [`itemAt`](DataGrid.md#itemat), [`itemId`](DataGrid.md#itemid), [`itemLink`](DataGrid.md#itemlink), [`layout`](DataGrid.md#layout), [`markupReady`](DataGrid.md#markupready), [`matchesFilters`](DataGrid.md#matchesfilters), [`onAfterInit`](DataGrid.md#onafterinit), [`onCanSubmit`](DataGrid.md#oncansubmit), [`onClick`](DataGrid.md#onclick), [`onDataChanged`](DataGrid.md#ondatachanged), [`onFiltering`](DataGrid.md#onfiltering), [`onPersistence`](DataGrid.md#onpersistence), [`onProcessData`](DataGrid.md#onprocessdata), [`onSetViewParams`](DataGrid.md#onsetviewparams), [`onSubmitting`](DataGrid.md#onsubmitting), [`onViewFilter`](DataGrid.md#onviewfilter), [`onViewProcessData`](DataGrid.md#onviewprocessdata), [`onViewSubmit`](DataGrid.md#onviewsubmit), [`openDialogsAsPanel`](DataGrid.md#opendialogsaspanel), [`persistenceLock`](DataGrid.md#persistencelock), [`persistenceUnlock`](DataGrid.md#persistenceunlock), [`persistSettings`](DataGrid.md#persistsettings), [`placeTitle`](DataGrid.md#placetitle), [`populateLock`](DataGrid.md#populatelock), [`populateUnlock`](DataGrid.md#populateunlock), [`populateWhenVisible`](DataGrid.md#populatewhenvisible), [`postProcessColumns`](DataGrid.md#postprocesscolumns), [`prepareSubmit`](DataGrid.md#preparesubmit), [`propertyItemsData`](DataGrid.md#propertyitemsdata), [`propertyItemsReady`](DataGrid.md#propertyitemsready), [`propertyItemsToColumns`](DataGrid.md#propertyitemstocolumns), [`quickFilterChange`](DataGrid.md#quickfilterchange), [`quickFiltersBar`](DataGrid.md#quickfiltersbar), [`quickFiltersDiv`](DataGrid.md#quickfiltersdiv), [`readOnly`](DataGrid.md#readonly), [`refresh`](DataGrid.md#refresh), [`refreshIfNeeded`](DataGrid.md#refreshifneeded), [`resetSettings`](DataGrid.md#resetsettings), [`resizeCanvas`](DataGrid.md#resizecanvas), [`restoreSettings`](DataGrid.md#restoresettings), [`restoreSettingsFrom`](DataGrid.md#restoresettingsfrom), [`restoringSettings`](DataGrid.md#restoringsettings), [`rowCount`](DataGrid.md#rowcount), [`rowSelector`](DataGrid.md#rowselector), [`set_readOnly`](DataGrid.md#set_readonly), [`setCriteriaParameter`](DataGrid.md#setcriteriaparameter), [`setEquality`](DataGrid.md#setequality), [`setGridStyle`](DataGrid.md#setgridstyle), [`setIncludeColumnsParameter`](DataGrid.md#setincludecolumnsparameter), [`setInitialSortOrder`](DataGrid.md#setinitialsortorder), [`setItems`](DataGrid.md#setitems), [`setSubtitle`](DataGrid.md#setsubtitle), [`setTitle`](DataGrid.md#settitle), [`setViewParams`](DataGrid.md#setviewparams), [`sleekGrid`](DataGrid.md#sleekgrid), [`slickContainer`](DataGrid.md#slickcontainer), ~~[`slickGrid`](DataGrid.md#slickgrid)~~, [`subDialogDataChange`](DataGrid.md#subdialogdatachange), [`subscribeRecordsChanged`](DataGrid.md#subscriberecordschanged), [`titleDiv`](DataGrid.md#titlediv), [`toolbar`](DataGrid.md#toolbar), [`tryFindQuickFilter`](DataGrid.md#tryfindquickfilter), [`updateInterface`](DataGrid.md#updateinterface), ~~[`useAsync`](DataGrid.md#useasync)~~, [`useLayoutTimer`](DataGrid.md#uselayouttimer), [`useNarrowAutoHeight`](DataGrid.md#usenarrowautoheight), [`view`](DataGrid.md#view), [`viewDataChanged`](DataGrid.md#viewdatachanged), [`wrapFormatterWithEditLink`](DataGrid.md#wrapformatterwitheditlink), [`defaultColumnWidthDelta`](DataGrid.md#defaultcolumnwidthdelta), [`defaultColumnWidthScale`](DataGrid.md#defaultcolumnwidthscale), [`defaultOptions`](DataGrid.md#defaultoptions), ~~[`defaultPersistanceStorage`](DataGrid.md#defaultpersistancestorage)~~, [`defaultPersistenceStorage`](DataGrid.md#defaultpersistencestorage), [`defaultRowHeight`](DataGrid.md#defaultrowheight), [`onAfterInit`](DataGrid.md#onafterinit-1), [`propertyItemToQuickFilter`](DataGrid.md#propertyitemtoquickfilter)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
