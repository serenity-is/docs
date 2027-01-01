[@serenity-is/corelib](../README.md) / SelectEditor

# Class: SelectEditor\<P\>

Defined in: [src/ui/editors/selecteditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/selecteditor.ts)

An editor that renders a select of items from a static list.

## Extends

- [`ComboboxEditor`](ComboboxEditor.md)\<`P`, [`ComboboxItem`](../interfaces/ComboboxItem.md)\>

## Extended by

- [`DateYearEditor`](DateYearEditor.md)

## Type Parameters

### P

`P` *extends* [`SelectEditorOptions`](../interfaces/SelectEditorOptions.md) = [`SelectEditorOptions`](../interfaces/SelectEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new SelectEditor**\<`P`\>(`props`): `SelectEditor`\<`P`\>

Creates a select editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`SelectEditor`\<`P`\>

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`constructor`](ComboboxEditor.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`[Symbol.typeInfo]`](ComboboxEditor.md#symboltypeinfo)

## Methods

### emptyItemText()

> `protected` **emptyItemText**(): `string`

Returns the text for the empty option.

#### Returns

`string`

The empty option text.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`emptyItemText`](ComboboxEditor.md#emptyitemtext)

***

### getItems()

> **getItems**(): `any`[]

Returns the items to display in the editor.

#### Returns

`any`[]

The list of items.

***

### setItems()

> **setItems**(`items`): `void`

Replaces the items of the editor, e.g. when they depend on the value of another field. The value is kept while
it is one of the new items, or when the editor keeps the ones that are not in the list, see `keepUnlistedValues`, and
cleared otherwise.

#### Parameters

##### items

`any`[]

The items, as for [SelectEditorOptions.items](../interfaces/SelectEditorOptions.md#items).

#### Returns

`void`

***

### updateItems()

> **updateItems**(): `void`

Loads the configured items into the editor.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`updateItems`](ComboboxEditor.md#updateitems)

## Inherited Members

From [`ComboboxEditor`](ComboboxEditor.md): [`abortPendingQuery`](ComboboxEditor.md#abortpendingquery), [`addInplaceCreate`](ComboboxEditor.md#addinplacecreate), [`addItem`](ComboboxEditor.md#additem), [`addOption`](ComboboxEditor.md#addoption), [`allowClear`](ComboboxEditor.md#allowclear), [`applyCheckList`](ComboboxEditor.md#applychecklist), [`asyncSearch`](ComboboxEditor.md#asyncsearch), [`cascadeField`](ComboboxEditor.md#cascadefield), [`cascadeFrom`](ComboboxEditor.md#cascadefrom), [`cascadeItems`](ComboboxEditor.md#cascadeitems), [`cascadeLink`](ComboboxEditor.md#cascadelink), [`cascadeValue`](ComboboxEditor.md#cascadevalue), [`clearItems`](ComboboxEditor.md#clearitems), [`comboboxOptions`](ComboboxEditor.md#comboboxoptions), [`createEditDialog`](ComboboxEditor.md#createeditdialog), [`destroy`](ComboboxEditor.md#destroy), [`domNode`](ComboboxEditor.md#domnode), [`editDialogDataChange`](ComboboxEditor.md#editdialogdatachange), [`ensureSelectionLoaded`](ComboboxEditor.md#ensureselectionloaded), [`filterField`](ComboboxEditor.md#filterfield), [`filterItems`](ComboboxEditor.md#filteritems), [`filterValue`](ComboboxEditor.md#filtervalue), [`formatCheckListContent`](ComboboxEditor.md#formatchecklistcontent), [`formatCheckListResult`](ComboboxEditor.md#formatchecklistresult), [`formatSelectAll`](ComboboxEditor.md#formatselectall), [`get_cascadeField`](ComboboxEditor.md#get_cascadefield), [`get_cascadeFrom`](ComboboxEditor.md#get_cascadefrom), [`get_cascadeValue`](ComboboxEditor.md#get_cascadevalue), [`get_delimited`](ComboboxEditor.md#get_delimited), [`get_filterField`](ComboboxEditor.md#get_filterfield), [`get_filterValue`](ComboboxEditor.md#get_filtervalue), [`get_itemByKey`](ComboboxEditor.md#get_itembykey), [`get_items`](ComboboxEditor.md#get_items), [`get_readOnly`](ComboboxEditor.md#get_readonly), [`get_text`](ComboboxEditor.md#get_text), [`get_value`](ComboboxEditor.md#get_value), [`get_values`](ComboboxEditor.md#get_values), [`getCascadeFromValue`](ComboboxEditor.md#getcascadefromvalue), [`getComboboxContainer`](ComboboxEditor.md#getcomboboxcontainer), [`getComboboxOptions`](ComboboxEditor.md#getcomboboxoptions), [`getCreateSearchChoice`](ComboboxEditor.md#getcreatesearchchoice), [`getCssClassField`](ComboboxEditor.md#getcssclassfield), [`getDialogType`](ComboboxEditor.md#getdialogtype), [`getDialogTypeKey`](ComboboxEditor.md#getdialogtypekey), [`getEditValue`](ComboboxEditor.md#geteditvalue), [`getIconField`](ComboboxEditor.md#geticonfield), [`getIdField`](ComboboxEditor.md#getidfield), [`getPageSize`](ComboboxEditor.md#getpagesize), [`getSelectedItemAsync`](ComboboxEditor.md#getselecteditemasync), [`getSelectedItemsAsync`](ComboboxEditor.md#getselecteditemsasync), [`getTextField`](ComboboxEditor.md#gettextfield), [`getTextKeyField`](ComboboxEditor.md#gettextkeyfield), [`getTypeDelay`](ComboboxEditor.md#gettypedelay), [`hasAsyncSource`](ComboboxEditor.md#hasasyncsource), [`initNewEntity`](ComboboxEditor.md#initnewentity), [`inplaceCreateClick`](ComboboxEditor.md#inplacecreateclick), [`isAutoComplete`](ComboboxEditor.md#isautocomplete), [`isMultiple`](ComboboxEditor.md#ismultiple), [`itemById`](ComboboxEditor.md#itembyid), [`itemCssClass`](ComboboxEditor.md#itemcssclass), [`itemDisabled`](ComboboxEditor.md#itemdisabled), [`itemFilter`](ComboboxEditor.md#itemfilter), [`itemIcon`](ComboboxEditor.md#itemicon), [`itemId`](ComboboxEditor.md#itemid), [`items`](ComboboxEditor.md#items), [`itemText`](ComboboxEditor.md#itemtext), [`keepsUnlistedValues`](ComboboxEditor.md#keepsunlistedvalues), [`lastCreateTerm`](ComboboxEditor.md#lastcreateterm), [`localizeItemText`](ComboboxEditor.md#localizeitemtext), [`mapItem`](ComboboxEditor.md#mapitem), [`mapItems`](ComboboxEditor.md#mapitems), [`onInitNewEntity`](ComboboxEditor.md#oninitnewentity), [`openDialogAsPanel`](ComboboxEditor.md#opendialogaspanel), [`openDropdown`](ComboboxEditor.md#opendropdown), [`refreshSelection`](ComboboxEditor.md#refreshselection), [`renderSelectionSummary`](ComboboxEditor.md#renderselectionsummary), [`selectedItem`](ComboboxEditor.md#selecteditem), [`selectedItems`](ComboboxEditor.md#selecteditems), [`selectionLoadState`](ComboboxEditor.md#selectionloadstate), [`set_cascadeField`](ComboboxEditor.md#set_cascadefield), [`set_cascadeFrom`](ComboboxEditor.md#set_cascadefrom), [`set_cascadeValue`](ComboboxEditor.md#set_cascadevalue), [`set_filterField`](ComboboxEditor.md#set_filterfield), [`set_filterValue`](ComboboxEditor.md#set_filtervalue), [`set_readOnly`](ComboboxEditor.md#set_readonly), [`set_value`](ComboboxEditor.md#set_value), [`set_values`](ComboboxEditor.md#set_values), [`setCascadeFrom`](ComboboxEditor.md#setcascadefrom), [`setEditDialogReadOnly`](ComboboxEditor.md#seteditdialogreadonly), [`setEditValue`](ComboboxEditor.md#seteditvalue), [`setTermOnNewEntity`](ComboboxEditor.md#settermonnewentity), [`text`](ComboboxEditor.md#text), [`useCheckList`](ComboboxEditor.md#usechecklist), [`useInplaceAdd`](ComboboxEditor.md#useinplaceadd), [`value`](ComboboxEditor.md#value), [`values`](ComboboxEditor.md#values), [`createDefaultElement`](ComboboxEditor.md#createdefaultelement), [`defaults`](ComboboxEditor.md#defaults), [`filterByText`](ComboboxEditor.md#filterbytext)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
