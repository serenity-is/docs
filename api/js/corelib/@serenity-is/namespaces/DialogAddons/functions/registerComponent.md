[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / registerComponent

# Function: registerComponent()

> **registerComponent**(`key`, `factory`): `void`

Defined in: [src/ui/dialogs/dialogaddons.tsx:364](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L364)

Registers a component that an addon shows, by the key that the addon gives in `Component`.

## Parameters

### key

`string`

The key, e.g. "Serenity.Pro.Extensions.AuditHistory".

### factory

[`DialogAddonFactory`](../../../../type-aliases/DialogAddonFactory.md)

Creates the component in its host element.

## Returns

`void`
