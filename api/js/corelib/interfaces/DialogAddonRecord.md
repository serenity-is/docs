[@serenity-is/corelib](../README.md) / DialogAddonRecord

# Interface: DialogAddonRecord

Defined in: [src/ui/dialogs/dialogaddons.tsx:76](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L76)

The record that addons are for, see [DialogAddons.createContext](../@serenity-is/namespaces/DialogAddons/functions/createContext.md).

## Properties

### dialog?

> `optional` **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:84](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L84)

The entity dialog of the record, if it is in one.

***

### entity

> **entity**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:82](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L82)

The values of the record, which the placeholders of the texts of the addons are filled from.

***

### entityId

> **entityId**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:80](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L80)

The ID of the record, or null for a new one.

***

### entityType

> **entityType**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L78)

The entity type, e.g. "Northwind.Order".
