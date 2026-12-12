[@serenity-is/corelib](../README.md) / DialogAddonContext

# Interface: DialogAddonContext

Defined in: [src/ui/dialogs/dialogaddons.tsx:54](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L54)

What a component of an addon gets: the dialog, the addon, and the record of the dialog.

## Properties

### addon

> **addon**: [`DialogAddon`](DialogAddon.md)

Defined in: [src/ui/dialogs/dialogaddons.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L58)

The addon, as its source gave it.

***

### dialog

> **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:56](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L56)

The entity dialog, or null when a page shows the addon, see [DialogAddons.createContext](../@serenity-is/namespaces/DialogAddons/functions/createContext.md).

***

### entity

> **entity**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L64)

The record of the dialog, with the values that are being edited.

***

### entityId

> **entityId**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:62](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L62)

The ID of the record of the dialog, or null for a new one.

***

### entityType

> **entityType**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:60](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L60)

The entity type of the dialog, e.g. "Northwind.Order".

***

### options

> **options**: `Record`\<`string`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:66](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L66)

The options of the addon, with the placeholders of the fields of the record filled.

## Methods

### setCount()

> **setCount**(`count`): `void`

Defined in: [src/ui/dialogs/dialogaddons.tsx:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L71)

Shows a count beside the title of the tab of the addon, e.g. how many notes the record has, or removes it with
null or zero. It does nothing for an addon that is not a tab.

#### Parameters

##### count

`number`

#### Returns

`void`
