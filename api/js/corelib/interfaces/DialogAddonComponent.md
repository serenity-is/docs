[@serenity-is/corelib](../README.md) / DialogAddonComponent

# Interface: DialogAddonComponent

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

A component that an addon shows in a tab or a dialog.

## Methods

### destroy()?

> `optional` **destroy**(): `void`

Called when the dialog is closed.

#### Returns

`void`

***

### hasUnsavedChanges()?

> `optional` **hasUnsavedChanges**(): `boolean`

Whether it has something that is written but not saved, e.g. a note that is not added yet. The dialog then asks
before it is closed or another record is loaded, as it does for the unsaved changes of its form, when it uses
the unsaved changes guard.

#### Returns

`boolean`

***

### update()?

> `optional` **update**(`context`): `void`

Called when the dialog loads another record, e.g. the next one, to show it.

#### Parameters

##### context

[`DialogAddonContext`](DialogAddonContext.md)

#### Returns

`void`
