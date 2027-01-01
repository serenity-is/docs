[@serenity-is/corelib](../README.md) / DialogAddonContext

# Interface: DialogAddonContext

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

What a component of an addon gets: the dialog, the addon, and the record of the dialog.

## Properties

### addon

> **addon**: [`DialogAddon`](DialogAddon.md)

The addon, as its source gave it.

***

### dialog

> **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\> \| `null`

The entity dialog, or null when a page shows the addon, see [DialogAddons.createContext](../@serenity-is/namespaces/DialogAddons/functions/createContext.md).

***

### entity

> **entity**: `any`

The record of the dialog, with the values that are being edited.

***

### entityId

> **entityId**: `any`

The ID of the record of the dialog, or null for a new one.

***

### entityType

> **entityType**: `string`

The entity type of the dialog, e.g. "Northwind.Order".

***

### options

> **options**: `Record`\<`string`, `any`\>

The options of the addon, with the placeholders of the fields of the record filled.

## Methods

### setCount()

> **setCount**(`count`): `void`

Shows a count beside the title of the tab of the addon, e.g. how many notes the record has, or removes it with
null or zero. It does nothing for an addon that is not a tab.

#### Parameters

##### count

`number` \| `null`

#### Returns

`void`
