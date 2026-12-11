[@serenity-is/corelib](../README.md) / DialogAddonComponentOptions

# Interface: DialogAddonComponentOptions

Defined in: [src/ui/dialogs/dialogaddons.tsx:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L92)

More about a component of an addon, see [DialogAddons.registerComponent](../@serenity-is/namespaces/DialogAddons/functions/registerComponent.md).

## Properties

### count()?

> `optional` **count**: (`context`) => `number` \| `PromiseLike`\<`number`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L98)

Gives the count that is shown beside the title of the tab of the addon before the tab is opened, e.g. how many
notes the record has. It is asked for every record that the dialog loads, until the tab is opened and its
component is created, which then sets the count itself, see [DialogAddonContext.setCount](DialogAddonContext.md#setcount).

#### Parameters

##### context

[`DialogAddonContext`](DialogAddonContext.md)

#### Returns

`number` \| `PromiseLike`\<`number`\>
