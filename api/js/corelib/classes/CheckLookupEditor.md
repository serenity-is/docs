[@serenity-is/corelib](../README.md) / CheckLookupEditor

# Class: CheckLookupEditor\<TItem, P\>

Defined in: [src/ui/editors/checktreeeditor.tsx:661](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L661)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:672](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L672)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:830](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L830)

***

### domNode

> `readonly` **domNode**: `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L98)

The DOM node this widget is bound to.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`domNode`](CheckTreeEditor.md#domnode)

***

### filterBar

> `protected` **filterBar**: [`FilterDisplayBar`](FilterDisplayBar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L80)

The advanced filter bar widget.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`filterBar`](CheckTreeEditor.md#filterbar)

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`idPrefix`](CheckTreeEditor.md#idprefix)

***

### onAfterInit

> `readonly` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:140](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L140)

Raised after this grid is initialized.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onAfterInit`](CheckTreeEditor.md#onafterinit)

***

### onCanSubmit

> `readonly` **onCanSubmit**: [`PubSub`](PubSub.md)\<[`DataGridSubmitEvent`](../interfaces/DataGridSubmitEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:142](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L142)

Raised to determine whether the grid can submit its view.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onCanSubmit`](CheckTreeEditor.md#oncansubmit)

***

### onDataChanged

> `readonly` **onDataChanged**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:144](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L144)

Raised when the grid data changes.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onDataChanged`](CheckTreeEditor.md#ondatachanged)

***

### onFiltering

> `readonly` **onFiltering**: [`PubSub`](PubSub.md)\<[`DataGridFilteringEvent`](../interfaces/DataGridFilteringEvent.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L146)

Raised while filtering items in the view.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onFiltering`](CheckTreeEditor.md#onfiltering)

***

### onPersistence

> `readonly` **onPersistence**: [`PubSub`](PubSub.md)\<[`DataGridPersistenceEvent`](../interfaces/DataGridPersistenceEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:148](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L148)

Raised before/after persisting or restoring grid settings.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onPersistence`](CheckTreeEditor.md#onpersistence)

***

### onProcessData

> `readonly` **onProcessData**: [`PubSub`](PubSub.md)\<[`DataGridProcessEvent`](../interfaces/DataGridProcessEvent.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:150](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L150)

Raised when the view processes a list response.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onProcessData`](CheckTreeEditor.md#onprocessdata)

***

### onSetViewParams

> `readonly` **onSetViewParams**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:154](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L154)

Raised after view parameters are prepared for submission.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onSetViewParams`](CheckTreeEditor.md#onsetviewparams)

***

### onSubmitting

> `readonly` **onSubmitting**: [`PubSub`](PubSub.md)\<[`DataGridSubmitEvent`](../interfaces/DataGridSubmitEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:152](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L152)

Raised to determine whether the view submit should proceed.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onSubmitting`](CheckTreeEditor.md#onsubmitting)

***

### openDialogsAsPanel

> **openDialogsAsPanel**: `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:95](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L95)

Whether dialogs opened from this grid should be shown as panels.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`openDialogsAsPanel`](CheckTreeEditor.md#opendialogsaspanel)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`options`](CheckTreeEditor.md#options)

***

### propertyItemsData

> `protected` **propertyItemsData**: [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Defined in: [src/ui/datagrid/datagrid.tsx:88](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L88)

The property items data for this grid.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`propertyItemsData`](CheckTreeEditor.md#propertyitemsdata)

***

### quickFiltersBar

> `protected` **quickFiltersBar**: [`QuickFilterBar`](QuickFilterBar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:84](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L84)

The quick filter bar widget.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`quickFiltersBar`](CheckTreeEditor.md#quickfiltersbar)

***

### quickFiltersDiv

> `protected` **quickFiltersDiv**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:82](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L82)

The quick filters container element.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`quickFiltersDiv`](CheckTreeEditor.md#quickfiltersdiv)

***

### restoringSettings

> `protected` **restoringSettings**: `number`

Defined in: [src/ui/datagrid/datagrid.tsx:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L90)

Counter tracking nested settings restoration.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`restoringSettings`](CheckTreeEditor.md#restoringsettings)

***

### slickContainer

> `protected` **slickContainer**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:86](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L86)

The container element that hosts the grid.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`slickContainer`](CheckTreeEditor.md#slickcontainer)

***

### titleDiv

> `protected` **titleDiv**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L74)

The title element.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`titleDiv`](CheckTreeEditor.md#titlediv)

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L78)

The toolbar widget.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`toolbar`](CheckTreeEditor.md#toolbar)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`uniqueName`](CheckTreeEditor.md#uniquename)

***

### view

> **view**: [`IRemoteView`](../interfaces/IRemoteView.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L92)

The remote view used for paging and server communication.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`view`](CheckTreeEditor.md#view)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/editors/checktreeeditor.tsx:662](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L662)

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`[typeInfo]`](CheckTreeEditor.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultDeferInit`](CheckTreeEditor.md#defaultdeferinit)

***

### defaultOptions

> `readonly` `static` **defaultOptions**: `object` = `dataGridDefaults`

Defined in: [src/ui/datagrid/datagrid.tsx:102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L102)

Settings for all data grids, which an application sets in its script initialization. They are not merged into
the options of a grid: each grid reads them when it needs them. Where a setting names an option or a method,
e.g. the `hideRefreshWithPager` option, a grid changes it for itself with that.

#### columnWidthDelta

> **columnWidthDelta**: `number`

Default column width delta. This value if specified, is added to the width of columns defined server side. Default is null

#### columnWidthScale

> **columnWidthScale**: `number`

Default column width scale. This value if specified, is multiplied with the width of columns defined server side. Default is null

#### displayTotalsRow

> **displayTotalsRow**: `boolean` \| `"groupheader"`

Where the totals of a group, e.g. the aggregates of the summary columns, are shown by default:
on a row of their own (`true`), on the row of the group itself (`"groupheader"`), or not at all
(`false`). It is passed to the view in getViewOptions, and is the default of the grouping levels
that don't set it. Default is null, which leaves it to the `groupingInfoDefaults` of `RemoteView`,
which is `true`, i.e. a row of their own.

#### editLinks

> **editLinks**: `"primary"` \| `"all"`

How the columns with an edit link to the record of their row, e.g. the ones with the EditLink attribute
and no item type of their own, show it: each as a link (`"all"`), or only the first visible one of them,
the primary, while the others are quiet links, which look like the text of the cell until the row is
hovered or the link has the focus, and open the record all the same (`"primary"`). Links to the records
of other types are always shown. Default is null, which is `"all"`.

#### enableAdvancedFiltering

> **enableAdvancedFiltering**: `boolean` \| (`grid`) => `boolean`

Controls whether to enable advanced filtering, e.g. via filter dialog/bar. Default is null.

#### hideRefreshWithPager

> **hideRefreshWithPager**: `boolean`

Controls whether the grids with a pager hide the refresh button of their toolbar, as the pager has a reload
button that does the same. A grid can set it for itself with the `hideRefreshWithPager` option. Default is
null, which is false.

#### indentDataRows

> **indentDataRows**: `boolean`

Controls whether the first cell of the data rows inside a group is indented according to the
grouping level, so the data rows line up under their group rows. It is passed to the view in
getViewOptions, and to the group item metadata provider as its `indentDataRows` option. Default
is null, which leaves it to `GroupItemMetadataProvider.defaults.indentDataRows`, which is true.

#### openDialogsAsPanel

> **openDialogsAsPanel**: `boolean`

Controls whether to open dialogs as panels. Default is null.

#### persistenceFlags

> **persistenceFlags**: [`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md) = `defaultGridPersistenceFlags`

Default persistence flags. Defaults are true except quickSearch and quickFilterText

#### persistenceStorage

> **persistenceStorage**: [`SettingStorage`](../interfaces/SettingStorage.md)

Default persistence storage. Default is null

#### rowHeight

> **rowHeight**: `number`

Default row height. Default is null.

#### serverAggregates

> **serverAggregates**: `boolean`

Controls whether the views of the grids ask the server for the aggregates of the summary options, e.g. the totals in the footer, from all the rows and not only the page. Grids can override it in getViewOptions. Default is null, which is false.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultOptions`](CheckTreeEditor.md#defaultoptions)

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`isComponent`](CheckTreeEditor.md#iscomponent)

***

### onAfterInit

> `readonly` `static` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:138](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L138)

Static event raised after any grid is initialized.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onAfterInit`](CheckTreeEditor.md#onafterinit-1)

## Accessors

### allColumns

#### Get Signature

> **get** **allColumns**(): `Column`\<`any`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:2413](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2413)

All columns including hidden ones.

##### Returns

`Column`\<`any`\>[]

All columns from the underlying SleekGrid.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`allColumns`](CheckTreeEditor.md#allcolumns)

***

### cascadeField

#### Get Signature

> **get** **cascadeField**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:872](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L872)

Returns the field name used for cascading.

##### Returns

`string`

The cascade field.

#### Set Signature

> **set** **cascadeField**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:884](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L884)

Sets the field name used for cascading.

##### Parameters

###### value

`string`

The cascade field name.

##### Returns

`void`

***

### cascadeFrom

#### Get Signature

> **get** **cascadeFrom**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:822](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L822)

Returns the id of the parent editor to cascade from.

##### Returns

`string`

The cascade source id.

#### Set Signature

> **set** **cascadeFrom**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:862](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L862)

Sets the cascade source.

##### Parameters

###### value

`string`

Id of the parent editor to cascade from.

##### Returns

`void`

***

### cascadeValue

#### Get Signature

> **get** **cascadeValue**(): `any`

Defined in: [src/ui/editors/checktreeeditor.tsx:894](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L894)

Returns the current cascade filter value.

##### Returns

`any`

The cascade value.

#### Set Signature

> **set** **cascadeValue**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:910](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L910)

Sets the cascade filter value.

##### Parameters

###### value

`any`

The cascade value to set.

##### Returns

`void`

***

### columns

#### Get Signature

> **get** **columns**(): `Column`\<`TItem`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:2415](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2415)

The currently visible columns.

##### Returns

`Column`\<`TItem`\>[]

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`columns`](CheckTreeEditor.md#columns)

***

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`element`](CheckTreeEditor.md#element)

***

### filterField

#### Get Signature

> **get** **filterField**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:920](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L920)

Returns the field name used for filtering.

##### Returns

`string`

The filter field.

#### Set Signature

> **set** **filterField**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:932](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L932)

Sets the field name used for filtering.

##### Parameters

###### value

`string`

The filter field name.

##### Returns

`void`

***

### filterValue

#### Get Signature

> **get** **filterValue**(): `any`

Defined in: [src/ui/editors/checktreeeditor.tsx:942](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L942)

Returns the current filter value.

##### Returns

`any`

The filter value.

#### Set Signature

> **set** **filterValue**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:958](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L958)

Sets the filter value.

##### Parameters

###### value

`any`

The filter value to set.

##### Returns

`void`

***

### initialized

#### Get Signature

> **get** `protected` **initialized**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:137](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L137)

Whether the widget is initialized: always for one that initializes in its constructor, and for one that
defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)), once its [deferredInit](#deferredinit) is done.

##### Returns

`boolean`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initialized`](CheckTreeEditor.md#initialized)

***

### initialSettings

#### Get Signature

> **get** **initialSettings**(): [`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2417](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2417)

The initial persisted settings captured at startup.

##### Returns

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

#### Set Signature

> **set** **initialSettings**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2419](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2419)

Sets the initial persisted settings.

##### Parameters

###### value

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initialSettings`](CheckTreeEditor.md#initialsettings)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`props`](CheckTreeEditor.md#props)

***

### readOnly

#### Get Signature

> **get** **readOnly**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1818](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1818)

Whether the grid is in read-only mode.

##### Returns

`boolean`

`true` if read-only, otherwise `false`.

#### Set Signature

> **set** **readOnly**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1826](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1826)

Sets whether the grid is in read-only mode.

##### Parameters

###### value

`boolean`

`true` to enable read-only mode, `false` to disable.

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`readOnly`](CheckTreeEditor.md#readonly)

***

### rowSelector

#### Get Signature

> **get** `protected` **rowSelector**(): [`GridRowSelectionMixin`](GridRowSelectionMixin.md)

Defined in: [src/ui/datagrid/datagrid.tsx:313](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L313)

The mixin of the check boxes that select the rows of the grid, if it has one, e.g. when a page created
it, or when a columns class declares the column with a `RowSelectionColumn` attribute and
ensureRowSelection created it. It is not stored by the grid, as the mixin keeps itself in a
registry, which [GridRowSelectionMixin.tryGetInstance](GridRowSelectionMixin.md#trygetinstance) reads. It is named `rowSelector`, and not
`rowSelection`, so that it does not clash with the field of the same name that the pages keep.

##### Returns

[`GridRowSelectionMixin`](GridRowSelectionMixin.md)

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`rowSelector`](CheckTreeEditor.md#rowselector)

***

### sleekGrid

#### Get Signature

> **get** **sleekGrid**(): `ISleekGrid`\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2380](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2380)

The underlying SleekGrid instance.

##### Returns

`ISleekGrid`\<`TItem`\>

The current SleekGrid instance.

#### Set Signature

> **set** **sleekGrid**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2385](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2385)

Sets the underlying SleekGrid instance.

##### Parameters

###### value

`ISleekGrid`\<`TItem`\>

SleekGrid instance to set.

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`sleekGrid`](CheckTreeEditor.md#sleekgrid)

***

### slickGrid

#### Get Signature

> **get** **slickGrid**(): `ISleekGrid`\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2391](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2391)

##### Deprecated

Use `sleekGrid` or `getGrid()`.

##### Returns

`ISleekGrid`\<`TItem`\>

The underlying SleekGrid instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`slickGrid`](CheckTreeEditor.md#slickgrid)

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`usesDeferredInit`](CheckTreeEditor.md#usesdeferredinit)

***

### value

#### Get Signature

> **get** **value**(): `string`[]

Defined in: [src/ui/editors/checktreeeditor.tsx:582](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L582)

Returns the selected item ids.

##### Returns

`string`[]

Array of selected ids.

#### Set Signature

> **set** **value**(`v`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:625](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L625)

Sets the selected item ids.

##### Parameters

###### v

`string`[]

Array of ids to select.

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`value`](CheckTreeEditor.md#value)

***

### defaultColumnWidthDelta

#### Get Signature

> **get** `static` **defaultColumnWidthDelta**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:130](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L130)

Default column width delta applied to all grids.

##### Returns

`number`

The current column width delta.

#### Set Signature

> **set** `static` **defaultColumnWidthDelta**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:135](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L135)

Sets the default column width delta applied to all grids.

##### Parameters

###### value

`number`

Delta in pixels added to each column width.

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultColumnWidthDelta`](CheckTreeEditor.md#defaultcolumnwidthdelta)

***

### defaultColumnWidthScale

#### Get Signature

> **get** `static` **defaultColumnWidthScale**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:120](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L120)

Default column width scale applied to all grids.

##### Returns

`number`

The current column width scale.

#### Set Signature

> **set** `static` **defaultColumnWidthScale**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L125)

Sets the default column width scale applied to all grids.

##### Parameters

###### value

`number`

Scale factor (e.g. `1.1` for 10% wider).

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultColumnWidthScale`](CheckTreeEditor.md#defaultcolumnwidthscale)

***

### defaultPersistanceStorage

#### Get Signature

> **get** `static` **defaultPersistanceStorage**(): [`SettingStorage`](../interfaces/SettingStorage.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2425](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2425)

##### Deprecated

Use `defaultPersistenceStorage` — this has a typo.

##### Returns

[`SettingStorage`](../interfaces/SettingStorage.md)

The current persistence storage.

#### Set Signature

> **set** `static` **defaultPersistanceStorage**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2430](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2430)

##### Deprecated

Use `defaultPersistenceStorage` — this has a typo.

##### Parameters

###### value

[`SettingStorage`](../interfaces/SettingStorage.md)

Persistence storage to set.

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultPersistanceStorage`](CheckTreeEditor.md#defaultpersistancestorage)

***

### defaultPersistenceStorage

#### Get Signature

> **get** `static` **defaultPersistenceStorage**(): [`SettingStorage`](../interfaces/SettingStorage.md)

Defined in: [src/ui/datagrid/datagrid.tsx:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L110)

Default storage used for grid persistence.

##### Returns

[`SettingStorage`](../interfaces/SettingStorage.md)

The current persistence storage.

#### Set Signature

> **set** `static` **defaultPersistenceStorage**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L115)

Sets the default storage used for grid persistence.

##### Parameters

###### value

[`SettingStorage`](../interfaces/SettingStorage.md)

Persistence storage to use (e.g. `localStorage`-backed).

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultPersistenceStorage`](CheckTreeEditor.md#defaultpersistencestorage)

***

### defaultRowHeight

#### Get Signature

> **get** `static` **defaultRowHeight**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L105)

Default row height used when creating grids.

##### Returns

`number`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`defaultRowHeight`](CheckTreeEditor.md#defaultrowheight)

## Methods

### addBooleanFilter()

> `protected` **addBooleanFilter**(`field`, `title?`, `yes?`, `no?`): [`SelectEditor`](SelectEditor.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2034](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2034)

Adds a boolean quick filter for the specified field.

#### Parameters

##### field

`string`

Field name.

##### title?

`string`

Optional display title.

##### yes?

`string`

Optional text for the true option.

##### no?

`string`

Optional text for the false option.

#### Returns

[`SelectEditor`](SelectEditor.md)

The created select editor.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addBooleanFilter`](CheckTreeEditor.md#addbooleanfilter)

***

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/widgets/widget.ts:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L223)

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addCssClass`](CheckTreeEditor.md#addcssclass)

***

### addDateRangeFilter()

> `protected` **addDateRangeFilter**(`field`, `title?`): [`DateEditor`](DateEditor.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1992](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1992)

Adds a date range quick filter for the specified field.

#### Parameters

##### field

`string`

Field name.

##### title?

`string`

Optional display title.

#### Returns

[`DateEditor`](DateEditor.md)

The created date editor.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addDateRangeFilter`](CheckTreeEditor.md#adddaterangefilter)

***

### addDateTimeRangeFilter()

> `protected` **addDateTimeRangeFilter**(`field`, `title?`): [`DateTimeEditor`](DateTimeEditor.md)\<[`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:2012](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2012)

Adds a date-time range quick filter for the specified field.

#### Parameters

##### field

`string`

Field name.

##### title?

`string`

Optional display title.

#### Returns

[`DateTimeEditor`](DateTimeEditor.md)\<[`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

The created date-time editor.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addDateTimeRangeFilter`](CheckTreeEditor.md#adddatetimerangefilter)

***

### addFilterSeparator()

> `protected` **addFilterSeparator**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1956](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1956)

Adds a separator to the quick filter bar.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addFilterSeparator`](CheckTreeEditor.md#addfilterseparator)

***

### addQuickFilter()

> `protected` **addQuickFilter**\<`TWidget`, `P`\>(`opt`): `TWidget`

Defined in: [src/ui/datagrid/datagrid.tsx:1982](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1982)

Adds a quick filter to the quick filter bar.

#### Type Parameters

##### TWidget

`TWidget` *extends* [`Widget`](Widget.md)\<`any`\>

##### P

`P`

#### Parameters

##### opt

[`QuickFilter`](../interfaces/QuickFilter.md)\<`TWidget`, `P`\>

Quick filter definition.

#### Returns

`TWidget`

The created widget instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addQuickFilter`](CheckTreeEditor.md#addquickfilter)

***

### addValidationRule()

#### Call Signature

> **addValidationRule**(`rule`, `uniqueName?`): `void`

Defined in: [src/ui/widgets/widget.ts:267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L267)

Adds a validation rule to the widget's DOM node.

##### Parameters

###### rule

(`input`) => `string`

The validation rule function, or a unique name when the
  two-argument overload is used.

###### uniqueName?

`string`

A unique name for the rule, or the rule function when
  the two-argument overload is used.

##### Returns

`void`

##### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addValidationRule`](CheckTreeEditor.md#addvalidationrule)

#### Call Signature

> **addValidationRule**(`uniqueName`, `rule`): `void`

Defined in: [src/ui/widgets/widget.ts:268](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L268)

Adds a validation rule to the widget's DOM node.

##### Parameters

###### uniqueName

`string`

A unique name for the rule, or the rule function when
  the two-argument overload is used.

###### rule

(`input`) => `string`

The validation rule function, or a unique name when the
  two-argument overload is used.

##### Returns

`void`

##### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`addValidationRule`](CheckTreeEditor.md#addvalidationrule)

***

### afterInit()

> `protected` **afterInit**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:338](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L338)

Called once the columns, toolbar and quick filters of the grid are ready, before its settings are restored. In a
grid that initializes in its constructor, this is during the constructor of DataGrid, before the subclasses'
constructors and field initializers run. A grid that defers its initialization (see Widget.isDeferredInit) does
this work after `await super.deferredInit()` instead.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`afterInit`](CheckTreeEditor.md#afterinit)

***

### afterRender()

> `protected` **afterRender**(`callback`): `void`

Defined in: [src/ui/widgets/widget.ts:359](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L359)

Queues a callback to run after the widget's contents are rendered.

#### Parameters

##### callback

() => `void`

The callback to run after rendering.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`afterRender`](CheckTreeEditor.md#afterrender)

***

### allDescendantsSelected()

> `protected` **allDescendantsSelected**(`item`): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:417](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L417)

Whether all descendants of an item are selected.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item.

#### Returns

`boolean`

True when all descendants are selected.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`allDescendantsSelected`](CheckTreeEditor.md#alldescendantsselected)

***

### allItemsSelected()

> `protected` **allItemsSelected**(): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:401](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L401)

Whether all items are selected.

#### Returns

`boolean`

True when all items are selected.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`allItemsSelected`](CheckTreeEditor.md#allitemsselected)

***

### anyDescendantsSelected()

> `protected` **anyDescendantsSelected**(`item`): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:446](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L446)

Whether any descendant of an item is selected.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item.

#### Returns

`boolean`

True when any descendant is selected.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`anyDescendantsSelected`](CheckTreeEditor.md#anydescendantsselected)

***

### autoRegisteringPlugin()

> `protected` **autoRegisteringPlugin**(`args`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:224](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L224)

Hook invoked when the grid is registered as an auto-registering plugin.

#### Parameters

##### args

[`AutoRegisterArgs`](../interfaces/AutoRegisterArgs.md)

Auto-registration arguments.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`autoRegisteringPlugin`](CheckTreeEditor.md#autoregisteringplugin)

***

### bindToSlickEvents()

> `protected` **bindToSlickEvents**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:904](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L904)

Subscribes to the underlying grid events.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`bindToSlickEvents`](CheckTreeEditor.md#bindtoslickevents)

***

### bindToViewEvents()

> `protected` **bindToViewEvents**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1105)

Subscribes to view events for filtering, submitting, and processing data.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`bindToViewEvents`](CheckTreeEditor.md#bindtoviewevents)

***

### booleanQuickFilter()

> `protected` **booleanQuickFilter**(`field`, `title?`, `yes?`, `no?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`SelectEditor`](SelectEditor.md)\<[`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)\>, [`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:2046](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2046)

Creates a boolean quick filter definition.

#### Parameters

##### field

`string`

Field name.

##### title?

`string`

Optional display title.

##### yes?

`string`

Optional text for the true option.

##### no?

`string`

Optional text for the false option.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`SelectEditor`](SelectEditor.md)\<[`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)\>, [`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)\>

A quick filter definition.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`booleanQuickFilter`](CheckTreeEditor.md#booleanquickfilter)

***

### byId()

> `protected` **byId**\<`TElement`\>(`id`): [`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

Defined in: [src/ui/widgets/widget.ts:279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L279)

Finds a child element by its prefix-relative id.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### id

`string`

The id relative to the widget's id prefix.

#### Returns

[`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

A [Fluent](../functions/Fluent.md) wrapper for the matching element.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`byId`](CheckTreeEditor.md#byid)

***

### canFilterColumn()

> `protected` **canFilterColumn**(`column`): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:718](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L718)

Whether the given column can be used in the advanced filter bar.

#### Parameters

##### column

`Column`

Column to check.

#### Returns

`boolean`

True when the column is filterable.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`canFilterColumn`](CheckTreeEditor.md#canfiltercolumn)

***

### cascadeItems()

> `protected` **cascadeItems**(`items`): `TItem`[]

Defined in: [src/ui/editors/checktreeeditor.tsx:754](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L754)

#### Parameters

##### items

`TItem`[]

#### Returns

`TItem`[]

***

### change()

> **change**(`handler`): `void`

Defined in: [src/ui/widgets/widget.ts:310](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L310)

Registers a `change` handler on the widget's DOM node.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`change`](CheckTreeEditor.md#change)

***

### changeSelect2()

> **changeSelect2**(`handler`): `void`

Defined in: [src/ui/widgets/widget.ts:319](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L319)

Registers a `change` handler that ignores changes originating from
combobox setting values.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`changeSelect2`](CheckTreeEditor.md#changeselect2)

***

### createColumns()

> `protected` **createColumns**(): `Column`\<`any`\>[]

Defined in: [src/ui/editors/checktreeeditor.tsx:465](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L465)

Creates the grid columns for the tree.

#### Returns

`Column`\<`any`\>[]

The columns.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createColumns`](CheckTreeEditor.md#createcolumns)

***

### createFilterBar()

> `protected` **createFilterBar**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1314](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1314)

Creates the advanced filter bar and initializes its store.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createFilterBar`](CheckTreeEditor.md#createfilterbar)

***

### createIncludeDeletedButton()

> `protected` **createIncludeDeletedButton**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:542](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L542)

Creates the include-deleted toggle button when the row type supports it.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createIncludeDeletedButton`](CheckTreeEditor.md#createincludedeletedbutton)

***

### createPager()

> `protected` **createPager**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1339](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1339)

Creates the pager widget for this grid.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createPager`](CheckTreeEditor.md#createpager)

***

### createQuickFilters()

> `protected` **createQuickFilters**(`filters?`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:464](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L464)

Creates the quick filter bar with the given filters.

#### Parameters

##### filters?

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>[]

Quick filter definitions to render.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createQuickFilters`](CheckTreeEditor.md#createquickfilters)

***

### createQuickSearchInput()

> `protected` **createQuickSearchInput**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:569](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L569)

Creates the quick search input in the toolbar.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createQuickSearchInput`](CheckTreeEditor.md#createquicksearchinput)

***

### createSleekColumns()

> `protected` **createSleekColumns**(): `Column`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:763](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L763)

Creates the SleekGrid columns. This method calls createColumns (via getColumns for compatibility) and then post processes them.

#### Returns

`Column`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>[]

The SleekGrid columns.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createSleekColumns`](CheckTreeEditor.md#createsleekcolumns)

***

### createSlickContainer()

> `protected` **createSlickContainer**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1258](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1258)

Creates the container element that hosts the grid.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

The grid container element.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createSlickContainer`](CheckTreeEditor.md#createslickcontainer)

***

### createSlickGrid()

> `protected` **createSlickGrid**(): `ISleekGrid`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:772](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L772)

Creates the underlying SleekGrid instance with the processed columns.

#### Returns

`ISleekGrid`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The created grid instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createSlickGrid`](CheckTreeEditor.md#createslickgrid)

***

### createToolbar()

> `protected` **createToolbar**(`buttons`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1369](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1369)

Creates the toolbar with the given buttons.

#### Parameters

##### buttons

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createToolbar`](CheckTreeEditor.md#createtoolbar)

***

### createToolbarExtensions()

> `protected` **createToolbarExtensions**(): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:734](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L734)

Hook for subclasses to add extra toolbar buttons or controls.

#### Returns

`void`

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`createToolbarExtensions`](CheckTreeEditor.md#createtoolbarextensions)

***

### createView()

> `protected` **createView**(): [`IRemoteView`](../interfaces/IRemoteView.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:1266](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1266)

Creates the remote view used for paging and server communication.

#### Returns

[`IRemoteView`](../interfaces/IRemoteView.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The remote view instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createView`](CheckTreeEditor.md#createview)

***

### dateRangeQuickFilter()

> `protected` **dateRangeQuickFilter**(`field`, `title?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateEditor`](DateEditor.md)\<[`DateEditorOptions`](../interfaces/DateEditorOptions.md)\>, [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:2002](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2002)

Creates a date range quick filter definition.

#### Parameters

##### field

`string`

Field name.

##### title?

`string`

Optional display title.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateEditor`](DateEditor.md)\<[`DateEditorOptions`](../interfaces/DateEditorOptions.md)\>, [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

A quick filter definition.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`dateRangeQuickFilter`](CheckTreeEditor.md#daterangequickfilter)

***

### dateTimeRangeQuickFilter()

> `protected` **dateTimeRangeQuickFilter**(`field`, `title?`): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateTimeEditor`](DateTimeEditor.md)\<[`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>, [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:2022](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2022)

Creates a date-time range quick filter definition.

#### Parameters

##### field

`string`

Field name.

##### title?

`string`

Optional display title.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`DateTimeEditor`](DateTimeEditor.md)\<[`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>, [`DateTimeEditorOptions`](../interfaces/DateTimeEditorOptions.md)\>

A quick filter definition.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`dateTimeRangeQuickFilter`](CheckTreeEditor.md#datetimerangequickfilter)

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/editors/checktreeeditor.tsx:684](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L684)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:707](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L707)

Cleans up lookup change handlers, unbinds the cascade link and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`destroy`](CheckTreeEditor.md#destroy)

***

### determineText()

> `protected` **determineText**(`getKey`): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1965](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1965)

Resolves a localized text using the grid's local text db prefix.

#### Parameters

##### getKey

(`prefix`) => `string`

Callback that builds the text key from the prefix.

#### Returns

`string`

The localized text, or null if not found.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`determineText`](CheckTreeEditor.md#determinetext)

***

### editItem()

> `protected` **editItem**(`entityOrId`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1043](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1043)

Opens an edit dialog for the given entity or id.

#### Parameters

##### entityOrId

`any`

Entity instance or identifier to edit.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`editItem`](CheckTreeEditor.md#edititem)

***

### editItemOfType()

> `protected` **editItemOfType**(`itemType`, `entityOrId`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1052](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1052)

Opens an edit dialog for a specific item type.

#### Parameters

##### itemType

`string`

Item type key.

##### entityOrId

`any`

Entity instance or identifier to edit.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`editItemOfType`](CheckTreeEditor.md#edititemoftype)

***

### EditLink()

> **EditLink**(`props`): `any`

Defined in: [src/ui/datagrid/datagrid.tsx:1500](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1500)

Renders an edit link for the item in current row. Returns a DocumentFragment for non-data rows, and an anchor element otherwise.

#### Parameters

##### props

###### children?

`any`

The link text. If not provided it will be taken from ctx.escape(ctx.value)

###### context?

`FormatterContext`

formatter context (contains item, value etc)

###### cssClass?

`string`

Extra CSS class to add to the link element besides s-EditLink. Optional.

###### id?

`string`

The id of the entity to link to. If not provided it will be taken from ctx.item[idField]

###### idField?

`string`

The name of the field in item that contains the entity id. Defaults to idProperty. Used if id is not provided.

###### itemType?

`string`

The item type to link to. Defaults to this.getItemType()

###### tabindex?

`number`

The tabindex to assign to the link, default is undefined

###### tabIndex?

`number`

**Deprecated**

Use tabindex.

#### Returns

`any`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`EditLink`](CheckTreeEditor.md#editlink)

***

### enableAdvancedFiltering()

> `protected` **enableAdvancedFiltering**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1296](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1296)

Whether advanced filtering is enabled for this grid.

#### Returns

`boolean`

True when advanced filtering is enabled.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`enableAdvancedFiltering`](CheckTreeEditor.md#enableadvancedfiltering)

***

### ensureQuickFilterBar()

> `protected` **ensureQuickFilterBar**(): [`QuickFilterBar`](QuickFilterBar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:452](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L452)

Ensures the quick filter bar exists and returns it.

#### Returns

[`QuickFilterBar`](QuickFilterBar.md)

The quick filter bar instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`ensureQuickFilterBar`](CheckTreeEditor.md#ensurequickfilterbar)

***

### filterItems()

> `protected` **filterItems**(`items`): `TItem`[]

Defined in: [src/ui/editors/checktreeeditor.tsx:776](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L776)

#### Parameters

##### items

`TItem`[]

#### Returns

`TItem`[]

***

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:741](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L741)

Handles filter store changes by persisting settings and refreshing.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`filterStoreChanged`](CheckTreeEditor.md#filterstorechanged)

***

### findById()

> `protected` **findById**\<`TElement`\>(`id`): `TElement`

Defined in: [src/ui/widgets/widget.ts:291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L291)

Finds a child element by its prefix-relative id.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### id

`string`

The id relative to the widget's id prefix.

#### Returns

`TElement`

The matching element, or null if not found.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`findById`](CheckTreeEditor.md#findbyid)

***

### findQuickFilter()

> `protected` **findQuickFilter**\<`TWidget`\>(`type`, `field`): `TWidget`

Defined in: [src/ui/datagrid/datagrid.tsx:517](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L517)

Finds a quick filter widget by field name.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### type

(...`args`) => `TWidget`

Widget constructor type.

##### field

`string`

Field name of the quick filter.

#### Returns

`TWidget`

The widget instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`findQuickFilter`](CheckTreeEditor.md#findquickfilter)

***

### get\_cascadeField()

> `protected` **get\_cascadeField**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:866](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L866)

#### Returns

`string`

***

### get\_cascadeFrom()

> `protected` **get\_cascadeFrom**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:816](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L816)

#### Returns

`string`

***

### get\_cascadeValue()

> `protected` **get\_cascadeValue**(): `any`

Defined in: [src/ui/editors/checktreeeditor.tsx:888](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L888)

#### Returns

`any`

***

### get\_filterField()

> `protected` **get\_filterField**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:914](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L914)

#### Returns

`string`

***

### get\_filterValue()

> `protected` **get\_filterValue**(): `any`

Defined in: [src/ui/editors/checktreeeditor.tsx:936](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L936)

#### Returns

`any`

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:554](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L554)

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`get_readOnly`](CheckTreeEditor.md#get_readonly)

***

### getAddButtonCaption()

> `protected` **getAddButtonCaption**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:917](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L917)

Returns the caption for the add/new button.

#### Returns

`string`

The add button caption.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getAddButtonCaption`](CheckTreeEditor.md#getaddbuttoncaption)

***

### getAdjacentRecordId()

> **getAdjacentRecordId**(`entityId`, `direction`, `lastIndex?`): `any`

Defined in: [src/ui/datagrid/datagrid.tsx:988](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L988)

Returns the ID of the record before or after the one with the ID; null when there is none. It can be a promise,
e.g. when the record is in another page of the list that has to be loaded first.

#### Parameters

##### entityId

`any`

The ID of the record.

##### direction

1 for the record before it, 1 for the one after it.

`-1` | `1`

##### lastIndex?

`number`

The index the record had when it was last in the list, see `RecordPosition.index`, to step
from when it is not in the list any more, e.g. as it was deleted, or does not match the filters after a save.

#### Returns

`any`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getAdjacentRecordId`](CheckTreeEditor.md#getadjacentrecordid)

***

### getButtons()

> `protected` **getButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Defined in: [src/ui/editors/checktreeeditor.tsx:730](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L730)

Returns the toolbar buttons for the editor.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`getButtons`](CheckTreeEditor.md#getbuttons)

***

### getCascadeFromValue()

> `protected` **getCascadeFromValue**(`parent`): `any`

Defined in: [src/ui/editors/checktreeeditor.tsx:826](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L826)

#### Parameters

##### parent

[`Widget`](Widget.md)\<`any`\>

#### Returns

`any`

***

### ~~getColumns()~~

> `protected` **getColumns**(): `Column`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:1615](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1615)

#### Returns

`Column`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>[]

#### Deprecated

override createColumns

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getColumns`](CheckTreeEditor.md#getcolumns)

***

### getColumnsKey()

> `protected` **getColumnsKey**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1546](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1546)

Returns the columns key used to load property items.

#### Returns

`string`

The columns key, or null for none.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getColumnsKey`](CheckTreeEditor.md#getcolumnskey)

***

### getColumnsRevision()

> `protected` **getColumnsRevision**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:1554](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1554)

Returns the columns revision used to detect incompatible persisted column layouts.

#### Returns

`number`

The columns revision number (0 means no revision).

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getColumnsRevision`](CheckTreeEditor.md#getcolumnsrevision)

***

### getColumnWidthDelta()

> `protected` **getColumnWidthDelta**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:683](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L683)

Returns the width delta applied to all columns.

#### Returns

`number`

The column width delta.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getColumnWidthDelta`](CheckTreeEditor.md#getcolumnwidthdelta)

***

### getColumnWidthScale()

> `protected` **getColumnWidthScale**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:691](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L691)

Returns the width scale applied to all columns.

#### Returns

`number`

The column width scale.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getColumnWidthScale`](CheckTreeEditor.md#getcolumnwidthscale)

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getCssClass`](CheckTreeEditor.md#getcssclass)

***

### getCurrentSettings()

> **getCurrentSettings**(`flags?`): [`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2327](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2327)

Returns the current grid settings snapshot.

#### Parameters

##### flags?

[`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Optional persistence flags.

#### Returns

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

The current grid settings.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getCurrentSettings`](CheckTreeEditor.md#getcurrentsettings)

***

### getCustomAttribute()

> `protected` **getCustomAttribute**\<`TAttr`\>(`attrType`, `inherit`): `TAttr`

Defined in: [src/ui/widgets/widget.ts:351](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L351)

Returns a custom attribute applied to the widget's type.

#### Type Parameters

##### TAttr

`TAttr` *extends* [`CustomAttribute`](CustomAttribute.md)

#### Parameters

##### attrType

(...`args`) => `TAttr`

The attribute type to look up.

##### inherit

`boolean` = `true`

Whether to search inherited types; defaults to true.

#### Returns

`TAttr`

The matching attribute, or null.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getCustomAttribute`](CheckTreeEditor.md#getcustomattribute)

***

### getDefaultSortBy()

> `protected` **getDefaultSortBy**(): `any`[]

Defined in: [src/ui/datagrid/datagrid.tsx:1280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1280)

Returns the default sort order for the grid.

#### Returns

`any`[]

Array of sort descriptors.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getDefaultSortBy`](CheckTreeEditor.md#getdefaultsortby)

***

### getDelimited()

> `protected` **getDelimited**(): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:437](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L437)

Returns whether the value is delimited.

#### Returns

`boolean`

True when delimited.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getDelimited`](CheckTreeEditor.md#getdelimited)

***

### getDescendantsSelected()

> `protected` **getDescendantsSelected**(`item`): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:370](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L370)

Whether all descendants of an item are selected.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item.

#### Returns

`boolean`

True when all descendants are selected.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getDescendantsSelected`](CheckTreeEditor.md#getdescendantsselected)

***

### getEditLinks()

> `protected` **getEditLinks**(): `"primary"` \| `"all"`

Defined in: [src/ui/datagrid/datagrid.tsx:1655](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1655)

Returns how the columns with an edit link to the record of their row show it, `"all"` for each as a link,
or `"primary"` for only the primary one, see `getPrimaryEditLinkColumn`, while the others are quiet links.
A column whose `EditLink` attribute sets `Quiet` (the `editLinkQuiet` of its property item) is quiet or a
full link as it says, in both. Defaults to `DataGrid.defaultOptions.editLinks`, which is `"all"` when not set.

#### Returns

`"primary"` \| `"all"`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getEditLinks`](CheckTreeEditor.md#geteditlinks)

***

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:131](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L131)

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

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getEditValue`](CheckTreeEditor.md#geteditvalue)

***

### getElement()

> **getElement**(): `HTMLElement`

Defined in: [src/ui/datagrid/datagrid.tsx:2364](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2364)

Returns the root DOM element of the grid widget.

#### Returns

`HTMLElement`

The grid container element.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getElement`](CheckTreeEditor.md#getelement)

***

### getFilterStore()

> **getFilterStore**(): [`FilterStore`](FilterStore.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2405](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2405)

Returns the filter store owned by the grid.

#### Returns

[`FilterStore`](FilterStore.md)

The filter store, or null if no filter bar exists.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getFilterStore`](CheckTreeEditor.md#getfilterstore)

***

### getGrid()

> **getGrid**(): `ISleekGrid`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:2372](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2372)

Returns the underlying SleekGrid instance.

#### Returns

`ISleekGrid`\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The grid instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getGrid`](CheckTreeEditor.md#getgrid)

***

### getGridCanLoad()

> `protected` **getGridCanLoad**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1752](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1752)

Determines whether the grid can load data, notifying onCanSubmit subscribers.

#### Returns

`boolean`

True when the grid can load.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getGridCanLoad`](CheckTreeEditor.md#getgridcanload)

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getGridField`](CheckTreeEditor.md#getgridfield)

***

### getIdProperty()

> `protected` **getIdProperty**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L90)

Returns the id property name.

#### Returns

`string`

"id".

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getIdProperty`](CheckTreeEditor.md#getidproperty)

***

### getIncludeColumns()

> `protected` **getIncludeColumns**(`include`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1174](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1174)

Collects the fields and referenced fields of all columns into the given map.

#### Parameters

##### include

Map to populate with column field names.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getIncludeColumns`](CheckTreeEditor.md#getincludecolumns)

***

### getIncludeDeletedToggle()

> `protected` **getIncludeDeletedToggle**(): `HTMLElement`

Defined in: [src/ui/datagrid/datagrid.tsx:553](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L553)

Returns the include-deleted toggle: the button of the toolbar, wherever it is placed, or the toggle
`GridUtils.addIncludeDeletedToggle` adds, for a grid that still creates that one.

#### Returns

`HTMLElement`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getIncludeDeletedToggle`](CheckTreeEditor.md#getincludedeletedtoggle)

***

### getInitialCollapse()

> `protected` **getInitialCollapse**(): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:247](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L247)

Returns the initial collapse state for tree rows.

#### Returns

`boolean`

True when collapsed.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getInitialCollapse`](CheckTreeEditor.md#getinitialcollapse)

***

### getInitialGridStyle()

> `protected` **getInitialGridStyle**(): [`GridStyle`](../enumerations/GridStyle.md)

Defined in: [src/ui/datagrid/datagrid.tsx:357](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L357)

What the grid hides of the look its theme gives to grids, so it looks more like a plain table, which is nothing
by default, so the grid looks as the theme says. It is called while the grid is being created, so it can only
use the options and static values.

#### Returns

[`GridStyle`](../enumerations/GridStyle.md)

The members of [GridStyle](../enumerations/GridStyle.md) to apply, combined, or null.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getInitialGridStyle`](CheckTreeEditor.md#getinitialgridstyle)

***

### getInitialTitle()

> `protected` **getInitialTitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:438](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L438)

Returns the initial title shown above the grid.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The title text, or null for no title.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getInitialTitle`](CheckTreeEditor.md#getinitialtitle)

***

### getIsActiveProperty()

> `protected` **getIsActiveProperty**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1928](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1928)

Returns the is-active property name for this grid.

#### Returns

`string`

The is-active property name.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getIsActiveProperty`](CheckTreeEditor.md#getisactiveproperty)

***

### getIsDeletedProperty()

> `protected` **getIsDeletedProperty**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1918](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1918)

Returns the is-deleted property name for this grid.

#### Returns

`string`

The is-deleted property name, or undefined.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getIsDeletedProperty`](CheckTreeEditor.md#getisdeletedproperty)

***

### getItemCssClass()

> `protected` **getItemCssClass**(`item`, `index`): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:635](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L635)

Returns the CSS class for a grid row based on its active/deleted state.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The row item.

##### index

`number`

The row index.

#### Returns

`string`

The CSS class name, or an empty string.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getItemCssClass`](CheckTreeEditor.md#getitemcssclass)

***

### getItemMetadata()

> `protected` **getItemMetadata**(`item`, `index`): `any`

Defined in: [src/ui/datagrid/datagrid.tsx:645](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L645)

Returns row metadata (e.g. CSS classes) for the given item.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The row item.

##### index

`number`

The row index.

#### Returns

`any`

Row metadata object.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getItemMetadata`](CheckTreeEditor.md#getitemmetadata)

***

### getItems()

> **getItems**(): [`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:843](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L843)

Returns the items currently displayed in the grid.

#### Returns

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>[]

The grid items.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getItems`](CheckTreeEditor.md#getitems)

***

### getItemText()

> `protected` **getItemText**(`ctx`): `FormatterResult`

Defined in: [src/ui/editors/checktreeeditor.tsx:493](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L493)

Returns the display text for an item.

#### Parameters

##### ctx

`FormatterContext`

The formatter context.

#### Returns

`FormatterResult`

The item text.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getItemText`](CheckTreeEditor.md#getitemtext)

***

### getItemType()

> `protected` **getItemType**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1481](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1481)

Returns the item type key for this grid.

#### Returns

`string`

The item type key.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getItemType`](CheckTreeEditor.md#getitemtype)

***

### getLocalTextDbPrefix()

> `protected` **getLocalTextDbPrefix**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1873](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1873)

Returns the local text database prefix for this grid.

#### Returns

`string`

The local text db prefix.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getLocalTextDbPrefix`](CheckTreeEditor.md#getlocaltextdbprefix)

***

### getLocalTextPrefix()

> `protected` **getLocalTextPrefix**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1889](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1889)

Returns the local text prefix for this grid.

#### Returns

`string`

The local text prefix, or undefined.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getLocalTextPrefix`](CheckTreeEditor.md#getlocaltextprefix)

***

### getLookupItems()

> `protected` **getLookupItems**(`lookup`): `TItem`[]

Defined in: [src/ui/editors/checktreeeditor.tsx:792](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L792)

#### Parameters

##### lookup

[`Lookup`](Lookup.md)\<`TItem`\>

#### Returns

`TItem`[]

***

### getLookupKey()

> `protected` **getLookupKey**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:726](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L726)

#### Returns

`string`

***

### getPagerOptions()

> `protected` **getPagerOptions**(): [`PagerOptions`](../interfaces/PagerOptions.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1328)

Returns the pager options for this grid.

#### Returns

[`PagerOptions`](../interfaces/PagerOptions.md)

Pager options.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPagerOptions`](CheckTreeEditor.md#getpageroptions)

***

### getPersistedSettings()

> `protected` **getPersistedSettings**(): [`PersistedGridSettings`](../interfaces/PersistedGridSettings.md) \| `Promise`\<[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:2110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2110)

Retrieves the persisted grid settings from storage.

#### Returns

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md) \| `Promise`\<[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)\>

The persisted settings, or a promise resolving to them.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPersistedSettings`](CheckTreeEditor.md#getpersistedsettings)

***

### getPersistenceKey()

> `protected` **getPersistenceKey**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:2083](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2083)

Returns the key used to store grid settings.

#### Returns

`string`

The persistence key.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPersistenceKey`](CheckTreeEditor.md#getpersistencekey)

***

### getPersistenceStorage()

> `protected` **getPersistenceStorage**(): [`SettingStorage`](../interfaces/SettingStorage.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2073](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2073)

Returns the storage used for grid persistence.

#### Returns

[`SettingStorage`](../interfaces/SettingStorage.md)

The persistence storage.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPersistenceStorage`](CheckTreeEditor.md#getpersistencestorage)

***

### getPrimaryEditLinkColumn()

> `protected` **getPrimaryEditLinkColumn**(`columns`): `Column`

Defined in: [src/ui/datagrid/datagrid.tsx:1669](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1669)

Returns the column whose edit link to the record of its row is shown as a link, when `getEditLinks` is
`"primary"`: the first visible one, in the order they are shown, so that another one takes its place when
it is hidden or moved. It is called again after the columns change. A column that is quiet by its
`EditLink` attribute is not one of them, while one that is a full link by it is, so that the ones after it
are quiet.

#### Parameters

##### columns

`Column`\<`any`\>[]

The visible columns with an edit link to the record of their row, which are not quiet by
their attribute, in the order shown.

#### Returns

`Column`

The primary column, or null for none.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPrimaryEditLinkColumn`](CheckTreeEditor.md#getprimaryeditlinkcolumn)

***

### getPropertyItems()

> `protected` **getPropertyItems**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Defined in: [src/ui/datagrid/datagrid.tsx:1562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1562)

Returns the property items for this grid.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The property items.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPropertyItems`](CheckTreeEditor.md#getpropertyitems)

***

### getPropertyItemsData()

> `protected` **getPropertyItemsData**(): [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1570](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1570)

Loads the property items data, either from script data or local items.

#### Returns

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

The property items data.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPropertyItemsData`](CheckTreeEditor.md#getpropertyitemsdata)

***

### getPropertyItemsDataAsync()

> `protected` **getPropertyItemsDataAsync**(): `Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:1596](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1596)

Asynchronously loads the property items data, which a grid that defers its initialization uses. A subclass that
gives its items by overriding only the sync [getPropertyItemsData](#getpropertyitemsdata), or [getPropertyItems](#getpropertyitems) without a
script to load, gets them here too, as the sync loader would.

#### Returns

`Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

A promise resolving to the property items data.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getPropertyItemsDataAsync`](CheckTreeEditor.md#getpropertyitemsdataasync)

***

### getQuickFilters()

> `protected` **getQuickFilters**(): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:492](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L492)

Returns the quick filter definitions derived from the grid columns.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>[]

Quick filter definitions for columns marked as quick filters.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getQuickFilters`](CheckTreeEditor.md#getquickfilters)

***

### getQuickSearchFields()

> `protected` **getQuickSearchFields**(): [`QuickSearchField`](../interfaces/QuickSearchField.md)[]

Defined in: [src/ui/datagrid/datagrid.tsx:562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L562)

Returns the quick search fields available for this grid.

#### Returns

[`QuickSearchField`](../interfaces/QuickSearchField.md)[]

The quick search fields, or null for none.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getQuickSearchFields`](CheckTreeEditor.md#getquicksearchfields)

***

### getRecordNavigationSource()

> `protected` **getRecordNavigationSource**(): [`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

Defined in: [src/ui/datagrid/datagrid.tsx:934](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L934)

Returns what the dialogs the grid opens for its records step through with their previous and next record
buttons, see `EntityDialog.navigationSource`: the grid itself by default. A grid that returns null has dialogs
without these buttons.

#### Returns

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getRecordNavigationSource`](CheckTreeEditor.md#getrecordnavigationsource)

***

### getRecordPosition()

> **getRecordPosition**(`entityId`): [`RecordPosition`](../interfaces/RecordPosition.md)

Defined in: [src/ui/datagrid/datagrid.tsx:969](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L969)

Returns where the record with the ID is in the list, or null when it is not in the list, or the list can't be
stepped through now.

#### Parameters

##### entityId

`any`

The ID of the record.

#### Returns

[`RecordPosition`](../interfaces/RecordPosition.md)

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getRecordPosition`](CheckTreeEditor.md#getrecordposition)

***

### getRecordViews()

> **getRecordViews**(): [`RecordViewInfo`](../interfaces/RecordViewInfo.md)[]

Defined in: [src/ui/datagrid/datagrid.tsx:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L302)

Returns the record views that the columns class of the grid has as a whole, e.g. a card view that is an
alternate view of its rows, from the `RecordViewTypeAttribute`s on the class, which the mixins of the grid read to
create the views, e.g. `CardViewMixin` of Serenity.Pro.Extensions. The ones of a property are on its column.

#### Returns

[`RecordViewInfo`](../interfaces/RecordViewInfo.md)[]

The record views, an empty list when there are none.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getRecordViews`](CheckTreeEditor.md#getrecordviews)

***

### getRowDefinition()

> `protected` **getRowDefinition**(): [`IRowDefinition`](../interfaces/IRowDefinition.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1863](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1863)

Returns the row definition for this grid.

#### Returns

[`IRowDefinition`](../interfaces/IRowDefinition.md)

The row definition, or null for none.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getRowDefinition`](CheckTreeEditor.md#getrowdefinition)

***

### getSelectAllText()

> `protected` **getSelectAllText**(): `string`

Defined in: [src/ui/editors/checktreeeditor.tsx:747](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L747)

Returns the text for the select-all button.

#### Returns

`string`

The select-all text.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`getSelectAllText`](CheckTreeEditor.md#getselectalltext)

***

### getSlickOptions()

> `protected` **getSlickOptions**(): `GridOptions`

Defined in: [src/ui/editors/checktreeeditor.tsx:501](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L501)

Returns the grid options for the editor.

#### Returns

`GridOptions`

Grid options.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getSlickOptions`](CheckTreeEditor.md#getslickoptions)

***

### getTitle()

> **getTitle**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1396](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1396)

Returns the current grid title text.

#### Returns

`string`

The title text, or null if no title is set.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getTitle`](CheckTreeEditor.md#gettitle)

***

### getTreeItems()

> `protected` **getTreeItems**(): `object`[]

Defined in: [src/ui/editors/checktreeeditor.tsx:796](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L796)

Returns the tree items to display.

#### Returns

`object`[]

The tree items.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`getTreeItems`](CheckTreeEditor.md#gettreeitems)

***

### getView()

> **getView**(): [`IRemoteView`](../interfaces/IRemoteView.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:2397](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2397)

Returns the remote view used for paging and server communication.

#### Returns

[`IRemoteView`](../interfaces/IRemoteView.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The remote view instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getView`](CheckTreeEditor.md#getview)

***

### getViewOptions()

> `protected` **getViewOptions**(): [`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)\<`any`\>

Defined in: [src/ui/datagrid/datagrid.tsx:1347](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1347)

Returns the remote view options for this grid.

#### Returns

[`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)\<`any`\>

Remote view options.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getViewOptions`](CheckTreeEditor.md#getviewoptions)

***

### gridPersistenceFlags()

> `protected` **gridPersistenceFlags**(): [`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2100)

Returns the default persistence flags for this grid. Restore options apply to automatic storage restores.

#### Returns

[`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Grid persistence flags.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`gridPersistenceFlags`](CheckTreeEditor.md#gridpersistenceflags)

***

### handleGridClick()

> `protected` **handleGridClick**(`e`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:868](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L868)

Handles grid cell click events by delegating to onClick.

#### Parameters

##### e

`CellMouseEvent`

Cell mouse event.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleGridClick`](CheckTreeEditor.md#handlegridclick)

***

### handleGridColumnsReordered()

> `protected` **handleGridColumnsReordered**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:883](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L883)

Persists settings when columns are reordered.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleGridColumnsReordered`](CheckTreeEditor.md#handlegridcolumnsreordered)

***

### handleGridColumnsResized()

> `protected` **handleGridColumnsResized**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:890](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L890)

Persists settings when columns are resized.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleGridColumnsResized`](CheckTreeEditor.md#handlegridcolumnsresized)

***

### handleGridKeyDown()

> `protected` **handleGridKeyDown**(`e`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:876](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L876)

Handles grid key down events by delegating to onKeyDown.

#### Parameters

##### e

`CellKeyboardEvent`

Cell keyboard event.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleGridKeyDown`](CheckTreeEditor.md#handlegridkeydown)

***

### handleGridSort()

> `protected` **handleGridSort**(`e`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:859](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L859)

Handles grid sort events by applying the sort and persisting settings.

#### Parameters

##### e

`GridSortEvent`

Grid sort event.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleGridSort`](CheckTreeEditor.md#handlegridsort)

***

### handleViewFilter()

> `protected` **handleViewFilter**(`item`): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1118)

Filters a view item, notifying the onFiltering subscribers.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item to filter.

#### Returns

`boolean`

True when the item matches.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleViewFilter`](CheckTreeEditor.md#handleviewfilter)

***

### handleViewProcessData()

> `protected` **handleViewProcessData**(`response`): [`ListResponse`](../interfaces/ListResponse.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:1132](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1132)

Processes a list response, notifying the onProcessData subscribers.

#### Parameters

##### response

[`ListResponse`](../interfaces/ListResponse.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The list response.

#### Returns

[`ListResponse`](../interfaces/ListResponse.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The processed response.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleViewProcessData`](CheckTreeEditor.md#handleviewprocessdata)

***

### handleViewSubmit()

> `protected` **handleViewSubmit**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1143)

Handles view submission, notifying the onSubmitting subscribers.

#### Returns

`boolean`

True when the submit should proceed.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`handleViewSubmit`](CheckTreeEditor.md#handleviewsubmit)

***

### hideRefreshWithPager()

> `protected` **hideRefreshWithPager**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1387](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1387)

Whether the grid hides the refresh button of its toolbar, as its pager has a reload button that does the same:
its `hideRefreshWithPager` option, or `DataGrid.defaultOptions.hideRefreshWithPager`, for a grid that uses a
pager. The button is hidden through the toolbar, see `Toolbar.setActionHidden`, with the reason `"pager"`,
and shown again once the pager is created, if it has no reload button, e.g. with `showReload: false`.

#### Returns

`boolean`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`hideRefreshWithPager`](CheckTreeEditor.md#hiderefreshwithpager)

***

### init()

> **init**(): `this`

Defined in: [src/ui/widgets/widget.ts:375](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L375)

Initializes the widget: one that defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)) starts it, and it may end
later, see [initAsync](#initasync); others are initialized by their constructors already.

#### Returns

`this`

This widget instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`init`](CheckTreeEditor.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`CheckLookupEditor`\<`TItem`, `P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`CheckLookupEditor`\<`TItem`, `P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initAsync`](CheckTreeEditor.md#initasync)

***

### initializeFilterBar()

> `protected` **initializeFilterBar**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:728](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L728)

Initializes the filter bar store with the filterable columns.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initializeFilterBar`](CheckTreeEditor.md#initializefilterbar)

***

### initialPopulate()

> `protected` **initialPopulate**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:698](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L698)

Performs the initial data population, optionally waiting until visible.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initialPopulate`](CheckTreeEditor.md#initialpopulate)

***

### initNow()

> `protected` **initNow**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L146)

Starts the initialization of a widget that defers it, if it hasn't started, and tells whether it is
initialized now, e.g. as it had nothing to wait for. A method that needs the widget initialized waits for
[initAsync](#initasync) when it is not, e.g. `if (!this.initNow()) return void this.initAsync().then(...)`.

#### Returns

`boolean`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initNow`](CheckTreeEditor.md#initnow)

***

### initRowSelector()

> `protected` **initRowSelector**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:323](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L323)

Creates the row selection mixin of the grid when its columns have the column of the check boxes that
select the rows, which a columns class gets with a `RowSelectionColumn` attribute of the server, so
that a page does not have to create the mixin, nor add the column itself. The mixin keeps itself in a
registry of its own, so a page that created one already keeps it, and the grid does not hold it.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initRowSelector`](CheckTreeEditor.md#initrowselector)

***

### initSleekGrid()

> `protected` **initSleekGrid**(): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:204](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L204)

Initializes the grid with tree-specific styling.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`initSleekGrid`](CheckTreeEditor.md#initsleekgrid)

***

### internalRefresh()

> `protected` **internalRefresh**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1808](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1808)

Performs the actual data refresh by populating the view.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`internalRefresh`](CheckTreeEditor.md#internalrefresh)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`internalRenderContents`](CheckTreeEditor.md#internalrendercontents)

***

### invokeSubmitHandlers()

> `protected` **invokeSubmitHandlers**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2053](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2053)

Invokes the quick filter submit handlers with the current view params.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`invokeSubmitHandlers`](CheckTreeEditor.md#invokesubmithandlers)

***

### isQuietEditLinkColumn()

> `protected` **isQuietEditLinkColumn**(`column`): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1678](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1678)

Tells whether the edit link of a column is a quiet one: as its `EditLink` attribute says when it sets
`Quiet`, and otherwise when it links to the record of its row and is not the primary one, see `getEditLinks`.

#### Parameters

##### column

`Column`

The column.

#### Returns

`boolean`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`isQuietEditLinkColumn`](CheckTreeEditor.md#isquieteditlinkcolumn)

***

### isThreeStateHierarchy()

> `protected` **isThreeStateHierarchy**(): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:197](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L197)

Whether the tree uses a three-state hierarchy.

#### Returns

`boolean`

True when three-state.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`isThreeStateHierarchy`](CheckTreeEditor.md#isthreestatehierarchy)

***

### itemAt()

> **itemAt**(`row`): [`CheckTreeItem`](../interfaces/CheckTreeItem.md)

Defined in: [src/ui/datagrid/datagrid.tsx:818](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L818)

Returns the item at the given row index.

#### Parameters

##### row

`number`

Row index.

#### Returns

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item at that row.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`itemAt`](CheckTreeEditor.md#itemat)

***

### itemId()

> **itemId**(`item`): `any`

Defined in: [src/ui/datagrid/datagrid.tsx:827](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L827)

Returns the id of the given item using the grid id property.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item.

#### Returns

`any`

The item id.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`itemId`](CheckTreeEditor.md#itemid)

***

### itemLink()

> `protected` **itemLink**(`itemType?`, `idField?`, `text?`, `cssClass?`, `encode?`): [`Format`](../type-aliases/Format.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:1494](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1494)

Creates a formatter that renders a link to an item.

#### Parameters

##### itemType?

`string`

Item type key; defaults to the grid item type.

##### idField?

`string`

Id field name; defaults to the grid id property.

##### text?

[`Format`](../type-aliases/Format.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Optional text formatter.

##### cssClass?

(`ctx`) => `string`

Optional CSS class formatter.

##### encode?

`boolean` = `true`

Whether to HTML-encode the link text.

#### Returns

[`Format`](../type-aliases/Format.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

A formatter function.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`itemLink`](CheckTreeEditor.md#itemlink)

***

### itemSelectedChanged()

> `protected` **itemSelectedChanged**(`item`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:182](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L182)

Hook invoked when an item's selection changes.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`itemSelectedChanged`](CheckTreeEditor.md#itemselectedchanged)

***

### layout()

> `protected` **layout**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:407](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L407)

Recalculates the grid layout, handling responsive height behavior. On a screen narrower than 768 pixels, a grid
that [useNarrowAutoHeight](#usenarrowautoheight) says so is as high as its rows, unless its view can't be, i.e. one that has a row
for each row of the server and loads the ones in the viewport, which says so with a `supportsAutoHeight` property
that is false, as all its rows would be in view and loaded. Such a grid gets the `s-narrow-fixed-height` class
instead, which gives it a height of its own, so it scrolls.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`layout`](CheckTreeEditor.md#layout)

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`legacyTemplateRender`](CheckTreeEditor.md#legacytemplaterender)

***

### markupReady()

> `protected` **markupReady**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1250](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1250)

Hook invoked when the grid markup is ready after data changes.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`markupReady`](CheckTreeEditor.md#markupready)

***

### moveSelectedUp()

> `protected` **moveSelectedUp**(): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:812](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L812)

Whether selected items should be moved to the top.

#### Returns

`boolean`

True when moving selected items up.

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`moveSelectedUp`](CheckTreeEditor.md#moveselectedup)

***

### onClick()

> `protected` **onClick**(`e`, `row`, `cell`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:273](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L273)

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

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onClick`](CheckTreeEditor.md#onclick)

***

### onKeyDown()

> `protected` **onKeyDown**(`e`, `row`, `cell`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1090](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1090)

Handles a key pressed in the grid, before the grid itself does. Does nothing by default; a grid that
handles a key calls `preventDefault()` and `stopImmediatePropagation()` on the event, so the grid leaves it.

#### Parameters

##### e

`CellKeyboardEvent`

Cell keyboard event, which tells the key and the active cell.

##### row

`number`

Row index of the active cell, if any.

##### cell

`number`

Cell index of the active cell, if any.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onKeyDown`](CheckTreeEditor.md#onkeydown)

***

### onViewFilter()

> `protected` **onViewFilter**(`item`): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:806](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L806)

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

### onViewProcessData()

> `protected` **onViewProcessData**(`response`): [`ListResponse`](../interfaces/ListResponse.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

Defined in: [src/ui/editors/checktreeeditor.tsx:256](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L256)

Processes the list response, setting tree indents.

#### Parameters

##### response

[`ListResponse`](../interfaces/ListResponse.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The list response.

#### Returns

[`ListResponse`](../interfaces/ListResponse.md)\<[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>\>

The processed response.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onViewProcessData`](CheckTreeEditor.md#onviewprocessdata)

***

### onViewSubmit()

> `protected` **onViewSubmit**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1238)

Hook invoked before the view submits; prepares parameters and checks loadability.

#### Returns

`boolean`

True when the view can load.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`onViewSubmit`](CheckTreeEditor.md#onviewsubmit)

***

### persistenceLock()

> **persistenceLock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2262](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2262)

Increments the persistence lock, preventing settings from being persisted.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`persistenceLock`](CheckTreeEditor.md#persistencelock)

***

### persistenceUnlock()

> **persistenceUnlock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2269](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2269)

Decrements the persistence lock.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`persistenceUnlock`](CheckTreeEditor.md#persistenceunlock)

***

### persistSettings()

> **persistSettings**(`flags?`): `void` \| `Promise`\<`void`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2278](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2278)

Persists the current grid settings to storage.

#### Parameters

##### flags?

[`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Optional persistence flags.

#### Returns

`void` \| `Promise`\<`void`\>

Void or a promise that resolves when the write completes.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`persistSettings`](CheckTreeEditor.md#persistsettings)

***

### placeTitle()

> `protected` **placeTitle**(`title`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1409](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1409)

Places the title element of the grid when it is created: inside the grid, before its other contents, or where
the titleElement option says.

#### Parameters

##### title

`HTMLElement`

The title element, `div.grid-title`.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`placeTitle`](CheckTreeEditor.md#placetitle)

***

### populateLock()

> `protected` **populateLock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1737](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1737)

Locks the view against population.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`populateLock`](CheckTreeEditor.md#populatelock)

***

### populateUnlock()

> `protected` **populateUnlock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1744](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1744)

Unlocks the view population.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`populateUnlock`](CheckTreeEditor.md#populateunlock)

***

### populateWhenVisible()

> `protected` **populateWhenVisible**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1307](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1307)

Whether the grid should wait until visible before populating data.

#### Returns

`boolean`

True when population waits for visibility.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`populateWhenVisible`](CheckTreeEditor.md#populatewhenvisible)

***

### postProcessColumns()

> `protected` **postProcessColumns**(`columns`): `Column`\<`any`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:658](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L658)

Applies defaults and width adjustments to the given columns.

#### Parameters

##### columns

`Column`\<`any`\>[]

Columns to post-process.

#### Returns

`Column`\<`any`\>[]

The processed columns.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`postProcessColumns`](CheckTreeEditor.md#postprocesscolumns)

***

### prepareSubmit()

> **prepareSubmit**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1766](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1766)

Prepares submit arguments in this.view.params by calling this.view.onSubmit if available, or this.handleViewSubmit if not.
Note that if getGridCanLoad returns false, the prepared arguments might be in an incomplete state.

#### Returns

`boolean`

True when the submit should proceed.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`prepareSubmit`](CheckTreeEditor.md#preparesubmit)

***

### propertyItemsReady()

> `protected` **propertyItemsReady**(`itemsData`): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/datagrid/datagrid.tsx:238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L238)

Called once property items are available; creates the grid, filter bar,
pager, quick filters, and restores persisted settings.

#### Parameters

##### itemsData

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Property items and additional items for the grid.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`propertyItemsReady`](CheckTreeEditor.md#propertyitemsready)

***

### propertyItemsToColumns()

> `protected` **propertyItemsToColumns**(`propertyItems`): `Column`\<`any`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:1705](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1705)

Converts property items to grid columns, wrapping edit-link columns.

#### Parameters

##### propertyItems

[`PropertyItem`](../interfaces/PropertyItem.md)[]

Property items to convert.

#### Returns

`Column`\<`any`\>[]

The grid columns.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`propertyItemsToColumns`](CheckTreeEditor.md#propertyitemstocolumns)

***

### quickFilterChange()

> `protected` **quickFilterChange**(`e`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2063](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2063)

Handles quick filter changes by persisting settings and refreshing.

#### Parameters

##### e

`Event`

Change event.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`quickFilterChange`](CheckTreeEditor.md#quickfilterchange)

***

### refresh()

> **refresh**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1778](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1778)

Refreshes the grid data, waiting for visibility if configured to do so.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`refresh`](CheckTreeEditor.md#refresh)

***

### refreshIfNeeded()

> `protected` **refreshIfNeeded**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1798](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1798)

Refreshes the grid if a refresh was requested while hidden.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`refreshIfNeeded`](CheckTreeEditor.md#refreshifneeded)

***

### render()

> **render**(): `any`

Defined in: [src/ui/widgets/widget.ts:449](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L449)

Returns the main element for this widget or the document fragment.
As widgets may get their elements from props unlike regular JSX widgets, 
this method should not be overridden. Override renderContents() instead.

#### Returns

`any`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`render`](CheckTreeEditor.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/widgets/widget.ts:477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L477)

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`renderContents`](CheckTreeEditor.md#rendercontents)

***

### resetSettings()

> **resetSettings**(): `void` \| `Promise`\<`void`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2297](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2297)

Resets the grid to its initial settings, the ones it had before its saved settings were restored, e.g. its
columns, their widths, the sorting, the quick filters with their initial values, the filters and the quick search,
and deletes its saved settings, so that they are not restored the next time, and loads its rows again.

#### Returns

`void` \| `Promise`\<`void`\>

Void or a promise that resolves when the saved settings are deleted.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`resetSettings`](CheckTreeEditor.md#resetsettings)

***

### resizeCanvas()

> `protected` **resizeCanvas**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1942](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1942)

Resizes the underlying grid canvas.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`resizeCanvas`](CheckTreeEditor.md#resizecanvas)

***

### restoreSettings()

> `protected` **restoreSettings**(`settings?`, `flags?`): `void` \| `Promise`\<`void`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2135](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2135)

Restores grid settings from the given settings or from storage.

#### Parameters

##### settings?

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

Optional settings to restore; defaults to persisted settings.

##### flags?

[`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Optional flags; storage restores show new visible columns and reset the layout on a revision mismatch unless restoreOptions say otherwise.

#### Returns

`void` \| `Promise`\<`void`\>

Void or a promise that resolves when restoration completes.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`restoreSettings`](CheckTreeEditor.md#restoresettings)

***

### restoreSettingsFrom()

> `protected` **restoreSettingsFrom**(`settings`, `flags?`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2171](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2171)

Restores grid state from a persisted settings snapshot.

#### Parameters

##### settings

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)

The settings to restore.

##### flags?

[`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Optional flags; direct restores keep the snapshot as is unless restoreOptions say otherwise.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`restoreSettingsFrom`](CheckTreeEditor.md#restoresettingsfrom)

***

### rowCount()

> **rowCount**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:835](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L835)

Returns the number of rows in the grid.

#### Returns

`number`

The row count.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`rowCount`](CheckTreeEditor.md#rowcount)

***

### set\_cascadeField()

> `protected` **set\_cascadeField**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:878](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L878)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:853](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L853)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:900](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L900)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:926](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L926)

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

Defined in: [src/ui/editors/checktreeeditor.tsx:948](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L948)

Sets the filter value and refreshes items.

#### Parameters

##### value

`any`

The filter value to set.

#### Returns

`void`

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L562)

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`set_readOnly`](CheckTreeEditor.md#set_readonly)

***

### setAllSubTreeSelected()

> `protected` **setAllSubTreeSelected**(`item`, `selected`): `boolean`

Defined in: [src/ui/editors/checktreeeditor.tsx:380](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L380)

Sets the selection state of all descendants of an item.

#### Parameters

##### item

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)

The item.

##### selected

`boolean`

The selection state.

#### Returns

`boolean`

True when any item changed.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setAllSubTreeSelected`](CheckTreeEditor.md#setallsubtreeselected)

***

### setCascadeFrom()

> `protected` **setCascadeFrom**(`value`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:832](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L832)

#### Parameters

##### value

`string`

#### Returns

`void`

***

### setCriteriaParameter()

> `protected` **setCriteriaParameter**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1192](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1192)

Sets the Criteria view parameter from the active filter store criteria.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setCriteriaParameter`](CheckTreeEditor.md#setcriteriaparameter)

***

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L143)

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

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setEditValue`](CheckTreeEditor.md#seteditvalue)

***

### setEquality()

> `protected` **setEquality**(`field`, `value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1207](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1207)

Sets an equality filter on the view parameters.

#### Parameters

##### field

`string`

Field name.

##### value

`any`

Equality value.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setEquality`](CheckTreeEditor.md#setequality)

***

### setGridStyle()

> **setGridStyle**(`style`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:369](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L369)

Sets what the grid hides of the look its theme gives to grids, which a grid does at its creation from
[getInitialGridStyle](#getinitialgridstyle). It adds or removes the `slick-no-odd-even`, `slick-no-cell-border` and `slick-no-header-chrome`
classes of the grid's element, which set the `--s-stripes`, `--s-cell-borders` and `--s-header-chrome` variables
to 0, so the theme decides for the others.

#### Parameters

##### style

[`GridStyle`](../enumerations/GridStyle.md)

The members of [GridStyle](../enumerations/GridStyle.md) to apply, combined, or null for the look of the theme. A number
given as text, as an enum editor stores it, is accepted.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setGridStyle`](CheckTreeEditor.md#setgridstyle)

***

### setIncludeColumnsParameter()

> `protected` **setIncludeColumnsParameter**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1214](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1214)

Sets the IncludeColumns view parameter from the grid columns.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setIncludeColumnsParameter`](CheckTreeEditor.md#setincludecolumnsparameter)

***

### setInitialSortOrder()

> `protected` **setInitialSortOrder**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:790](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L790)

Applies the default sort order to the grid and view.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setInitialSortOrder`](CheckTreeEditor.md#setinitialsortorder)

***

### setItems()

> **setItems**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:851](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L851)

Sets the items displayed in the grid.

#### Parameters

##### value

[`CheckTreeItem`](../interfaces/CheckTreeItem.md)\<`TItem`\>[]

The items to display.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setItems`](CheckTreeEditor.md#setitems)

***

### setSubtitle()

> **setSubtitle**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1454](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1454)

Sets a short subtitle under the title of the grid, e.g. the counts of its records. It is a `div.subtitle-text`
inside the title element, so it goes where the title goes, e.g. the header of the page, see
pageHeaderPlacement. A grid without a title shows it once it has one.

#### Parameters

##### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null or an empty string to remove it.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setSubtitle`](CheckTreeEditor.md#setsubtitle)

***

### setTitle()

> **setTitle**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1427](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1427)

Sets the grid title text, creating or removing the title element as needed.

#### Parameters

##### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

The title text, or null to remove the title.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setTitle`](CheckTreeEditor.md#settitle)

***

### setViewParams()

> `protected` **setViewParams**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1227)

Prepares all view parameters and notifies the onSetViewParams subscribers.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`setViewParams`](CheckTreeEditor.md#setviewparams)

***

### sortItems()

> `protected` **sortItems**(): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:512](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L512)

Sorts items, moving selected items to the top.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`sortItems`](CheckTreeEditor.md#sortitems)

***

### subDialogDataChange()

> `protected` **subDialogDataChange**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1949](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1949)

Refreshes the grid when a sub-dialog reports a data change.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`subDialogDataChange`](CheckTreeEditor.md#subdialogdatachange)

***

### subscribeRecordsChanged()

> **subscribeRecordsChanged**(`handler`): () => `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1030](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1030)

Calls the handler whenever the records of the list change, e.g. when it is loaded again, so that the dialog
shows where its record is now. Optional.

#### Parameters

##### handler

() => `void`

The handler.

#### Returns

A function that stops calling it.

> (): `void`

##### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`subscribeRecordsChanged`](CheckTreeEditor.md#subscriberecordschanged)

***

### syncOrAsyncThen()

> `protected` **syncOrAsyncThen**\<`T`\>(`syncMethod`, `asyncMethod`, `then`): `void`

Defined in: [src/ui/widgets/widget.ts:514](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L514)

Runs a method synchronously or asynchronously depending on the widget's
`useAsync` flag, then invokes a continuation.

#### Type Parameters

##### T

`T`

#### Parameters

##### syncMethod

() => `T`

The synchronous method to run.

##### asyncMethod

() => `PromiseLike`\<`T`\>

The asynchronous method to run.

##### then

(`v`) => `void`

The continuation invoked with the result.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`syncOrAsyncThen`](CheckTreeEditor.md#syncorasyncthen)

***

### tryFindQuickFilter()

> `protected` **tryFindQuickFilter**\<`TWidget`\>(`type`, `field`): `TWidget`

Defined in: [src/ui/datagrid/datagrid.tsx:531](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L531)

Tries to find a quick filter widget by field name.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### type

(...`args`) => `TWidget`

Widget constructor type.

##### field

`string`

Field name of the quick filter.

#### Returns

`TWidget`

The widget instance, or null if not found.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`tryFindQuickFilter`](CheckTreeEditor.md#tryfindquickfilter)

***

### updateFlags()

> `protected` **updateFlags**(): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L328)

Updates the selection flags for all items.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`updateFlags`](CheckTreeEditor.md#updateflags)

***

### updateInterface()

> **updateInterface**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1855](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1855)

Updates the toolbar interface to reflect the current grid state.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`updateInterface`](CheckTreeEditor.md#updateinterface)

***

### updateItems()

> `protected` **updateItems**(): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:721](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L721)

Loads the tree items into the view.

#### Returns

`void`

#### Overrides

[`CheckTreeEditor`](CheckTreeEditor.md).[`updateItems`](CheckTreeEditor.md#updateitems)

***

### updateSelectAll()

> `protected` **updateSelectAll**(): `void`

Defined in: [src/ui/editors/checktreeeditor.tsx:319](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L319)

Updates the select-all button state.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`updateSelectAll`](CheckTreeEditor.md#updateselectall)

***

### ~~useAsync()~~

> `protected` **useAsync**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:347](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L347)

Whether the grid should load property items asynchronously.

#### Returns

`boolean`

True when async loading is used; false by default.

#### Deprecated

Defer the initialization instead, see [Widget.isDeferredInit](Widget.md#isdeferredinit), which loads them asynchronously and waits for
them.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`useAsync`](CheckTreeEditor.md#useasync)

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`useIdPrefix`](CheckTreeEditor.md#useidprefix)

***

### useLayoutTimer()

> `protected` **useLayoutTimer**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:387](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L387)

Whether the grid should use the layout timer for responsive resizing.

#### Returns

`boolean`

True when the layout timer is used.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`useLayoutTimer`](CheckTreeEditor.md#uselayouttimer)

***

### useNarrowAutoHeight()

> `protected` **useNarrowAutoHeight**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:396](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L396)

Whether the grid is as high as its rows on a narrow screen, so the page scrolls instead of the grid, which a grid
with the `responsive-height` class is, e.g. of a full height grid page. See [layout](#layout).

#### Returns

`boolean`

True for the auto height on a narrow screen.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`useNarrowAutoHeight`](CheckTreeEditor.md#usenarrowautoheight)

***

### usePager()

> `protected` **usePager**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1288](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1288)

Whether the grid should render a pager.

#### Returns

`boolean`

True when paging is enabled.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`usePager`](CheckTreeEditor.md#usepager)

***

### viewDataChanged()

> `protected` **viewDataChanged**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1096](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1096)

Handles view data changes by notifying subscribers and relaying out.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`viewDataChanged`](CheckTreeEditor.md#viewdatachanged)

***

### wrapFormatterWithEditLink()

> `protected` **wrapFormatterWithEditLink**(`column`, `item`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1624](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1624)

Wraps a column formatter with an edit link formatter.

#### Parameters

##### column

`Column`

Column to wrap.

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

Property item describing the edit link.

#### Returns

`void`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`wrapFormatterWithEditLink`](CheckTreeEditor.md#wrapformatterwitheditlink)

***

### create()

> `static` **create**\<`TWidget`, `P`\>(`params`): `TWidget`

Defined in: [src/ui/widgets/widget.ts:333](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L333)

Creates a widget instance from the given params, appending its element to
the container and invoking the init/init callbacks.

#### Type Parameters

##### TWidget

`TWidget` *extends* [`Widget`](Widget.md)\<`P`\>

##### P

`P`

#### Parameters

##### params

[`CreateWidgetParams`](../interfaces/CreateWidgetParams.md)\<`TWidget`, `P`\>

The widget creation params.

#### Returns

`TWidget`

The created widget instance.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`create`](CheckTreeEditor.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLDivElement`

Defined in: [src/ui/editors/checktreeeditor.tsx:53](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/checktreeeditor.tsx#L53)

Creates the default div element for the check tree editor.

#### Returns

`HTMLDivElement`

The div element.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`createDefaultElement`](CheckTreeEditor.md#createdefaultelement)

***

### getWidgetName()

> `static` **getWidgetName**(`type`): `string`

Defined in: [src/ui/widgets/widget.ts:256](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L256)

Returns the widget name for a type, used for association and unique names.

#### Parameters

##### type

`Function`

The widget type.

#### Returns

`string`

The widget name.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`getWidgetName`](CheckTreeEditor.md#getwidgetname)

***

### isDeferredInit()

> `static` **isDeferredInit**(`type`, `requested?`): `boolean`

Defined in: [src/ui/widgets/widget.ts:118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L118)

Gets whether a widget of a type defers its initialization to [deferredInit](#deferredinit), which [init](#init) or
[initAsync](#initasync) runs once all the constructors are done, and which may wait. It is as the DeferInitAttribute
(see Attributes.deferInit) of the type or a base class says, `true` for a class that overrides
[deferredInit](#deferredinit), else as [defaultDeferInit](Widget.md#defaultdeferinit) says. It throws when the type and its base classes say
conflicting things, e.g. a class has `false` but overrides [deferredInit](#deferredinit).

#### Parameters

##### type

`Function`

The widget type.

##### requested?

`boolean`

Whether the creator of the widget asks for it, see WidgetProps.deferInit, which counts
only for a class whose own attribute says `"optional"`.

#### Returns

`boolean`

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`isDeferredInit`](CheckTreeEditor.md#isdeferredinit)

***

### propertyItemToQuickFilter()

> `static` **propertyItemToQuickFilter**(`item`): [`QuickFilter`](../interfaces/QuickFilter.md)\<`any`, `any`\>

Defined in: [src/ui/datagrid/datagrid.tsx:507](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L507)

Converts a property item to a quick filter definition.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

Property item to convert.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<`any`, `any`\>

The quick filter definition, or null if not applicable.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`propertyItemToQuickFilter`](CheckTreeEditor.md#propertyitemtoquickfilter)

***

### registerClass()

> `protected` `static` **registerClass**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

Defined in: [src/ui/widgets/widget.ts:538](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L538)

Registers this type as a class with the given type name.

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

The type name to register.

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

Optional interfaces and attributes.

#### Returns

[`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

The class type info.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`registerClass`](CheckTreeEditor.md#registerclass)

***

### registerEditor()

> `protected` `static` **registerEditor**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

Defined in: [src/ui/widgets/widget.ts:553](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L553)

Registers this type as an editor with the given type name.

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

The type name to register.

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

Optional interfaces and attributes.

#### Returns

[`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

The editor type info.

#### Inherited from

[`CheckTreeEditor`](CheckTreeEditor.md).[`registerEditor`](CheckTreeEditor.md#registereditor)
