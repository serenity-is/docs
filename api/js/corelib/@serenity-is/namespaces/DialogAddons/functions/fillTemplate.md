[@serenity-is/corelib](../../../../README.md) / [DialogAddons](../README.md) / fillTemplate

# Function: fillTemplate()

> **fillTemplate**(`template`, `data`, `encode?`): `string` \| `null`

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

Fills the placeholders of the fields of a record in a text, e.g. "~/Customer?id={CustomerID}", URL-encoded when it
is an address.

## Parameters

### template

`string` \| `null` \| `undefined`

### data

`any`

### encode?

`boolean` = `false`

## Returns

`string` \| `null`

The text, or null when a placeholder has no value, so that what it is for is not shown until it has one.
