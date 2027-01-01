[@serenity-is/corelib](../README.md) / Combobox

# Class: Combobox\<TItem\>

Defined in: [src/ui/editors/combobox.ts:181](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L181)

A combobox widget that provides searchable selection over a set of items.

## Type Parameters

### TItem

`TItem` = `any`

The item type.

## Constructors

### Constructor

> **new Combobox**\<`TItem`\>(`opt`): `Combobox`\<`TItem`\>

Defined in: [src/ui/editors/combobox.ts:194](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L194)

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

Defined in: [src/ui/editors/combobox.ts:185](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L185)

Default combobox options.

## Accessors

### container

#### Get Signature

> **get** **container**(): `HTMLElement`

Defined in: [src/ui/editors/combobox.ts:569](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L569)

Returns the combobox container element.

##### Returns

`HTMLElement`

The container element.

***

### isMultiple

#### Get Signature

> **get** **isMultiple**(): `boolean`

Defined in: [src/ui/editors/combobox.ts:593](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L593)

Whether the combobox allows multiple selection.

##### Returns

`boolean`

True when multiple.

***

### selectionLoadState

#### Get Signature

> **get** **selectionLoadState**(): `"error"` \| `"loading"` \| `"idle"`

Defined in: [src/ui/editors/combobox.ts:222](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L222)

Returns the current state of the initial selection load.
"idle" means there is no pending or failed load. It does not guarantee
that an item is currently selected.

##### Returns

`"error"` \| `"loading"` \| `"idle"`

***

### type

#### Get Signature

> **get** **type**(): `"select2"`

Defined in: [src/ui/editors/combobox.ts:579](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L579)

Returns the combobox provider type.

##### Returns

`"select2"`

The provider type, or null.

## Methods

### abortInitSelection()

> **abortInitSelection**(): `void`

Defined in: [src/ui/editors/combobox.ts:523](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L523)

Aborts any pending initial selection query.

#### Returns

`void`

***

### abortPendingQuery()

> **abortPendingQuery**(): `void`

Defined in: [src/ui/editors/combobox.ts:497](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L497)

Aborts any pending search query.

#### Returns

`void`

***

### closeDropdown()

> **closeDropdown**(): `void`

Defined in: [src/ui/editors/combobox.ts:775](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L775)

Closes the dropdown.

#### Returns

`void`

***

### dispose()

> **dispose**(): `void`

Defined in: [src/ui/editors/combobox.ts:554](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L554)

Disposes the combobox and cleans up its resources.

#### Returns

`void`

***

### ensureSelectionLoaded()

> **ensureSelectionLoaded**(): `Promise`\<`void`\>

Defined in: [src/ui/editors/combobox.ts:238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L238)

Waits for the initial selection to load, if necessary.

#### Returns

`Promise`\<`void`\>

A promise that resolves when the selection is loaded or rejects
if loading fails or is aborted. It resolves immediately when there is no
pending load.

***

### getSelectedItem()

> **getSelectedItem**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)

Defined in: [src/ui/editors/combobox.ts:608](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L608)

Returns the first selected item.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)

The selected item.

***

### getSelectedItems()

> **getSelectedItems**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

Defined in: [src/ui/editors/combobox.ts:622](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L622)

Returns all selected items.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

The selected items.

***

### getValue()

> **getValue**(): `string`

Defined in: [src/ui/editors/combobox.ts:642](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L642)

Returns the current value as a comma-separated string.

#### Returns

`string`

The value.

***

### getValues()

> **getValues**(): `string`[]

Defined in: [src/ui/editors/combobox.ts:662](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L662)

Returns the current values as an array.

#### Returns

`string`[]

The values.

***

### isUnlisted()

> **isUnlisted**(`id?`): `boolean`

Defined in: [src/ui/editors/combobox.ts:755](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L755)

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

Defined in: [src/ui/editors/combobox.ts:782](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L782)

Opens the dropdown.

#### Returns

`void`

***

### refreshSelection()

> **refreshSelection**(): `void`

Defined in: [src/ui/editors/combobox.ts:765](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L765)

Shows the current selection again, e.g. after the texts of the items are changed. It raises no change event.

#### Returns

`void`

***

### setValue()

> **setValue**(`value`, `triggerChange`): `void`

Defined in: [src/ui/editors/combobox.ts:687](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L687)

Sets the current value.

#### Parameters

##### value

`string`

The value to set.

##### triggerChange

`boolean` = `false`

When true, triggers a change event.

#### Returns

`void`

***

### setValues()

> **setValues**(`value`, `triggerChange`): `void`

Defined in: [src/ui/editors/combobox.ts:742](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L742)

Sets the current values.

#### Parameters

##### value

`string`[]

The values to set.

##### triggerChange

`boolean` = `false`

When true, triggers a change event.

#### Returns

`void`

***

### getInstance()

> `static` **getInstance**(`el`): `Combobox`

Defined in: [src/ui/editors/combobox.ts:791](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L791)

Returns the combobox instance attached to an element, or null.

#### Parameters

##### el

The element or collection.

`Element` | `ArrayLike`\<`Element`\>

#### Returns

`Combobox`

The combobox instance, or null.
