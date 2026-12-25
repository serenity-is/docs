[@serenity-is/corelib](../README.md) / Combobox

# Class: Combobox\<TItem\>

Defined in: [src/ui/editors/combobox.ts:143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L143)

A combobox widget that provides searchable selection over a set of items.

## Type Parameters

### TItem

`TItem` = `any`

The item type.

## Constructors

### Constructor

> **new Combobox**\<`TItem`\>(`opt`): `Combobox`\<`TItem`\>

Defined in: [src/ui/editors/combobox.ts:156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L156)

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

Defined in: [src/ui/editors/combobox.ts:147](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L147)

Default combobox options.

## Accessors

### container

#### Get Signature

> **get** **container**(): `HTMLElement`

Defined in: [src/ui/editors/combobox.ts:518](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L518)

Returns the combobox container element.

##### Returns

`HTMLElement`

The container element.

***

### isMultiple

#### Get Signature

> **get** **isMultiple**(): `boolean`

Defined in: [src/ui/editors/combobox.ts:542](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L542)

Whether the combobox allows multiple selection.

##### Returns

`boolean`

True when multiple.

***

### selectionLoadState

#### Get Signature

> **get** **selectionLoadState**(): `"error"` \| `"loading"` \| `"idle"`

Defined in: [src/ui/editors/combobox.ts:183](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L183)

Returns the current state of the initial selection load.
"idle" means there is no pending or failed load. It does not guarantee
that an item is currently selected.

##### Returns

`"error"` \| `"loading"` \| `"idle"`

***

### type

#### Get Signature

> **get** **type**(): `"select2"`

Defined in: [src/ui/editors/combobox.ts:528](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L528)

Returns the combobox provider type.

##### Returns

`"select2"`

The provider type, or null.

## Methods

### abortInitSelection()

> **abortInitSelection**(): `void`

Defined in: [src/ui/editors/combobox.ts:472](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L472)

Aborts any pending initial selection query.

#### Returns

`void`

***

### abortPendingQuery()

> **abortPendingQuery**(): `void`

Defined in: [src/ui/editors/combobox.ts:446](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L446)

Aborts any pending search query.

#### Returns

`void`

***

### closeDropdown()

> **closeDropdown**(): `void`

Defined in: [src/ui/editors/combobox.ts:707](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L707)

Closes the dropdown.

#### Returns

`void`

***

### dispose()

> **dispose**(): `void`

Defined in: [src/ui/editors/combobox.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L503)

Disposes the combobox and cleans up its resources.

#### Returns

`void`

***

### ensureSelectionLoaded()

> **ensureSelectionLoaded**(): `Promise`\<`void`\>

Defined in: [src/ui/editors/combobox.ts:199](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L199)

Waits for the initial selection to load, if necessary.

#### Returns

`Promise`\<`void`\>

A promise that resolves when the selection is loaded or rejects
if loading fails or is aborted. It resolves immediately when there is no
pending load.

***

### getSelectedItem()

> **getSelectedItem**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)

Defined in: [src/ui/editors/combobox.ts:557](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L557)

Returns the first selected item.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)

The selected item.

***

### getSelectedItems()

> **getSelectedItems**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

Defined in: [src/ui/editors/combobox.ts:571](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L571)

Returns all selected items.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

The selected items.

***

### getValue()

> **getValue**(): `string`

Defined in: [src/ui/editors/combobox.ts:591](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L591)

Returns the current value as a comma-separated string.

#### Returns

`string`

The value.

***

### getValues()

> **getValues**(): `string`[]

Defined in: [src/ui/editors/combobox.ts:611](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L611)

Returns the current values as an array.

#### Returns

`string`[]

The values.

***

### openDropdown()

> **openDropdown**(): `void`

Defined in: [src/ui/editors/combobox.ts:714](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L714)

Opens the dropdown.

#### Returns

`void`

***

### refreshSelection()

> **refreshSelection**(): `void`

Defined in: [src/ui/editors/combobox.ts:697](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L697)

Shows the current selection again, e.g. after the texts of the items are changed. It raises no change event.

#### Returns

`void`

***

### setValue()

> **setValue**(`value`, `triggerChange`): `void`

Defined in: [src/ui/editors/combobox.ts:636](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L636)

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

Defined in: [src/ui/editors/combobox.ts:685](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L685)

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

Defined in: [src/ui/editors/combobox.ts:723](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/combobox.ts#L723)

Returns the combobox instance attached to an element, or null.

#### Parameters

##### el

The element or collection.

`Element` | `ArrayLike`\<`Element`\>

#### Returns

`Combobox`

The combobox instance, or null.
