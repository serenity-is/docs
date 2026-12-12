[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / getAddons

# Function: getAddons()

> **getAddons**(`entityType`): `Promise`\<[`DialogAddon`](../../../../interfaces/DialogAddon.md)[]\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:458](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L458)

Gets the addons of an entity type from the sources, in their order, for a page that shows a record without an
entity dialog and places the addons itself. It should show the components that [supportsPages](supportsPages.md) only. The
entity dialogs take theirs by [enableAutoRegister](enableAutoRegister.md).

## Parameters

### entityType

`string`

The entity type, e.g. "Administration.User".

## Returns

`Promise`\<[`DialogAddon`](../../../../interfaces/DialogAddon.md)[]\>

Copies of the addons, which the caller may change; none when they can't be read.
