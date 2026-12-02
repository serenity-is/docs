[@serenity-is/corelib](../README.md) / DialogAddonContext

# Interface: DialogAddonContext

Defined in: [src/ui/dialogs/dialogaddons.tsx:55](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L55)

What a component of an addon gets: the dialog, the addon, and the record of the dialog.

## Properties

### addon

> **addon**: [`DialogAddon`](DialogAddon.md)

Defined in: [src/ui/dialogs/dialogaddons.tsx:59](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L59)

The addon, as its source gave it.

***

### dialog

> **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:57](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L57)

The entity dialog.

***

### entity

> **entity**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:65](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L65)

The record of the dialog, with the values that are being edited.

***

### entityId

> **entityId**: `any`

Defined in: [src/ui/dialogs/dialogaddons.tsx:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L63)

The ID of the record of the dialog, or null for a new one.

***

### entityType

> **entityType**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:61](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L61)

The entity type of the dialog, e.g. "Northwind.Order".

***

### options

> **options**: `Record`\<`string`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:67](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L67)

The options of the addon, with the placeholders of the fields of the record filled.
