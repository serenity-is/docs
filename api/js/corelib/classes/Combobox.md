[@serenity-is/corelib](../README.md) / Combobox

# Class: Combobox\<TItem\>

Defined in: [src/ui/editors/combobox.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts)

A combobox widget that provides searchable selection over a set of items.

## Type Parameters

### TItem

`TItem` = `any`

The item type.

## Constructors

### Constructor

> **new Combobox**\<`TItem`\>(`opt`): `Combobox`\<`TItem`\>

Creates a combobox.

#### Parameters

##### opt

[`ComboboxOptions`](../interfaces/ComboboxOptions.md)

Combobox options.

#### Returns

`Combobox`\<`TItem`\>

## Properties

### defaults

> `static` **defaults**: [`ComboboxOptions`](../interfaces/ComboboxOptions.md)

Default combobox options.

## Accessors

### container

#### Get Signature

> **get** **container**(): `HTMLElement`

Returns the combobox container element.

##### Returns

`HTMLElement`

The container element.

***

### isMultiple

#### Get Signature

> **get** **isMultiple**(): `boolean`

Whether the combobox allows multiple selection.

##### Returns

`boolean`

True when multiple.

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

### type

#### Get Signature

> **get** **type**(): [`ComboboxType`](../type-aliases/ComboboxType.md)

Returns the combobox provider type.

##### Returns

[`ComboboxType`](../type-aliases/ComboboxType.md)

The provider type, or null.

## Methods

### abortInitSelection()

> **abortInitSelection**(): `void`

Aborts any pending initial selection query.

#### Returns

`void`

***

### abortPendingQuery()

> **abortPendingQuery**(): `void`

Aborts any pending search query.

#### Returns

`void`

***

### closeDropdown()

> **closeDropdown**(): `void`

Closes the dropdown.

#### Returns

`void`

***

### dispose()

> **dispose**(): `void`

Disposes the combobox and cleans up its resources.

#### Returns

`void`

***

### ensureSelectionLoaded()

> **ensureSelectionLoaded**(): `Promise`\<`void`\>

Waits for the initial selection to load, if necessary.

#### Returns

`Promise`\<`void`\>

A promise that resolves when the selection is loaded or rejects
if loading fails or is aborted. It resolves immediately when there is no
pending load.

***

### getSelectedItem()

> **getSelectedItem**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)

Returns the first selected item.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)

The selected item.

***

### getSelectedItems()

> **getSelectedItems**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)[]

Returns all selected items.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)[]

The selected items.

***

### getValue()

> **getValue**(): `string`

Returns the current value as a comma-separated string.

#### Returns

`string`

The value.

***

### getValues()

> **getValues**(): `string`[]

Returns the current values as an array.

#### Returns

`string`[]

The values.

***

### isUnlisted()

> **isUnlisted**(`id?`): `boolean`

Whether a selected value is shown as one that is not in the list, see [ComboboxOptions.keepUnlistedValues](../interfaces/ComboboxOptions.md#keepunlistedvalues).

#### Parameters

##### id?

`string`

The value, or none for any of the selected ones.

#### Returns

`boolean`

***

### openDropdown()

> **openDropdown**(): `void`

Opens the dropdown.

#### Returns

`void`

***

### refreshSelection()

> **refreshSelection**(): `void`

Shows the current selection again, e.g. after the texts of the items are changed. It raises no change event.

#### Returns

`void`

***

### setValue()

> **setValue**(`value`, `triggerChange?`): `void`

Sets the current value.

#### Parameters

##### value

`string`

The value to set.

##### triggerChange?

`boolean` = `false`

When true, triggers a change event.

#### Returns

`void`

***

### setValues()

> **setValues**(`value`, `triggerChange?`): `void`

Sets the current values.

#### Parameters

##### value

`string`[]

The values to set.

##### triggerChange?

`boolean` = `false`

When true, triggers a change event.

#### Returns

`void`

***

### getInstance()

> `static` **getInstance**(`el`): `Combobox`

Returns the combobox instance attached to an element, or null.

#### Parameters

##### el

`Element` \| `ArrayLike`\<`Element`\>

The element or collection.

#### Returns

`Combobox`

The combobox instance, or null.
