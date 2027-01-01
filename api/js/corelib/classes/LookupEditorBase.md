[@serenity-is/corelib](../README.md) / LookupEditorBase

# Abstract Class: LookupEditorBase\<P, TItem\>

Defined in: [src/ui/editors/lookupeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/lookupeditor.ts)

Base editor that renders a combobox over lookup items.

## Extends

- [`ComboboxEditor`](ComboboxEditor.md)\<`P`, `TItem`\>

## Extended by

- [`LookupEditor`](LookupEditor.md)

## Type Parameters

### P

`P` *extends* [`LookupEditorOptions`](../interfaces/LookupEditorOptions.md)

Widget props type.

### TItem

`TItem`

The item type.

## Constructors

### Constructor

> **new LookupEditorBase**\<`P`, `TItem`\>(`props`): `LookupEditorBase`\<`P`, `TItem`\>

Creates a lookup editor base.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`LookupEditorBase`\<`P`, `TItem`\>

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`constructor`](ComboboxEditor.md#constructor)

## Properties

### lookup

> `protected` **lookup**: [`Lookup`](Lookup.md)\<`TItem`\>

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

It supports both: it loads its lookup in its constructor, or, deferring its initialization, asynchronously, see
[deferredInit](#deferredinit). Its subclasses don't inherit it, see Attributes.deferInit.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`[Symbol.typeInfo]`](ComboboxEditor.md#symboltypeinfo)

## Methods

### asyncSearch()

> `protected` **asyncSearch**(`query`): `Promise`\<[`ComboboxSearchResult`](../interfaces/ComboboxSearchResult.md)\<`TItem`\>\>

Performs an asynchronous search over the lookup items.

#### Parameters

##### query

[`ComboboxSearchQuery`](../interfaces/ComboboxSearchQuery.md)

The search query.

#### Returns

`Promise`\<[`ComboboxSearchResult`](../interfaces/ComboboxSearchResult.md)\<`TItem`\>\>

A promise resolving to the search result.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`asyncSearch`](ComboboxEditor.md#asyncsearch)

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes an editor that defers its initialization (see Widget.isDeferredInit), e.g. as the form of a dialog that
defers its own asks for it: it loads its lookup asynchronously, and then its items as [updateItems](#updateitems) does,
which finds the lookup loaded, so it doesn't block.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`Widget`](Widget.md).[`deferredInit`](Widget.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Cleans up the lookup change subscription.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`destroy`](ComboboxEditor.md#destroy)

***

### editDialogDataChange()

> `protected` **editDialogDataChange**(): `void`

Reloads the lookup when the edit dialog data changes.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`editDialogDataChange`](ComboboxEditor.md#editdialogdatachange)

***

### get\_value()

> **get\_value**(): `string`

Returns the current value.

#### Returns

`string`

The value.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`get_value`](ComboboxEditor.md#get_value)

***

### get\_values()

> `protected` **get\_values**(): `string`[]

Returns the current values.

#### Returns

`string`[]

The values.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`get_values`](ComboboxEditor.md#get_values)

***

### getCssClassField()

> `protected` **getCssClassField**(): `string`

Returns the field of an item that holds its CSS class, which the lookup script can tell when the editor does not.

#### Returns

`string`

The CSS class field.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`getCssClassField`](ComboboxEditor.md#getcssclassfield)

***

### getDialogTypeKey()

> `protected` **getDialogTypeKey**(): `string`

Returns the dialog type key for in-place add.

#### Returns

`string`

The dialog type key.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`getDialogTypeKey`](ComboboxEditor.md#getdialogtypekey)

***

### getIdField()

> `protected` **getIdField**(): `any`

Returns the id field name.

#### Returns

`any`

The id field.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`getIdField`](ComboboxEditor.md#getidfield)

***

### getItemDisabled()

> `protected` **getItemDisabled**(`item`, `lookup`): `boolean`

Whether an item is disabled.

#### Parameters

##### item

`TItem`

The item.

##### lookup

[`Lookup`](Lookup.md)\<`TItem`\>

The lookup.

#### Returns

`boolean`

True when disabled.

***

### getItemIcon()

> `protected` **getItemIcon**(`item`, `lookup`): [`IconClassName`](../type-aliases/IconClassName.md)

#### Parameters

##### item

`TItem`

##### lookup

[`Lookup`](Lookup.md)\<`TItem`\>

#### Returns

[`IconClassName`](../type-aliases/IconClassName.md)

***

### getItems()

> `protected` **getItems**(`lookup`): `TItem`[]

Returns the items for the given lookup, filtered by cascade/filter values.

#### Parameters

##### lookup

[`Lookup`](Lookup.md)\<`TItem`\>

The lookup.

#### Returns

`TItem`[]

The items.

***

### getItemText()

> `protected` **getItemText**(`item`, `lookup`): `string`

Returns the display text of an item.

#### Parameters

##### item

`TItem`

The item.

##### lookup

[`Lookup`](Lookup.md)\<`TItem`\>

The lookup.

#### Returns

`string`

The item text.

***

### getLookup()

> `protected` **getLookup**(): [`Lookup`](Lookup.md)\<`TItem`\>

Returns the lookup synchronously.

#### Returns

[`Lookup`](Lookup.md)\<`TItem`\>

The lookup.

***

### getLookupAsync()

> `protected` **getLookupAsync**(): `PromiseLike`\<[`Lookup`](Lookup.md)\<`TItem`\>\>

Asynchronously loads the lookup.

#### Returns

`PromiseLike`\<[`Lookup`](Lookup.md)\<`TItem`\>\>

A promise resolving to the lookup.

***

### getLookupKey()

> `protected` **getLookupKey**(): `string`

Returns the lookup key for this editor.

#### Returns

`string`

The lookup key.

***

### getTextKeyField()

> `protected` **getTextKeyField**(): `string`

Returns the field of an item that holds its local text key, which the lookup script can tell when the editor does
not, e.g. one of a table that keeps its texts as keys.

#### Returns

`string`

The text key field.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`getTextKeyField`](ComboboxEditor.md#gettextkeyfield)

***

### hasAsyncSource()

> **hasAsyncSource**(): `boolean`

Whether the editor has an asynchronous item source.

#### Returns

`boolean`

True when async.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`hasAsyncSource`](ComboboxEditor.md#hasasyncsource)

***

### mapItem()

> `protected` **mapItem**(`item`): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>

Maps an item to a combobox item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>

The combobox item.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`mapItem`](ComboboxEditor.md#mapitem)

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the current value.

#### Parameters

##### value

`string`

The value to set.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`set_value`](ComboboxEditor.md#set_value)

***

### set\_values()

> `protected` **set\_values**(`value`): `void`

Sets the current values.

#### Parameters

##### value

`string`[]

The values to set.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`set_values`](ComboboxEditor.md#set_values)

***

### setCreateTermOnNewEntity()

> `protected` **setCreateTermOnNewEntity**(`entity`, `term`): `void`

Sets the search term on a new entity.

#### Parameters

##### entity

`TItem`

The new entity.

##### term

`string`

The search term.

#### Returns

`void`

***

### updateItems()

> **updateItems**(): `void`

Loads the lookup items into the editor.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`updateItems`](ComboboxEditor.md#updateitems)

## Inherited Members

From [`ComboboxEditor`](ComboboxEditor.md): [`abortPendingQuery`](ComboboxEditor.md#abortpendingquery), [`addInplaceCreate`](ComboboxEditor.md#addinplacecreate), [`addItem`](ComboboxEditor.md#additem), [`addOption`](ComboboxEditor.md#addoption), [`allowClear`](ComboboxEditor.md#allowclear), [`applyCheckList`](ComboboxEditor.md#applychecklist), [`cascadeField`](ComboboxEditor.md#cascadefield), [`cascadeFrom`](ComboboxEditor.md#cascadefrom), [`cascadeItems`](ComboboxEditor.md#cascadeitems), [`cascadeLink`](ComboboxEditor.md#cascadelink), [`cascadeValue`](ComboboxEditor.md#cascadevalue), [`clearItems`](ComboboxEditor.md#clearitems), [`comboboxOptions`](ComboboxEditor.md#comboboxoptions), [`createEditDialog`](ComboboxEditor.md#createeditdialog), [`domNode`](ComboboxEditor.md#domnode), [`emptyItemText`](ComboboxEditor.md#emptyitemtext), [`ensureSelectionLoaded`](ComboboxEditor.md#ensureselectionloaded), [`filterField`](ComboboxEditor.md#filterfield), [`filterItems`](ComboboxEditor.md#filteritems), [`filterValue`](ComboboxEditor.md#filtervalue), [`formatCheckListContent`](ComboboxEditor.md#formatchecklistcontent), [`formatCheckListResult`](ComboboxEditor.md#formatchecklistresult), [`formatSelectAll`](ComboboxEditor.md#formatselectall), [`get_cascadeField`](ComboboxEditor.md#get_cascadefield), [`get_cascadeFrom`](ComboboxEditor.md#get_cascadefrom), [`get_cascadeValue`](ComboboxEditor.md#get_cascadevalue), [`get_delimited`](ComboboxEditor.md#get_delimited), [`get_filterField`](ComboboxEditor.md#get_filterfield), [`get_filterValue`](ComboboxEditor.md#get_filtervalue), [`get_itemByKey`](ComboboxEditor.md#get_itembykey), [`get_items`](ComboboxEditor.md#get_items), [`get_readOnly`](ComboboxEditor.md#get_readonly), [`get_text`](ComboboxEditor.md#get_text), [`getCascadeFromValue`](ComboboxEditor.md#getcascadefromvalue), [`getComboboxContainer`](ComboboxEditor.md#getcomboboxcontainer), [`getComboboxOptions`](ComboboxEditor.md#getcomboboxoptions), [`getCreateSearchChoice`](ComboboxEditor.md#getcreatesearchchoice), [`getDialogType`](ComboboxEditor.md#getdialogtype), [`getEditValue`](ComboboxEditor.md#geteditvalue), [`getIconField`](ComboboxEditor.md#geticonfield), [`getPageSize`](ComboboxEditor.md#getpagesize), [`getSelectedItemAsync`](ComboboxEditor.md#getselecteditemasync), [`getSelectedItemsAsync`](ComboboxEditor.md#getselecteditemsasync), [`getTextField`](ComboboxEditor.md#gettextfield), [`getTypeDelay`](ComboboxEditor.md#gettypedelay), [`initNewEntity`](ComboboxEditor.md#initnewentity), [`inplaceCreateClick`](ComboboxEditor.md#inplacecreateclick), [`isAutoComplete`](ComboboxEditor.md#isautocomplete), [`isMultiple`](ComboboxEditor.md#ismultiple), [`itemById`](ComboboxEditor.md#itembyid), [`itemCssClass`](ComboboxEditor.md#itemcssclass), [`itemDisabled`](ComboboxEditor.md#itemdisabled), [`itemFilter`](ComboboxEditor.md#itemfilter), [`itemIcon`](ComboboxEditor.md#itemicon), [`itemId`](ComboboxEditor.md#itemid), [`items`](ComboboxEditor.md#items), [`itemText`](ComboboxEditor.md#itemtext), [`keepsUnlistedValues`](ComboboxEditor.md#keepsunlistedvalues), [`lastCreateTerm`](ComboboxEditor.md#lastcreateterm), [`localizeItemText`](ComboboxEditor.md#localizeitemtext), [`mapItems`](ComboboxEditor.md#mapitems), [`onInitNewEntity`](ComboboxEditor.md#oninitnewentity), [`openDialogAsPanel`](ComboboxEditor.md#opendialogaspanel), [`openDropdown`](ComboboxEditor.md#opendropdown), [`refreshSelection`](ComboboxEditor.md#refreshselection), [`renderSelectionSummary`](ComboboxEditor.md#renderselectionsummary), [`selectedItem`](ComboboxEditor.md#selecteditem), [`selectedItems`](ComboboxEditor.md#selecteditems), [`selectionLoadState`](ComboboxEditor.md#selectionloadstate), [`set_cascadeField`](ComboboxEditor.md#set_cascadefield), [`set_cascadeFrom`](ComboboxEditor.md#set_cascadefrom), [`set_cascadeValue`](ComboboxEditor.md#set_cascadevalue), [`set_filterField`](ComboboxEditor.md#set_filterfield), [`set_filterValue`](ComboboxEditor.md#set_filtervalue), [`set_readOnly`](ComboboxEditor.md#set_readonly), [`setCascadeFrom`](ComboboxEditor.md#setcascadefrom), [`setEditDialogReadOnly`](ComboboxEditor.md#seteditdialogreadonly), [`setEditValue`](ComboboxEditor.md#seteditvalue), [`setTermOnNewEntity`](ComboboxEditor.md#settermonnewentity), [`text`](ComboboxEditor.md#text), [`useCheckList`](ComboboxEditor.md#usechecklist), [`useInplaceAdd`](ComboboxEditor.md#useinplaceadd), [`value`](ComboboxEditor.md#value), [`values`](ComboboxEditor.md#values), [`createDefaultElement`](ComboboxEditor.md#createdefaultelement), [`defaults`](ComboboxEditor.md#defaults), [`filterByText`](ComboboxEditor.md#filterbytext)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
