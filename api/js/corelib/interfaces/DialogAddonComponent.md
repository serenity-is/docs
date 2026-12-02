[@serenity-is/corelib](../README.md) / DialogAddonComponent

# Interface: DialogAddonComponent

Defined in: [src/ui/dialogs/dialogaddons.tsx:71](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L71)

A component that an addon shows in a tab or a dialog.

## Methods

### destroy()?

> `optional` **destroy**(): `void`

Defined in: [src/ui/dialogs/dialogaddons.tsx:75](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L75)

Called when the dialog is closed.

#### Returns

`void`

***

### update()?

> `optional` **update**(`context`): `void`

Defined in: [src/ui/dialogs/dialogaddons.tsx:73](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L73)

Called when the dialog loads another record, e.g. the next one, to show it.

#### Parameters

##### context

[`DialogAddonContext`](DialogAddonContext.md)

#### Returns

`void`
