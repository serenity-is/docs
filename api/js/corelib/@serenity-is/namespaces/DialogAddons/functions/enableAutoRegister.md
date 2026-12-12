[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / enableAutoRegister

# Function: enableAutoRegister()

> **enableAutoRegister**(`registerHandler?`): `void`

Defined in: [src/ui/dialogs/dialogaddons.tsx:417](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L417)

Adds the addons to every entity dialog that is created from then on. A handler can change an addon for a dialog,
or leave it out with `cancel`. It is not called for the pages that show addons, see [getAddons](getAddons.md), which have
options of their own for that.

## Parameters

### registerHandler?

(`args`) => `void`

## Returns

`void`
