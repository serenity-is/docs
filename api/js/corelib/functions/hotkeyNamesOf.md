[@serenity-is/corelib](../README.md) / hotkeyNamesOf

# Function: hotkeyNamesOf()

> **hotkeyNamesOf**(`hotkey`): `string`[]

Defined in: [src/ui/widgets/toolbar.tsx:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L16)

The keys of a hotkey as the user knows them, e.g. `["Ctrl", "Shift", "S"]` for "mod+shift+s", or the symbols of the
keys on a Mac.

## Parameters

### hotkey

`string`

The hotkey, e.g. "mod+s", see `ToolButton.hotkey`.

## Returns

`string`[]

The names of its keys.
