[@serenity-is/corelib](../README.md) / DialogAddonComponentOptions

# Interface: DialogAddonComponentOptions

Defined in: [src/ui/dialogs/dialogaddons.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx)

More about a component of an addon, see [DialogAddons.registerComponent](../@serenity-is/namespaces/DialogAddons/functions/registerComponent.md).

## Properties

### count()?

> `optional` **count**: (`context`) => `number` \| `null` \| `PromiseLike`\<`number` \| `null`\>

Gives the count that is shown beside the title of the tab of the addon before the tab is opened, e.g. how many
notes the record has. It is asked for every record that the dialog loads, until the tab is opened and its
component is created, which then sets the count itself, see [DialogAddonContext.setCount](DialogAddonContext.md#setcount).

#### Parameters

##### context

[`DialogAddonContext`](DialogAddonContext.md)

#### Returns

`number` \| `null` \| `PromiseLike`\<`number` \| `null`\>

***

### pages?

> `optional` **pages**: `boolean`

Whether a page that shows a record without an entity dialog, e.g. the one of the users or the roles, shows the
component too. The `dialog` of its context is null there. It is false by default, so a component that needs the
dialog is shown in the dialogs only.
