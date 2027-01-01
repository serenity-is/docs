[@serenity-is/corelib](../README.md) / DialogAddonRegisterArgs

# Interface: DialogAddonRegisterArgs

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

The arguments of the handler of [DialogAddons.enableAutoRegister](../@serenity-is/namespaces/DialogAddons/functions/enableAutoRegister.md), which can change or cancel an addon.

## Properties

### addon

> **addon**: [`DialogAddon`](DialogAddon.md)

A copy of the addon, which the handler may change for the dialog.

***

### cancel

> **cancel**: `boolean`

Set to true to leave the addon out of the dialog.

***

### dialog

> **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

