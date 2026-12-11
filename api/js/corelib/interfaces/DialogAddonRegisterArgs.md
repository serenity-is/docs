[@serenity-is/corelib](../README.md) / DialogAddonRegisterArgs

# Interface: DialogAddonRegisterArgs

Defined in: [src/ui/dialogs/dialogaddons.tsx:105](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L105)

The arguments of the handler of [DialogAddons.enableAutoRegister](../@serenity-is/namespaces/DialogAddons/functions/enableAutoRegister.md), which can change or cancel an addon.

## Properties

### addon

> **addon**: [`DialogAddon`](DialogAddon.md)

Defined in: [src/ui/dialogs/dialogaddons.tsx:108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L108)

A copy of the addon, which the handler may change for the dialog.

***

### cancel

> **cancel**: `boolean`

Defined in: [src/ui/dialogs/dialogaddons.tsx:110](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L110)

Set to true to leave the addon out of the dialog.

***

### dialog

> **dialog**: [`EntityDialog`](../classes/EntityDialog.md)\<`any`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L106)
