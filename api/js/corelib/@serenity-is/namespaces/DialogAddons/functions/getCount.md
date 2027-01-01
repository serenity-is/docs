[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / getCount

# Function: getCount()

> **getCount**(`context`): `Promise`\<`number` \| `null` \| `undefined`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

Gets the count of an addon whose component is not created yet, see [DialogAddonComponentOptions.count](../../../../interfaces/DialogAddonComponentOptions.md#count).

## Parameters

### context

[`DialogAddonContext`](../../../../interfaces/DialogAddonContext.md)

## Returns

`Promise`\<`number` \| `null` \| `undefined`\>

The count, null when it has none, or undefined when it can't be read.
