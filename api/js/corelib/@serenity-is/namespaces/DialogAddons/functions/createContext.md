[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / createContext

# Function: createContext()

> **createContext**(`addon`, `record`, `setCount?`): [`DialogAddonContext`](../../../../interfaces/DialogAddonContext.md)

Defined in: [src/ui/dialogs/dialogaddons.tsx:468](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L468)

Creates the context of an addon for a record, which [createComponent](createComponent.md), [getCount](getCount.md) and [open](open.md) take.

## Parameters

### addon

[`DialogAddon`](../../../../interfaces/DialogAddon.md)

The addon.

### record

[`DialogAddonRecord`](../../../../interfaces/DialogAddonRecord.md)

The record that it is for.

### setCount?

(`count`) => `void`

Shows the count of the addon, e.g. beside the title of its tab.

## Returns

[`DialogAddonContext`](../../../../interfaces/DialogAddonContext.md)
