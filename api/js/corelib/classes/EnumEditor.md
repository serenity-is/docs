[@serenity-is/corelib](../README.md) / EnumEditor

# Class: EnumEditor\<P\>

Defined in: [src/ui/editors/enumeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/enumeditor.ts)

An editor that renders a select of enum values.

## Extends

- [`ComboboxEditor`](ComboboxEditor.md)\<`P`, [`ComboboxItem`](../interfaces/ComboboxItem.md)\>

## Type Parameters

### P

`P` *extends* [`EnumEditorOptions`](../interfaces/EnumEditorOptions.md) = [`EnumEditorOptions`](../interfaces/EnumEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new EnumEditor**\<`P`\>(`props`): `EnumEditor`\<`P`\>

Creates an enum editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`EnumEditor`\<`P`\>

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`constructor`](ComboboxEditor.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`[Symbol.typeInfo]`](ComboboxEditor.md#symboltypeinfo)

## Accessors

### flagsValue

#### Get Signature

> **get** **flagsValue**(): `number` \| `null`

Gets or sets the value of a set of flags with the multiple option, which is the members selected OR-ed together, or null when
none is selected. Setting it selects the members that show it:
- for a checklist, see the checkList option, every member whose bits are all in the value, so that the check box of a member
  combining others, like SourceAdapter, is checked when they are, as each check box tells whether its bits are set;
- otherwise, the fewest members that make it, so that there is a choice for each: the ones combining others first, the larger
  first, as long as all their bits are in the value and some are not covered yet, and then the single bits left.
The selection that the user makes is shown the same way, see normalizeFlags, so that it is shown as it is after the value is
saved and loaded.

##### Returns

`number` \| `null`

#### Set Signature

> **set** **flagsValue**(`value`): `void`

##### Parameters

###### value

`number` \| `string` \| `null`

## Methods

### allowClear()

> `protected` **allowClear**(): `boolean`

Whether the editor allows clearing the selection.

#### Returns

`boolean`

True when clear is allowed.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`allowClear`](ComboboxEditor.md#allowclear)

***

### flagsSelectionOf()

> `protected` **flagsSelectionOf**(`flags`): `string`[]

Returns the members that show a value of a set of flags, see [flagsValue](#flagsvalue), in the order of the members.

#### Parameters

##### flags

`number`

The value.

#### Returns

`string`[]

***

### get\_value()

> **get\_value**(): `string`

Gets the value, which is the one set while a lazy loaded enum is loading, see [set\_value](#set_value).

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

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Gets the edit value into a target object, which is a number for several members of a set of flags.

#### Parameters

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

##### target

`any`

The target object.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`getEditValue`](ComboboxEditor.md#geteditvalue)

***

### isFlags()

> `protected` **isFlags**(): `boolean`

Whether the enum is a set of flags, by the flags option, or else by the registration of the enum, when it is already
loaded.

#### Returns

`boolean`

True for a set of flags.

***

### isMultipleFlags()

> `protected` **isMultipleFlags**(): `boolean`

Whether several members of a set of flags are selected, whose value is the number they make together.

#### Returns

`boolean`

True for a set of flags with the multiple option.

***

### mapEnum()

> `protected` **mapEnum**(`value`, `opt`): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>

Maps an enum value to a combobox item.

#### Parameters

##### value

`number` \| `string`

The enum value.

##### opt

`object`

The enum key and type.

###### enumKey

`string`

###### enumType

`any`

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>

The combobox item representing the enum value.

***

### mapIcon()

> `protected` **mapIcon**(`value`, `opt`): [`IconClassName`](../type-aliases/IconClassName.md) \| `undefined`

Maps an enum value to an icon class name.

#### Parameters

##### value

`number` \| `string`

The enum value.

##### opt

`object`

The enum key and type.

###### enumKey

`string`

###### enumType

`any`

#### Returns

[`IconClassName`](../type-aliases/IconClassName.md) \| `undefined`

The icon class name representing the enum value, or undefined if none.

***

### normalizeFlags()

> `protected` **normalizeFlags**(): `void`

Shows the selection of a set of flags with the multiple option as it is after its value is saved and loaded, see
[flagsValue](#flagsvalue), after the user changes it: the value is the one before, with the bits of the members that were
selected, and without the ones of the members that were unselected, so that unselecting a member combining others, e.g.
one whose check box is checked as its bits are set, removes its bits, instead of leaving them to the others.

#### Returns

`void`

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the value. While a lazy loaded enum is loading, the value is kept and selected when its items arrive.

#### Parameters

##### value

`string`

The value.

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

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

Sets the edit value from a source object, which is a number for several members of a set of flags.

#### Parameters

##### source

`any`

The source object.

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

#### Returns

`void`

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`setEditValue`](ComboboxEditor.md#seteditvalue)

***

### updateItems()

> `protected` **updateItems**(): `void` \| `PromiseLike`\<`void`\>

Loads the enum values into the editor.

#### Returns

`void` \| `PromiseLike`\<`void`\>

Void or a promise that resolves when items are loaded.

#### Overrides

[`ComboboxEditor`](ComboboxEditor.md).[`updateItems`](ComboboxEditor.md#updateitems)

## Inherited Members

From [`ComboboxEditor`](ComboboxEditor.md): [`abortPendingQuery`](ComboboxEditor.md#abortpendingquery), [`addInplaceCreate`](ComboboxEditor.md#addinplacecreate), [`addItem`](ComboboxEditor.md#additem), [`addOption`](ComboboxEditor.md#addoption), [`applyCheckList`](ComboboxEditor.md#applychecklist), [`asyncSearch`](ComboboxEditor.md#asyncsearch), [`cascadeField`](ComboboxEditor.md#cascadefield), [`cascadeFrom`](ComboboxEditor.md#cascadefrom), [`cascadeItems`](ComboboxEditor.md#cascadeitems), [`cascadeLink`](ComboboxEditor.md#cascadelink), [`cascadeValue`](ComboboxEditor.md#cascadevalue), [`clearItems`](ComboboxEditor.md#clearitems), [`comboboxOptions`](ComboboxEditor.md#comboboxoptions), [`createEditDialog`](ComboboxEditor.md#createeditdialog), [`destroy`](ComboboxEditor.md#destroy), [`domNode`](ComboboxEditor.md#domnode), [`editDialogDataChange`](ComboboxEditor.md#editdialogdatachange), [`emptyItemText`](ComboboxEditor.md#emptyitemtext), [`ensureSelectionLoaded`](ComboboxEditor.md#ensureselectionloaded), [`filterField`](ComboboxEditor.md#filterfield), [`filterItems`](ComboboxEditor.md#filteritems), [`filterValue`](ComboboxEditor.md#filtervalue), [`formatCheckListContent`](ComboboxEditor.md#formatchecklistcontent), [`formatCheckListResult`](ComboboxEditor.md#formatchecklistresult), [`formatSelectAll`](ComboboxEditor.md#formatselectall), [`get_cascadeField`](ComboboxEditor.md#get_cascadefield), [`get_cascadeFrom`](ComboboxEditor.md#get_cascadefrom), [`get_cascadeValue`](ComboboxEditor.md#get_cascadevalue), [`get_delimited`](ComboboxEditor.md#get_delimited), [`get_filterField`](ComboboxEditor.md#get_filterfield), [`get_filterValue`](ComboboxEditor.md#get_filtervalue), [`get_itemByKey`](ComboboxEditor.md#get_itembykey), [`get_items`](ComboboxEditor.md#get_items), [`get_readOnly`](ComboboxEditor.md#get_readonly), [`get_text`](ComboboxEditor.md#get_text), [`getCascadeFromValue`](ComboboxEditor.md#getcascadefromvalue), [`getComboboxContainer`](ComboboxEditor.md#getcomboboxcontainer), [`getComboboxOptions`](ComboboxEditor.md#getcomboboxoptions), [`getCreateSearchChoice`](ComboboxEditor.md#getcreatesearchchoice), [`getCssClassField`](ComboboxEditor.md#getcssclassfield), [`getDialogType`](ComboboxEditor.md#getdialogtype), [`getDialogTypeKey`](ComboboxEditor.md#getdialogtypekey), [`getIconField`](ComboboxEditor.md#geticonfield), [`getIdField`](ComboboxEditor.md#getidfield), [`getPageSize`](ComboboxEditor.md#getpagesize), [`getSelectedItemAsync`](ComboboxEditor.md#getselecteditemasync), [`getSelectedItemsAsync`](ComboboxEditor.md#getselecteditemsasync), [`getTextField`](ComboboxEditor.md#gettextfield), [`getTextKeyField`](ComboboxEditor.md#gettextkeyfield), [`getTypeDelay`](ComboboxEditor.md#gettypedelay), [`hasAsyncSource`](ComboboxEditor.md#hasasyncsource), [`initNewEntity`](ComboboxEditor.md#initnewentity), [`inplaceCreateClick`](ComboboxEditor.md#inplacecreateclick), [`isAutoComplete`](ComboboxEditor.md#isautocomplete), [`isMultiple`](ComboboxEditor.md#ismultiple), [`itemById`](ComboboxEditor.md#itembyid), [`itemCssClass`](ComboboxEditor.md#itemcssclass), [`itemDisabled`](ComboboxEditor.md#itemdisabled), [`itemFilter`](ComboboxEditor.md#itemfilter), [`itemIcon`](ComboboxEditor.md#itemicon), [`itemId`](ComboboxEditor.md#itemid), [`items`](ComboboxEditor.md#items), [`itemText`](ComboboxEditor.md#itemtext), [`keepsUnlistedValues`](ComboboxEditor.md#keepsunlistedvalues), [`lastCreateTerm`](ComboboxEditor.md#lastcreateterm), [`localizeItemText`](ComboboxEditor.md#localizeitemtext), [`mapItem`](ComboboxEditor.md#mapitem), [`mapItems`](ComboboxEditor.md#mapitems), [`onInitNewEntity`](ComboboxEditor.md#oninitnewentity), [`openDialogAsPanel`](ComboboxEditor.md#opendialogaspanel), [`openDropdown`](ComboboxEditor.md#opendropdown), [`refreshSelection`](ComboboxEditor.md#refreshselection), [`renderSelectionSummary`](ComboboxEditor.md#renderselectionsummary), [`selectedItem`](ComboboxEditor.md#selecteditem), [`selectedItems`](ComboboxEditor.md#selecteditems), [`selectionLoadState`](ComboboxEditor.md#selectionloadstate), [`set_cascadeField`](ComboboxEditor.md#set_cascadefield), [`set_cascadeFrom`](ComboboxEditor.md#set_cascadefrom), [`set_cascadeValue`](ComboboxEditor.md#set_cascadevalue), [`set_filterField`](ComboboxEditor.md#set_filterfield), [`set_filterValue`](ComboboxEditor.md#set_filtervalue), [`set_readOnly`](ComboboxEditor.md#set_readonly), [`setCascadeFrom`](ComboboxEditor.md#setcascadefrom), [`setEditDialogReadOnly`](ComboboxEditor.md#seteditdialogreadonly), [`setTermOnNewEntity`](ComboboxEditor.md#settermonnewentity), [`text`](ComboboxEditor.md#text), [`useCheckList`](ComboboxEditor.md#usechecklist), [`useInplaceAdd`](ComboboxEditor.md#useinplaceadd), [`value`](ComboboxEditor.md#value), [`values`](ComboboxEditor.md#values), [`createDefaultElement`](ComboboxEditor.md#createdefaultelement), [`defaults`](ComboboxEditor.md#defaults), [`filterByText`](ComboboxEditor.md#filterbytext)

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
