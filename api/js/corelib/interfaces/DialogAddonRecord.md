[@serenity-is/corelib](../README.md) / DialogAddonRecord

# Interface: DialogAddonRecord

Defined in: [src/ui/dialogs/dialogaddons.tsx:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L75)

The record that addons are for, see [DialogAddons.createContext](../@serenity-is/namespaces/DialogAddons/functions/createContext.md).

## Properties

### dialog?

> `optional` **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:83](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L83)

The entity dialog of the record, if it is in one.

***

### entity

> **entity**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:81](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L81)

The values of the record, which the placeholders of the texts of the addons are filled from.

***

### entityId

> **entityId**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:79](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L79)

The ID of the record, or null for a new one.

***

### entityType

> **entityType**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:77](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L77)

The entity type, e.g. "Northwind.Order".
