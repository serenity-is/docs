[@serenity-is/corelib](../README.md) / DialogAddonRecord

# Interface: DialogAddonRecord

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

The record that addons are for, see [DialogAddons.createContext](../@serenity-is/namespaces/DialogAddons/functions/createContext.md).

## Properties

### dialog?

> `optional` **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\> \| `null`

The entity dialog of the record, if it is in one.

***

### entity

> **entity**: `any`

The values of the record, which the placeholders of the texts of the addons are filled from.

***

### entityId

> **entityId**: `any`

The ID of the record, or null for a new one.

***

### entityType

> **entityType**: `string`

The entity type, e.g. "Northwind.Order".
