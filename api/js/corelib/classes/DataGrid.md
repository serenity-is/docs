[@serenity-is/corelib](../README.md) / DataGrid

# Class: DataGrid\<TItem, P\>

Defined in: [src/ui/datagrid/datagrid.tsx:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L61)

Base data grid widget that renders tabular data using SleekGrid, with
support for columns, sorting, filtering, quick filters, paging, persistence,
and toolbar integration.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Extended by

- [`EntityGrid`](EntityGrid.md)
- [`CheckTreeEditor`](CheckTreeEditor.md)

## Type Parameters

### TItem

`TItem`

Row type displayed in the grid.

### P

`P` = [`DataGridOptions`](../interfaces/DataGridOptions.md)

Widget props type.

## Implements

- [`IDataGrid`](../interfaces/IDataGrid.md)
- [`IReadOnly`](IReadOnly.md)
- [`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

## Constructors

### Constructor

> **new DataGrid**\<`TItem`, `P`\>(`props`): `DataGrid`\<`TItem`, `P`\>

Defined in: [src/ui/datagrid/datagrid.tsx:160](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L160)

Creates a data grid widget.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to the base widget.

#### Returns

`DataGrid`\<`TItem`, `P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L98)

The DOM node this widget is bound to.

#### Inherited from

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### filterBar

> `protected` **filterBar**: [`FilterDisplayBar`](FilterDisplayBar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L80)

The advanced filter bar widget.

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`Widget`](Widget.md).[`idPrefix`](Widget.md#idprefix)

***

### onAfterInit

> `readonly` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:140](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L140)

Raised after this grid is initialized.

***

### onCanSubmit

> `readonly` **onCanSubmit**: [`PubSub`](PubSub.md)\<[`DataGridSubmitEvent`](../interfaces/DataGridSubmitEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:142](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L142)

Raised to determine whether the grid can submit its view.

***

### onDataChanged

> `readonly` **onDataChanged**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:144](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L144)

Raised when the grid data changes.

***

### onFiltering

> `readonly` **onFiltering**: [`PubSub`](PubSub.md)\<[`DataGridFilteringEvent`](../interfaces/DataGridFilteringEvent.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L146)

Raised while filtering items in the view.

***

### onPersistence

> `readonly` **onPersistence**: [`PubSub`](PubSub.md)\<[`DataGridPersistenceEvent`](../interfaces/DataGridPersistenceEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:148](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L148)

Raised before/after persisting or restoring grid settings.

***

### onProcessData

> `readonly` **onProcessData**: [`PubSub`](PubSub.md)\<[`DataGridProcessEvent`](../interfaces/DataGridProcessEvent.md)\<`TItem`\>\>

Defined in: [src/ui/datagrid/datagrid.tsx:150](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L150)

Raised when the view processes a list response.

***

### onSetViewParams

> `readonly` **onSetViewParams**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:154](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L154)

Raised after view parameters are prepared for submission.

***

### onSubmitting

> `readonly` **onSubmitting**: [`PubSub`](PubSub.md)\<[`DataGridSubmitEvent`](../interfaces/DataGridSubmitEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:152](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L152)

Raised to determine whether the view submit should proceed.

***

### openDialogsAsPanel

> **openDialogsAsPanel**: `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:95](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L95)

Whether dialogs opened from this grid should be shown as panels.

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`Widget`](Widget.md).[`options`](Widget.md#options)

***

### propertyItemsData

> `protected` **propertyItemsData**: [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Defined in: [src/ui/datagrid/datagrid.tsx:88](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L88)

The property items data for this grid.

***

### quickFiltersBar

> `protected` **quickFiltersBar**: [`QuickFilterBar`](QuickFilterBar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:84](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L84)

The quick filter bar widget.

***

### quickFiltersDiv

> `protected` **quickFiltersDiv**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:82](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L82)

The quick filters container element.

***

### restoringSettings

> `protected` **restoringSettings**: `number`

Defined in: [src/ui/datagrid/datagrid.tsx:90](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L90)

Counter tracking nested settings restoration.

***

### slickContainer

> `protected` **slickContainer**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:86](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L86)

The container element that hosts the grid.

***

### titleDiv

> `protected` **titleDiv**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:74](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L74)

The title element.

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L78)

The toolbar widget.

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`Widget`](Widget.md).[`uniqueName`](Widget.md#uniquename)

***

### view

> **view**: [`IRemoteView`](../interfaces/IRemoteView.md)\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L92)

The remote view used for paging and server communication.

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/datagrid/datagrid.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L62)

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`[typeInfo]`](IReadOnly.md#typeinfo)

#### Overrides

[`Widget`](Widget.md).[`[typeInfo]`](Widget.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`Widget`](Widget.md).[`defaultDeferInit`](Widget.md#defaultdeferinit)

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

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`Widget`](Widget.md).[`isComponent`](Widget.md#iscomponent)

***

### onAfterInit

> `readonly` `static` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DataGridEvent`](../interfaces/DataGridEvent.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:138](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L138)

Static event raised after any grid is initialized.

## Accessors

### allColumns

#### Get Signature

> **get** **allColumns**(): `Column`\<`any`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:2413](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2413)

All columns including hidden ones.

##### Returns

`Column`\<`any`\>[]

All columns from the underlying SleekGrid.

***

### columns

#### Get Signature

> **get** **columns**(): `Column`\<`TItem`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:2415](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2415)

The currently visible columns.

##### Returns

`Column`\<`TItem`\>[]

***

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`Widget`](Widget.md).[`element`](Widget.md#element)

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

[`Widget`](Widget.md).[`initialized`](Widget.md#initialized)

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

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`Widget`](Widget.md).[`props`](Widget.md#props)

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

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`Widget`](Widget.md).[`usesDeferredInit`](Widget.md#usesdeferredinit)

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

***

### defaultRowHeight

#### Get Signature

> **get** `static` **defaultRowHeight**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L105)

Default row height used when creating grids.

##### Returns

`number`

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

***

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/widgets/widget.ts:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L223)

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`addCssClass`](Widget.md#addcssclass)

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

***

### addFilterSeparator()

> `protected` **addFilterSeparator**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1956](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1956)

Adds a separator to the quick filter bar.

#### Returns

`void`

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

[`Widget`](Widget.md).[`addValidationRule`](Widget.md#addvalidationrule)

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

[`Widget`](Widget.md).[`addValidationRule`](Widget.md#addvalidationrule)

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

[`Widget`](Widget.md).[`afterRender`](Widget.md#afterrender)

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

***

### bindToSlickEvents()

> `protected` **bindToSlickEvents**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:904](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L904)

Subscribes to the underlying grid events.

#### Returns

`void`

***

### bindToViewEvents()

> `protected` **bindToViewEvents**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1105)

Subscribes to view events for filtering, submitting, and processing data.

#### Returns

`void`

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

[`Widget`](Widget.md).[`byId`](Widget.md#byid)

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

[`Widget`](Widget.md).[`change`](Widget.md#change)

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

[`Widget`](Widget.md).[`changeSelect2`](Widget.md#changeselect2)

***

### createColumns()

> `protected` **createColumns**(): `Column`\<`TItem`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:754](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L754)

Creates initial column set for this grid. This column set is then passed
to postProcessColumns to adjust widths etc, and then used as the initial
columns for the slickgrid.

#### Returns

`Column`\<`TItem`\>[]

***

### createFilterBar()

> `protected` **createFilterBar**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1314](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1314)

Creates the advanced filter bar and initializes its store.

#### Returns

`void`

***

### createIncludeDeletedButton()

> `protected` **createIncludeDeletedButton**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:542](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L542)

Creates the include-deleted toggle button when the row type supports it.

#### Returns

`void`

***

### createPager()

> `protected` **createPager**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1339](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1339)

Creates the pager widget for this grid.

#### Returns

`void`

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

***

### createQuickSearchInput()

> `protected` **createQuickSearchInput**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:569](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L569)

Creates the quick search input in the toolbar.

#### Returns

`void`

***

### createSleekColumns()

> `protected` **createSleekColumns**(): `Column`\<`TItem`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:763](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L763)

Creates the SleekGrid columns. This method calls createColumns (via getColumns for compatibility) and then post processes them.

#### Returns

`Column`\<`TItem`\>[]

The SleekGrid columns.

***

### createSlickContainer()

> `protected` **createSlickContainer**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1258](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1258)

Creates the container element that hosts the grid.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

The grid container element.

***

### createSlickGrid()

> `protected` **createSlickGrid**(): `ISleekGrid`\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:772](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L772)

Creates the underlying SleekGrid instance with the processed columns.

#### Returns

`ISleekGrid`\<`TItem`\>

The created grid instance.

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

***

### createToolbarExtensions()

> `protected` **createToolbarExtensions**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:445](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L445)

Hook for subclasses to add extra toolbar buttons or controls.

#### Returns

`void`

***

### createView()

> `protected` **createView**(): [`IRemoteView`](../interfaces/IRemoteView.md)\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:1266](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1266)

Creates the remote view used for paging and server communication.

#### Returns

[`IRemoteView`](../interfaces/IRemoteView.md)\<`TItem`\>

The remote view instance.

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

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/datagrid/datagrid.tsx:172](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L172)

Initializes a grid that defers its initialization (see [Widget.isDeferredInit](Widget.md#isdeferredinit)): what the constructor does for the
others, and then its columns, with the property items it loads asynchronously. The part before the property
items runs at once, e.g. the toolbar and the view.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`Widget`](Widget.md).[`deferredInit`](Widget.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:582](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L582)

Cleans up event subscriptions, widgets, and the underlying grid.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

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

***

### enableAdvancedFiltering()

> `protected` **enableAdvancedFiltering**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1296](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1296)

Whether advanced filtering is enabled for this grid.

#### Returns

`boolean`

True when advanced filtering is enabled.

***

### ensureQuickFilterBar()

> `protected` **ensureQuickFilterBar**(): [`QuickFilterBar`](QuickFilterBar.md)

Defined in: [src/ui/datagrid/datagrid.tsx:452](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L452)

Ensures the quick filter bar exists and returns it.

#### Returns

[`QuickFilterBar`](QuickFilterBar.md)

The quick filter bar instance.

***

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:741](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L741)

Handles filter store changes by persisting settings and refreshing.

#### Returns

`void`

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

[`Widget`](Widget.md).[`findById`](Widget.md#findbyid)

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

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1834](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1834)

Returns whether the grid is in read-only mode.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### getAddButtonCaption()

> `protected` **getAddButtonCaption**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:917](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L917)

Returns the caption for the add/new button.

#### Returns

`string`

The add button caption.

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

#### Implementation of

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md).[`getAdjacentRecordId`](../interfaces/RecordNavigationSource.md#getadjacentrecordid)

***

### getButtons()

> `protected` **getButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Defined in: [src/ui/datagrid/datagrid.tsx:925](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L925)

Returns the toolbar buttons for this grid.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

***

### ~~getColumns()~~

> `protected` **getColumns**(): `Column`\<`TItem`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:1615](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1615)

#### Returns

`Column`\<`TItem`\>[]

#### Deprecated

override createColumns

***

### getColumnsKey()

> `protected` **getColumnsKey**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1546](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1546)

Returns the columns key used to load property items.

#### Returns

`string`

The columns key, or null for none.

***

### getColumnsRevision()

> `protected` **getColumnsRevision**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:1554](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1554)

Returns the columns revision used to detect incompatible persisted column layouts.

#### Returns

`number`

The columns revision number (0 means no revision).

***

### getColumnWidthDelta()

> `protected` **getColumnWidthDelta**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:683](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L683)

Returns the width delta applied to all columns.

#### Returns

`number`

The column width delta.

***

### getColumnWidthScale()

> `protected` **getColumnWidthScale**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:691](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L691)

Returns the width scale applied to all columns.

#### Returns

`number`

The column width scale.

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`Widget`](Widget.md).[`getCssClass`](Widget.md#getcssclass)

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

[`Widget`](Widget.md).[`getCustomAttribute`](Widget.md#getcustomattribute)

***

### getDefaultSortBy()

> `protected` **getDefaultSortBy**(): `any`[]

Defined in: [src/ui/datagrid/datagrid.tsx:1280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1280)

Returns the default sort order for the grid.

#### Returns

`any`[]

Array of sort descriptors.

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

***

### getElement()

> **getElement**(): `HTMLElement`

Defined in: [src/ui/datagrid/datagrid.tsx:2364](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2364)

Returns the root DOM element of the grid widget.

#### Returns

`HTMLElement`

The grid container element.

#### Implementation of

[`IDataGrid`](../interfaces/IDataGrid.md).[`getElement`](../interfaces/IDataGrid.md#getelement)

***

### getFilterStore()

> **getFilterStore**(): [`FilterStore`](FilterStore.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2405](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2405)

Returns the filter store owned by the grid.

#### Returns

[`FilterStore`](FilterStore.md)

The filter store, or null if no filter bar exists.

#### Implementation of

[`IDataGrid`](../interfaces/IDataGrid.md).[`getFilterStore`](../interfaces/IDataGrid.md#getfilterstore)

***

### getGrid()

> **getGrid**(): `ISleekGrid`\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2372](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2372)

Returns the underlying SleekGrid instance.

#### Returns

`ISleekGrid`\<`TItem`\>

The grid instance.

#### Implementation of

[`IDataGrid`](../interfaces/IDataGrid.md).[`getGrid`](../interfaces/IDataGrid.md#getgrid)

***

### getGridCanLoad()

> `protected` **getGridCanLoad**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1752](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1752)

Determines whether the grid can load data, notifying onCanSubmit subscribers.

#### Returns

`boolean`

True when the grid can load.

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`Widget`](Widget.md).[`getGridField`](Widget.md#getgridfield)

***

### getIdProperty()

> `protected` **getIdProperty**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1903](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1903)

Returns the id property name for this grid.

#### Returns

`string`

The id property name.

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

***

### getIncludeDeletedToggle()

> `protected` **getIncludeDeletedToggle**(): `HTMLElement`

Defined in: [src/ui/datagrid/datagrid.tsx:553](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L553)

Returns the include-deleted toggle: the button of the toolbar, wherever it is placed, or the toggle
`GridUtils.addIncludeDeletedToggle` adds, for a grid that still creates that one.

#### Returns

`HTMLElement`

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

***

### getInitialTitle()

> `protected` **getInitialTitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Defined in: [src/ui/datagrid/datagrid.tsx:438](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L438)

Returns the initial title shown above the grid.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The title text, or null for no title.

***

### getIsActiveProperty()

> `protected` **getIsActiveProperty**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1928](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1928)

Returns the is-active property name for this grid.

#### Returns

`string`

The is-active property name.

***

### getIsDeletedProperty()

> `protected` **getIsDeletedProperty**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1918](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1918)

Returns the is-deleted property name for this grid.

#### Returns

`string`

The is-deleted property name, or undefined.

***

### getItemCssClass()

> `protected` **getItemCssClass**(`item`, `index`): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:635](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L635)

Returns the CSS class for a grid row based on its active/deleted state.

#### Parameters

##### item

`TItem`

The row item.

##### index

`number`

The row index.

#### Returns

`string`

The CSS class name, or an empty string.

***

### getItemMetadata()

> `protected` **getItemMetadata**(`item`, `index`): `any`

Defined in: [src/ui/datagrid/datagrid.tsx:645](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L645)

Returns row metadata (e.g. CSS classes) for the given item.

#### Parameters

##### item

`TItem`

The row item.

##### index

`number`

The row index.

#### Returns

`any`

Row metadata object.

***

### getItems()

> **getItems**(): `TItem`[]

Defined in: [src/ui/datagrid/datagrid.tsx:843](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L843)

Returns the items currently displayed in the grid.

#### Returns

`TItem`[]

The grid items.

***

### getItemType()

> `protected` **getItemType**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1481](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1481)

Returns the item type key for this grid.

#### Returns

`string`

The item type key.

***

### getLocalTextDbPrefix()

> `protected` **getLocalTextDbPrefix**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1873](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1873)

Returns the local text database prefix for this grid.

#### Returns

`string`

The local text db prefix.

***

### getLocalTextPrefix()

> `protected` **getLocalTextPrefix**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1889](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1889)

Returns the local text prefix for this grid.

#### Returns

`string`

The local text prefix, or undefined.

***

### getPagerOptions()

> `protected` **getPagerOptions**(): [`PagerOptions`](../interfaces/PagerOptions.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1328)

Returns the pager options for this grid.

#### Returns

[`PagerOptions`](../interfaces/PagerOptions.md)

Pager options.

***

### getPersistedSettings()

> `protected` **getPersistedSettings**(): [`PersistedGridSettings`](../interfaces/PersistedGridSettings.md) \| `Promise`\<[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)\>

Defined in: [src/ui/datagrid/datagrid.tsx:2110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2110)

Retrieves the persisted grid settings from storage.

#### Returns

[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md) \| `Promise`\<[`PersistedGridSettings`](../interfaces/PersistedGridSettings.md)\>

The persisted settings, or a promise resolving to them.

***

### getPersistenceKey()

> `protected` **getPersistenceKey**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:2083](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2083)

Returns the key used to store grid settings.

#### Returns

`string`

The persistence key.

***

### getPersistenceStorage()

> `protected` **getPersistenceStorage**(): [`SettingStorage`](../interfaces/SettingStorage.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2073](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2073)

Returns the storage used for grid persistence.

#### Returns

[`SettingStorage`](../interfaces/SettingStorage.md)

The persistence storage.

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

***

### getPropertyItems()

> `protected` **getPropertyItems**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Defined in: [src/ui/datagrid/datagrid.tsx:1562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1562)

Returns the property items for this grid.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The property items.

***

### getPropertyItemsData()

> `protected` **getPropertyItemsData**(): [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1570](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1570)

Loads the property items data, either from script data or local items.

#### Returns

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

The property items data.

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

***

### getQuickFilters()

> `protected` **getQuickFilters**(): [`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>[]

Defined in: [src/ui/datagrid/datagrid.tsx:492](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L492)

Returns the quick filter definitions derived from the grid columns.

#### Returns

[`QuickFilter`](../interfaces/QuickFilter.md)\<[`Widget`](Widget.md)\<`any`\>, `any`\>[]

Quick filter definitions for columns marked as quick filters.

***

### getQuickSearchFields()

> `protected` **getQuickSearchFields**(): [`QuickSearchField`](../interfaces/QuickSearchField.md)[]

Defined in: [src/ui/datagrid/datagrid.tsx:562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L562)

Returns the quick search fields available for this grid.

#### Returns

[`QuickSearchField`](../interfaces/QuickSearchField.md)[]

The quick search fields, or null for none.

***

### getRecordNavigationSource()

> `protected` **getRecordNavigationSource**(): [`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

Defined in: [src/ui/datagrid/datagrid.tsx:934](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L934)

Returns what the dialogs the grid opens for its records step through with their previous and next record
buttons, see `EntityDialog.navigationSource`: the grid itself by default. A grid that returns null has dialogs
without these buttons.

#### Returns

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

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

#### Implementation of

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md).[`getRecordPosition`](../interfaces/RecordNavigationSource.md#getrecordposition)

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

***

### getRowDefinition()

> `protected` **getRowDefinition**(): [`IRowDefinition`](../interfaces/IRowDefinition.md)

Defined in: [src/ui/datagrid/datagrid.tsx:1863](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1863)

Returns the row definition for this grid.

#### Returns

[`IRowDefinition`](../interfaces/IRowDefinition.md)

The row definition, or null for none.

***

### getSlickOptions()

> `protected` **getSlickOptions**(): `GridOptions`

Defined in: [src/ui/datagrid/datagrid.tsx:1720](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1720)

Returns the SleekGrid options for this grid.

#### Returns

`GridOptions`

Grid options.

***

### getTitle()

> **getTitle**(): `string`

Defined in: [src/ui/datagrid/datagrid.tsx:1396](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1396)

Returns the current grid title text.

#### Returns

`string`

The title text, or null if no title is set.

***

### getView()

> **getView**(): [`IRemoteView`](../interfaces/IRemoteView.md)\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:2397](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2397)

Returns the remote view used for paging and server communication.

#### Returns

[`IRemoteView`](../interfaces/IRemoteView.md)\<`TItem`\>

The remote view instance.

#### Implementation of

[`IDataGrid`](../interfaces/IDataGrid.md).[`getView`](../interfaces/IDataGrid.md#getview)

***

### getViewOptions()

> `protected` **getViewOptions**(): [`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)\<`any`\>

Defined in: [src/ui/datagrid/datagrid.tsx:1347](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1347)

Returns the remote view options for this grid.

#### Returns

[`RemoteViewOptions`](../interfaces/RemoteViewOptions.md)\<`any`\>

Remote view options.

***

### gridPersistenceFlags()

> `protected` **gridPersistenceFlags**(): [`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Defined in: [src/ui/datagrid/datagrid.tsx:2100](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2100)

Returns the default persistence flags for this grid. Restore options apply to automatic storage restores.

#### Returns

[`GridPersistenceFlags`](../interfaces/GridPersistenceFlags.md)

Grid persistence flags.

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

***

### handleGridColumnsReordered()

> `protected` **handleGridColumnsReordered**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:883](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L883)

Persists settings when columns are reordered.

#### Returns

`void`

***

### handleGridColumnsResized()

> `protected` **handleGridColumnsResized**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:890](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L890)

Persists settings when columns are resized.

#### Returns

`void`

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

***

### handleViewFilter()

> `protected` **handleViewFilter**(`item`): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1118)

Filters a view item, notifying the onFiltering subscribers.

#### Parameters

##### item

`TItem`

The item to filter.

#### Returns

`boolean`

True when the item matches.

***

### handleViewProcessData()

> `protected` **handleViewProcessData**(`response`): [`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:1132](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1132)

Processes a list response, notifying the onProcessData subscribers.

#### Parameters

##### response

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The list response.

#### Returns

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The processed response.

***

### handleViewSubmit()

> `protected` **handleViewSubmit**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1143)

Handles view submission, notifying the onSubmitting subscribers.

#### Returns

`boolean`

True when the submit should proceed.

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

[`Widget`](Widget.md).[`init`](Widget.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`DataGrid`\<`TItem`, `P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`DataGrid`\<`TItem`, `P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`Widget`](Widget.md).[`initAsync`](Widget.md#initasync)

***

### initializeFilterBar()

> `protected` **initializeFilterBar**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:728](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L728)

Initializes the filter bar store with the filterable columns.

#### Returns

`void`

***

### initialPopulate()

> `protected` **initialPopulate**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:698](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L698)

Performs the initial data population, optionally waiting until visible.

#### Returns

`void`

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

[`Widget`](Widget.md).[`initNow`](Widget.md#initnow)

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

***

### initSleekGrid()

> `protected` **initSleekGrid**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:784](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L784)

Hook for subclasses to initialize the grid after creation.

#### Returns

`void`

***

### internalRefresh()

> `protected` **internalRefresh**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1808](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1808)

Performs the actual data refresh by populating the view.

#### Returns

`void`

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`Widget`](Widget.md).[`internalRenderContents`](Widget.md#internalrendercontents)

***

### invokeSubmitHandlers()

> `protected` **invokeSubmitHandlers**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2053](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2053)

Invokes the quick filter submit handlers with the current view params.

#### Returns

`void`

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

***

### itemAt()

> **itemAt**(`row`): `TItem`

Defined in: [src/ui/datagrid/datagrid.tsx:818](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L818)

Returns the item at the given row index.

#### Parameters

##### row

`number`

Row index.

#### Returns

`TItem`

The item at that row.

***

### itemId()

> **itemId**(`item`): `any`

Defined in: [src/ui/datagrid/datagrid.tsx:827](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L827)

Returns the id of the given item using the grid id property.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`any`

The item id.

***

### itemLink()

> `protected` **itemLink**(`itemType?`, `idField?`, `text?`, `cssClass?`, `encode?`): [`Format`](../type-aliases/Format.md)\<`TItem`\>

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

[`Format`](../type-aliases/Format.md)\<`TItem`\>

Optional text formatter.

##### cssClass?

(`ctx`) => `string`

Optional CSS class formatter.

##### encode?

`boolean` = `true`

Whether to HTML-encode the link text.

#### Returns

[`Format`](../type-aliases/Format.md)\<`TItem`\>

A formatter function.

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

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`Widget`](Widget.md).[`legacyTemplateRender`](Widget.md#legacytemplaterender)

***

### markupReady()

> `protected` **markupReady**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1250](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1250)

Hook invoked when the grid markup is ready after data changes.

#### Returns

`void`

***

### onClick()

> `protected` **onClick**(`e`, `row`, `cell`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1067](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1067)

Handles cell clicks, opening edit links when clicked.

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

***

### onViewFilter()

> `protected` **onViewFilter**(`item`): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1166](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1166)

Hook for subclasses to filter view items.

#### Parameters

##### item

`TItem`

The item to filter.

#### Returns

`boolean`

True when the item should be included.

***

### onViewProcessData()

> `protected` **onViewProcessData**(`response`): [`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

Defined in: [src/ui/datagrid/datagrid.tsx:1157](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1157)

Hook for subclasses to process a list response before it is applied.

#### Parameters

##### response

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The list response.

#### Returns

[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>

The processed response.

***

### onViewSubmit()

> `protected` **onViewSubmit**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1238)

Hook invoked before the view submits; prepares parameters and checks loadability.

#### Returns

`boolean`

True when the view can load.

***

### persistenceLock()

> **persistenceLock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2262](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2262)

Increments the persistence lock, preventing settings from being persisted.

#### Returns

`void`

***

### persistenceUnlock()

> **persistenceUnlock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:2269](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L2269)

Decrements the persistence lock.

#### Returns

`void`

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

***

### populateLock()

> `protected` **populateLock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1737](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1737)

Locks the view against population.

#### Returns

`void`

***

### populateUnlock()

> `protected` **populateUnlock**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1744](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1744)

Unlocks the view population.

#### Returns

`void`

***

### populateWhenVisible()

> `protected` **populateWhenVisible**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1307](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1307)

Whether the grid should wait until visible before populating data.

#### Returns

`boolean`

True when population waits for visibility.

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

***

### prepareSubmit()

> **prepareSubmit**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1766](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1766)

Prepares submit arguments in this.view.params by calling this.view.onSubmit if available, or this.handleViewSubmit if not.
Note that if getGridCanLoad returns false, the prepared arguments might be in an incomplete state.

#### Returns

`boolean`

True when the submit should proceed.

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

***

### refresh()

> **refresh**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1778](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1778)

Refreshes the grid data, waiting for visibility if configured to do so.

#### Returns

`void`

***

### refreshIfNeeded()

> `protected` **refreshIfNeeded**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1798](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1798)

Refreshes the grid if a refresh was requested while hidden.

#### Returns

`void`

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

[`Widget`](Widget.md).[`render`](Widget.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/widgets/widget.ts:477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L477)

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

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

***

### resizeCanvas()

> `protected` **resizeCanvas**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1942](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1942)

Resizes the underlying grid canvas.

#### Returns

`void`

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

***

### rowCount()

> **rowCount**(): `number`

Defined in: [src/ui/datagrid/datagrid.tsx:835](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L835)

Returns the number of rows in the grid.

#### Returns

`number`

The row count.

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1842](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1842)

Sets whether the grid is in read-only mode and updates the interface.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`set_readOnly`](IReadOnly.md#set_readonly)

***

### setCriteriaParameter()

> `protected` **setCriteriaParameter**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1192](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1192)

Sets the Criteria view parameter from the active filter store criteria.

#### Returns

`void`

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

***

### setIncludeColumnsParameter()

> `protected` **setIncludeColumnsParameter**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1214](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1214)

Sets the IncludeColumns view parameter from the grid columns.

#### Returns

`void`

***

### setInitialSortOrder()

> `protected` **setInitialSortOrder**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:790](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L790)

Applies the default sort order to the grid and view.

#### Returns

`void`

***

### setItems()

> **setItems**(`value`): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:851](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L851)

Sets the items displayed in the grid.

#### Parameters

##### value

`TItem`[]

The items to display.

#### Returns

`void`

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

***

### setViewParams()

> `protected` **setViewParams**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1227)

Prepares all view parameters and notifies the onSetViewParams subscribers.

#### Returns

`void`

***

### subDialogDataChange()

> `protected` **subDialogDataChange**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1949](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1949)

Refreshes the grid when a sub-dialog reports a data change.

#### Returns

`void`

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

#### Implementation of

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md).[`subscribeRecordsChanged`](../interfaces/RecordNavigationSource.md#subscriberecordschanged)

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

[`Widget`](Widget.md).[`syncOrAsyncThen`](Widget.md#syncorasyncthen)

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

***

### updateInterface()

> **updateInterface**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1855](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1855)

Updates the toolbar interface to reflect the current grid state.

#### Returns

`void`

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

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`Widget`](Widget.md).[`useIdPrefix`](Widget.md#useidprefix)

***

### useLayoutTimer()

> `protected` **useLayoutTimer**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:387](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L387)

Whether the grid should use the layout timer for responsive resizing.

#### Returns

`boolean`

True when the layout timer is used.

***

### useNarrowAutoHeight()

> `protected` **useNarrowAutoHeight**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:396](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L396)

Whether the grid is as high as its rows on a narrow screen, so the page scrolls instead of the grid, which a grid
with the `responsive-height` class is, e.g. of a full height grid page. See [layout](#layout).

#### Returns

`boolean`

True for the auto height on a narrow screen.

***

### usePager()

> `protected` **usePager**(): `boolean`

Defined in: [src/ui/datagrid/datagrid.tsx:1288](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1288)

Whether the grid should render a pager.

#### Returns

`boolean`

True when paging is enabled.

***

### viewDataChanged()

> `protected` **viewDataChanged**(): `void`

Defined in: [src/ui/datagrid/datagrid.tsx:1096](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid.tsx#L1096)

Handles view data changes by notifying subscribers and relaying out.

#### Returns

`void`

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

[`Widget`](Widget.md).[`create`](Widget.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L209)

Creates the default DOM element for a widget.

#### Returns

`HTMLElement`

A new `div` element.

#### Inherited from

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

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

[`Widget`](Widget.md).[`getWidgetName`](Widget.md#getwidgetname)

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

[`Widget`](Widget.md).[`isDeferredInit`](Widget.md#isdeferredinit)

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

[`Widget`](Widget.md).[`registerClass`](Widget.md#registerclass)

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

[`Widget`](Widget.md).[`registerEditor`](Widget.md#registereditor)
