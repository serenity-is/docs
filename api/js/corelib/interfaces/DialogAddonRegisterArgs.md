[@serenity-is/corelib](../README.md) / DialogAddonRegisterArgs

# Interface: DialogAddonRegisterArgs

Defined in: [src/ui/dialogs/dialogaddons.tsx:123](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L123)

The arguments of the handler of [DialogAddons.enableAutoRegister](../@serenity-is/namespaces/DialogAddons/functions/enableAutoRegister.md), which can change or cancel an addon.

## Properties

### addon

> **addon**: [`DialogAddon`](DialogAddon.md)

Defined in: [src/ui/dialogs/dialogaddons.tsx:126](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L126)

A copy of the addon, which the handler may change for the dialog.

***

### cancel

> **cancel**: `boolean`

Defined in: [src/ui/dialogs/dialogaddons.tsx:128](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L128)

Set to true to leave the addon out of the dialog.

***

### dialog

> **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:124](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L124)
