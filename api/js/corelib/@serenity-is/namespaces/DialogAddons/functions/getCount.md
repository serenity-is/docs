[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / getCount

# Function: getCount()

> **getCount**(`context`): `Promise`\<`number`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:508](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L508)

Gets the count of an addon whose component is not created yet, see [DialogAddonComponentOptions.count](../../../../interfaces/DialogAddonComponentOptions.md#count).

## Parameters

### context

[`DialogAddonContext`](../../../../interfaces/DialogAddonContext.md)

## Returns

`Promise`\<`number`\>

The count, null when it has none, or undefined when it can't be read.
