[@serenity-is/corelib](../README.md) / ComboboxEditor

# Class: ComboboxEditor\<P, TItem\>

Defined in: [src/ui/editors/comboboxeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx)

Base editor that renders a searchable combobox over a set of items.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Extended by

- [`EnumEditor`](EnumEditor.md)
- [`FilterFieldSelect`](FilterFieldSelect.md)
- [`FilterOperatorSelect`](FilterOperatorSelect.md)
- [`LookupEditorBase`](LookupEditorBase.md)
- [`SelectEditor`](SelectEditor.md)
- [`ServiceLookupEditorBase`](ServiceLookupEditorBase.md)

## Implements

- [`ISetEditValue`](ISetEditValue.md)
- [`IGetEditValue`](IGetEditValue.md)
- [`IStringValue`](IStringValue.md)
- [`IReadOnly`](IReadOnly.md)

## Type Parameters

### P

`P`

Widget props type.

### TItem

`TItem`

The item type.

## Constructors

### Constructor

> **new ComboboxEditor**\<`P`, `TItem`\>(`props`): `ComboboxEditor`\<`P`, `TItem`\>

Creates a combobox editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`ComboboxEditor`\<`P`, `TItem`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### cascadeLink

> `protected` **cascadeLink**: [`CascadedWidgetLink`](CascadedWidgetLink.md)\<[`Widget`](Widget.md)\<`any`\>\>

***

### domNode

> `readonly` **domNode**: `HTMLInputElement`

The hidden input element that backs the combobox editor.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### lastCreateTerm

> `protected` **lastCreateTerm**: `string`

***

### onInitNewEntity()

> **onInitNewEntity**: (`entity`) => `void`

Callback invoked to initialize a new entity for in-place add.

#### Parameters

##### entity

`TItem`

#### Returns

`void`

***

### openDialogAsPanel

> **openDialogAsPanel**: `boolean`

Whether the in-place add dialog opens as a panel.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`ISetEditValue`](ISetEditValue.md).[`[Symbol.typeInfo]`](ISetEditValue.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

***

### defaults

> `readonly` `static` **defaults**: [`ComboboxEditorDefaults`](../interfaces/ComboboxEditorDefaults.md)

The defaults of the combobox editors, see [ComboboxEditorDefaults](../interfaces/ComboboxEditorDefaults.md).

## Accessors

### cascadeField

#### Get Signature

> **get** **cascadeField**(): `string`

Returns the cascade field name.

##### Returns

`string`

The cascade field.

#### Set Signature

> **set** **cascadeField**(`value`): `void`

Sets the cascade field name.

##### Parameters

###### value

`string`

The field name used for cascading.

***

### cascadeFrom

#### Get Signature

> **get** **cascadeFrom**(): `string`

Returns the cascade-from parent id.

##### Returns

`string`

The parent id.

#### Set Signature

> **set** **cascadeFrom**(`value`): `void`

Sets the cascade-from parent id.

##### Parameters

###### value

`string`

The parent editor id to cascade from.

***

### cascadeValue

#### Get Signature

> **get** **cascadeValue**(): `any`

Returns the cascade value.

##### Returns

`any`

The cascade value.

#### Set Signature

> **set** **cascadeValue**(`value`): `void`

Sets the cascade value.

##### Parameters

###### value

`any`

The cascade value to filter by.

***

### comboboxOptions

#### Get Signature

> **get** `protected` **comboboxOptions**(): [`ComboboxCommonOptions`](../interfaces/ComboboxCommonOptions.md)

The options of the editor that the comboboxes share, see [ComboboxCommonOptions](../interfaces/ComboboxCommonOptions.md).

##### Returns

[`ComboboxCommonOptions`](../interfaces/ComboboxCommonOptions.md)

***

### filterField

#### Get Signature

> **get** **filterField**(): `string`

Returns the filter field name.

##### Returns

`string`

The filter field.

#### Set Signature

> **set** **filterField**(`value`): `void`

Sets the filter field name.

##### Parameters

###### value

`string`

The field name used for filtering.

***

### filterValue

#### Get Signature

> **get** **filterValue**(): `any`

Returns the filter value.

##### Returns

`any`

The filter value.

#### Set Signature

> **set** **filterValue**(`value`): `void`

Sets the filter value.

##### Parameters

###### value

`any`

The filter value to apply.

***

### itemById

#### Get Signature

> **get** `protected` **itemById**(): \{ \[`key`: `string`\]: [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>; \}

##### Returns

\{ \[`key`: `string`\]: [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>; \}

#### Set Signature

> **set** `protected` **itemById**(`value`): `void`

##### Parameters

###### value

\{ \[`key`: `string`\]: [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>; \}

***

### itemFilter

#### Get Signature

> **get** **itemFilter**(): (`item`) => `boolean`

A filter of the items that the editor offers, e.g. the ones that suit the value of another field. It doesn't
change the items, so the selected one is still shown when it doesn't pass. It applies to the editors whose items
are in place, e.g. a select editor, not to the ones that search them on the server.

##### Returns

(`item`) => `boolean`

###### Parameters

###### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>

#### Set Signature

> **set** **itemFilter**(`value`): `void`

##### Parameters

###### value

(`item`) => `boolean`

***

### items

#### Get Signature

> **get** **items**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

Returns the items in the editor.

##### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

The items.

#### Set Signature

> **set** **items**(`value`): `void`

Sets the items in the editor.

##### Parameters

###### value

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

The combobox items to set.

***

### selectedItem

#### Get Signature

> **get** **selectedItem**(): `TItem`

Returns the currently selected item.

##### Returns

`TItem`

The selected item, or null.

***

### selectedItems

#### Get Signature

> **get** **selectedItems**(): `TItem`[]

Returns the currently selected items.

##### Returns

`TItem`[]

The selected items.

***

### selectionLoadState

#### Get Signature

> **get** **selectionLoadState**(): `"idle"` \| `"loading"` \| `"error"`

Returns the current state of the initial selection load.
"idle" means there is no pending or failed load. It does not guarantee
that an item is currently selected.

##### Returns

`"idle"` \| `"loading"` \| `"error"`

***

### text

#### Get Signature

> **get** **text**(): `string`

Returns the display text of the current selection.

##### Returns

`string`

The comma-joined display text of the selected item(s).

***

### value

#### Get Signature

> **get** **value**(): `string`

Returns the current value.

##### Returns

`string`

The value.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the current value.

##### Parameters

###### v

`string`

The single value to set.

***

### values

#### Get Signature

> **get** **values**(): `string`[]

Returns the current values.

##### Returns

`string`[]

The values.

#### Set Signature

> **set** **values**(`value`): `void`

Sets the current values.

##### Parameters

###### value

`string`[]

The array of selected values to set.

## Methods

### abortPendingQuery()

> `protected` **abortPendingQuery**(): `void`

Aborts any pending search query.

#### Returns

`void`

***

### addInplaceCreate()

> `protected` **addInplaceCreate**(`addTitle`, `editTitle`): `void`

Adds the in-place create button.

#### Parameters

##### addTitle

`string`

Title for the add button.

##### editTitle

`string`

Title for the edit button.

#### Returns

`void`

***

### addItem()

> **addItem**(`item`): `void`

Adds an item to the editor.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>

The item to add.

#### Returns

`void`

***

### addOption()

> **addOption**(`key`, `text`, `source?`, `disabled?`): `void`

Adds an option to the editor.

#### Parameters

##### key

`string`

The option id.

##### text

`string`

The display text.

##### source?

`any`

Optional source item.

##### disabled?

`boolean`

Whether the option is disabled.

#### Returns

`void`

***

### allowClear()

> `protected` **allowClear**(): `boolean`

Whether the selection can be cleared.

#### Returns

`boolean`

True when clear is allowed.

***

### applyCheckList()

> `protected` **applyCheckList**(`opt`): `void`

Gives a checklist its options: the check boxes and the item that selects all the results of the list, and the
summary that takes the place of the choice of each selected item.

#### Parameters

##### opt

[`ComboboxOptions`](../interfaces/ComboboxOptions.md)

The options to change.

#### Returns

`void`

***

### asyncSearch()

> `protected` **asyncSearch**(`query`): `PromiseLike`\<[`ComboboxSearchResult`](../interfaces/ComboboxSearchResult.md)\<`TItem`\>\>

Performs an asynchronous search.

#### Parameters

##### query

[`ComboboxSearchQuery`](../interfaces/ComboboxSearchQuery.md)

The search query.

#### Returns

`PromiseLike`\<[`ComboboxSearchResult`](../interfaces/ComboboxSearchResult.md)\<`TItem`\>\>

A promise resolving to the search result.

***

### cascadeItems()

> `protected` **cascadeItems**(`items`): `TItem`[]

Filters items by the cascade value.

#### Parameters

##### items

`TItem`[]

The items to filter.

#### Returns

`TItem`[]

The filtered items.

***

### clearItems()

> **clearItems**(): `void`

Clears all items from the editor.

#### Returns

`void`

***

### createEditDialog()

> `protected` **createEditDialog**(`callback`): `void`

Creates an edit dialog for in-place add.

#### Parameters

##### callback

(`dlg`) => `void`

Callback invoked with the created dialog.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Disposes the combobox, unbinds the cascade link and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### editDialogDataChange()

> `protected` **editDialogDataChange**(): `void`

Hook invoked when the edit dialog data changes.

#### Returns

`void`

***

### emptyItemText()

> `protected` **emptyItemText**(): `string`

Returns the text for the empty item.

#### Returns

`string`

The empty item text.

***

### ensureSelectionLoaded()

> **ensureSelectionLoaded**(): `Promise`\<`void`\>

Waits for the current initial selection load, if necessary.

#### Returns

`Promise`\<`void`\>

A promise that resolves when the selection is loaded or rejects
if loading fails or is aborted. It resolves immediately when there is no
pending load.

***

### filterItems()

> `protected` **filterItems**(`items`): `TItem`[]

Filters items by the filter value.

#### Parameters

##### items

`TItem`[]

The items to filter.

#### Returns

`TItem`[]

The filtered items.

***

### formatCheckListContent()

> `protected` **formatCheckListContent**(`item`, `query`): `string` \| `DocumentFragment` \| `Element` \| `SVGElement`

Renders the icon of an item, when it has one, and its text, which the matching part of the search is marked in.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)

##### query

[`Select2QueryOptions`](../interfaces/Select2QueryOptions.md)

#### Returns

`string` \| `DocumentFragment` \| `Element` \| `SVGElement`

***

### formatCheckListResult()

> `protected` **formatCheckListResult**(`item`, `container`, `query`): [`JSXElement`](../type-aliases/JSXElement.md)

Renders a result of a checklist, with a check box before it, which the styles mark when it is selected.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](../interfaces/Select2QueryOptions.md)

#### Returns

[`JSXElement`](../type-aliases/JSXElement.md)

***

### formatSelectAll()

> `protected` **formatSelectAll**(`item`, `container`, `query`): [`JSXElement`](../type-aliases/JSXElement.md)

Renders the item that selects all the results of a checklist, or clears them, with a check box, and a text that
the select keeps up to date.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](../interfaces/Select2QueryOptions.md)

#### Returns

[`JSXElement`](../type-aliases/JSXElement.md)

***

### get\_cascadeField()

> `protected` **get\_cascadeField**(): `string`

Returns the cascade field name.

#### Returns

`string`

The cascade field.

***

### get\_cascadeFrom()

> `protected` **get\_cascadeFrom**(): `string`

Returns the cascade-from parent id.

#### Returns

`string`

The parent id.

***

### get\_cascadeValue()

> `protected` **get\_cascadeValue**(): `any`

Returns the cascade value.

#### Returns

`any`

The cascade value.

***

### get\_delimited()

> **get\_delimited**(): `boolean`

Returns whether the value is delimited.

#### Returns

`boolean`

True when delimited.

***

### get\_filterField()

> `protected` **get\_filterField**(): `string`

#### Returns

`string`

***

### get\_filterValue()

> `protected` **get\_filterValue**(): `any`

Returns the filter value.

#### Returns

`any`

The filter value.

***

### get\_itemByKey()

> `protected` **get\_itemByKey**(): \{ \[`key`: `string`\]: [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>; \}

Returns the item-by-id map.

#### Returns

\{ \[`key`: `string`\]: [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>; \}

The item map.

***

### get\_items()

> `protected` **get\_items**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

Returns the items in the editor.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

The items.

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### get\_text()

> `protected` **get\_text**(): `string`

Returns the display text of the current selection.

#### Returns

`string`

The text.

***

### get\_value()

> **get\_value**(): `string`

Returns the current value.

#### Returns

`string`

The value.

#### Implementation of

[`IStringValue`](IStringValue.md).[`get_value`](IStringValue.md#get_value)

***

### get\_values()

> `protected` **get\_values**(): `string`[]

Returns the current values.

#### Returns

`string`[]

The values.

***

### getCascadeFromValue()

> `protected` **getCascadeFromValue**(`parent`): `any`

Returns the cascade value from a parent widget.

#### Parameters

##### parent

[`Widget`](Widget.md)\<`any`\>

The parent widget.

#### Returns

`any`

The cascade value.

***

### getComboboxContainer()

> `protected` **getComboboxContainer**(): `HTMLElement`

Returns the combobox container element.

#### Returns

`HTMLElement`

The container element.

***

### getComboboxOptions()

> `protected` **getComboboxOptions**(): [`ComboboxOptions`](../interfaces/ComboboxOptions.md)

Returns the combobox options for this editor.

#### Returns

[`ComboboxOptions`](../interfaces/ComboboxOptions.md)

Combobox options.

***

### getCreateSearchChoice()

> **getCreateSearchChoice**(`getName`): (`s`, `results?`) => \{ `id`: `string`; `text`: `string`; \}

Returns a callback that creates a search choice for a term.

#### Parameters

##### getName

(`z`) => `string`

Optional callback to get the name of an item.

#### Returns

(`s`, `results?`) => \{ `id`: `string`; `text`: `string`; \}

The search choice callback.

##### Parameters

###### s

`string`

###### results?

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

***

### getCssClassField()

> `protected` **getCssClassField**(): `string`

Returns the field of an item that holds its CSS class, see [ComboboxCommonOptions.cssClassField](../interfaces/ComboboxCommonOptions.md#cssclassfield), which a
lookup can also tell in its script.

#### Returns

`string`

***

### getDialogType()

> `protected` **getDialogType**(): [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Returns the dialog type used for in-place add.

#### Returns

[`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

The dialog type.

***

### getDialogTypeKey()

> `protected` **getDialogTypeKey**(): `string`

[DEPRECATED] Override getDialogType() instead

#### Returns

`string`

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

### getIconField()

> `protected` **getIconField**(): `any`

Gets the name of the icon field.

#### Returns

`any`

The name of the icon field.

***

### getIdField()

> `protected` **getIdField**(): `any`

Returns the id field name.

#### Returns

`any`

The id field.

***

### getPageSize()

> `protected` **getPageSize**(): `number`

Returns the page size for paged searches.

#### Returns

`number`

The page size.

***

### getSelectedItemAsync()

> **getSelectedItemAsync**(): `Promise`\<`TItem`\>

Waits for the current initial selection load and returns the selected item.

#### Returns

`Promise`\<`TItem`\>

The selected item, or null when nothing is selected.

***

### getSelectedItemsAsync()

> **getSelectedItemsAsync**(): `Promise`\<`TItem`[]\>

Waits for the current initial selection load and returns the selected items.

#### Returns

`Promise`\<`TItem`[]\>

The selected items.

***

### getTextField()

> `protected` **getTextField**(): `any`

Returns the text field name.

#### Returns

`any`

The text field.

***

### getTextKeyField()

> `protected` **getTextKeyField**(): `string`

Returns the field of an item that holds its local text key, see [ComboboxCommonOptions.textKeyField](../interfaces/ComboboxCommonOptions.md#textkeyfield), which
a lookup can also tell in its script, e.g. one of a table that keeps its texts as keys.

#### Returns

`string`

***

### getTypeDelay()

> `protected` **getTypeDelay**(): `any`

Returns the type delay for searching.

#### Returns

`any`

The delay in milliseconds.

***

### hasAsyncSource()

> `protected` **hasAsyncSource**(): `boolean`

Whether the editor has an asynchronous item source.

#### Returns

`boolean`

True when async.

***

### initNewEntity()

> `protected` **initNewEntity**(`entity`): `void`

Initializes a new entity with cascade/filter values.

#### Parameters

##### entity

`TItem`

The new entity.

#### Returns

`void`

***

### inplaceCreateClick()

> `protected` **inplaceCreateClick**(`e`): `void`

Handles the in-place create button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

***

### isAutoComplete()

> `protected` **isAutoComplete**(): `boolean`

Whether arbitrary values are allowed.

#### Returns

`boolean`

True when auto-complete is enabled.

***

### isMultiple()

> `protected` **isMultiple**(): `boolean`

Whether multiple items can be selected.

#### Returns

`boolean`

True when multiple.

***

### itemCssClass()

> `protected` **itemCssClass**(`item`): `string`

Returns the CSS class of an item, from the field that the editor or its source gives, see
[ComboboxCommonOptions.cssClassField](../interfaces/ComboboxCommonOptions.md#cssclassfield).

#### Parameters

##### item

`any`

#### Returns

`string`

***

### itemDisabled()

> `protected` **itemDisabled**(`item`): `boolean`

Whether an item is disabled.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`boolean`

True when disabled.

***

### itemIcon()

> `protected` **itemIcon**(`item`): [`IconClassName`](../type-aliases/IconClassName.md)

Returns the icon of an item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

[`IconClassName`](../type-aliases/IconClassName.md)

The item icon.

***

### itemId()

> `protected` **itemId**(`item`): `string`

Returns the id of an item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`string`

The item id.

***

### itemText()

> `protected` **itemText**(`item`): `string`

Returns the display text of an item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`string`

The item text.

***

### keepsUnlistedValues()

> `protected` **keepsUnlistedValues**(): `boolean`

Whether values that are not in the list are kept, see [ComboboxCommonOptions.keepUnlistedValues](../interfaces/ComboboxCommonOptions.md#keepunlistedvalues).

#### Returns

`boolean`

***

### localizeItemText()

> `protected` **localizeItemText**(`text`, `source?`): `string`

Returns the text of an item, localized when the editor says which field of it holds the local text key, see
[ComboboxCommonOptions.textKeyField](../interfaces/ComboboxCommonOptions.md#textkeyfield). An item may have no text of its own, only the key, in which case its
text is what the key gives, and the key itself when there is no text for it, as a key is readable enough. A null
or an empty text is no text, which the styles show as an empty cell, not as a missing one.

#### Parameters

##### text

`string` \| `null` \| `undefined`

##### source?

`any`

#### Returns

`string`

***

### mapItem()

> `protected` **mapItem**(`item`): [`ComboboxItem`](../interfaces/ComboboxItem.md)

Maps an item to a combobox item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)

The combobox item.

***

### mapItems()

> `protected` **mapItems**(`items`): [`ComboboxItem`](../interfaces/ComboboxItem.md)[]

Maps a list of items to combobox items.

#### Parameters

##### items

`TItem`[]

The items.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)[]

The combobox items.

***

### openDropdown()

> **openDropdown**(): `void`

Opens the combobox dropdown.

#### Returns

`void`

***

### refreshSelection()

> `protected` **refreshSelection**(): `void`

Shows the selection again after the texts of the items are changed.

#### Returns

`void`

***

### renderSelectionSummary()

> `protected` **renderSelectionSummary**(`items`, `container`): `void`

Renders the selection of a checklist in one element, e.g. "A, B, C +2", with the full list in its tooltip, or
the placeholder of the editor, with [ComboboxCommonOptions.placeholderIcon](../interfaces/ComboboxCommonOptions.md#placeholdericon), when nothing is selected.

#### Parameters

##### items

[`ComboboxItem`](../interfaces/ComboboxItem.md)[]

##### container

`HTMLElement`

#### Returns

`void`

***

### set\_cascadeField()

> `protected` **set\_cascadeField**(`value`): `void`

Sets the cascade field name.

#### Parameters

##### value

`string`

The cascade field.

#### Returns

`void`

***

### set\_cascadeFrom()

> `protected` **set\_cascadeFrom**(`value`): `void`

Sets the cascade-from parent id.

#### Parameters

##### value

`string`

The parent id.

#### Returns

`void`

***

### set\_cascadeValue()

> `protected` **set\_cascadeValue**(`value`): `void`

Sets the cascade value and refreshes items.

#### Parameters

##### value

`any`

The cascade value.

#### Returns

`void`

***

### set\_filterField()

> `protected` **set\_filterField**(`value`): `void`

Sets the filter field name.

#### Parameters

##### value

`string`

The filter field.

#### Returns

`void`

***

### set\_filterValue()

> `protected` **set\_filterValue**(`value`): `void`

Sets the filter value and refreshes items.

#### Parameters

##### value

`any`

The filter value.

#### Returns

`void`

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

#### Implementation of

[`IStringValue`](IStringValue.md).[`set_value`](IStringValue.md#set_value)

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

***

### setCascadeFrom()

> `protected` **setCascadeFrom**(`value`): `void`

Sets the cascade-from parent id.

#### Parameters

##### value

`string`

The parent id.

#### Returns

`void`

***

### setEditDialogReadOnly()

> `protected` **setEditDialogReadOnly**(`dialog`): `void`

Sets the edit dialog to read-only.

#### Parameters

##### dialog

`any`

The dialog.

#### Returns

`void`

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

### setTermOnNewEntity()

> `protected` **setTermOnNewEntity**(`entity`, `term`, `dialog`): `void`

Sets the search term on a new entity.

#### Parameters

##### entity

`TItem`

The new entity.

##### term

`string`

The search term.

##### dialog

`any`

The edit dialog.

#### Returns

`void`

***

### updateItems()

> `protected` **updateItems**(): `void`

Refreshes the items in the editor.

#### Returns

`void`

***

### useCheckList()

> `protected` **useCheckList**(): `boolean`

Whether the editor shows a multiple selection as a checklist, see [ComboboxCommonOptions.checkList](../interfaces/ComboboxCommonOptions.md#checklist).

#### Returns

`boolean`

***

### useInplaceAdd()

> `protected` **useInplaceAdd**(): `boolean`

Whether in-place add is enabled.

#### Returns

`boolean`

True when enabled.

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default hidden input element for the combobox.

#### Returns

`HTMLInputElement`

The hidden input element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

***

### filterByText()

> `static` **filterByText**\<`TItem`\>(`items`, `getText`, `term`): `TItem`[]

Filters items by text, matching the term against the item text.

#### Type Parameters

##### TItem

`TItem`

#### Parameters

##### items

`TItem`[]

The items to filter.

##### getText

(`item`) => `string`

Callback that returns the text of an item.

##### term

`string`

The search term.

#### Returns

`TItem`[]

The filtered items.

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
