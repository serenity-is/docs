[@serenity-is/corelib](../README.md) / GridRowSelectionMixinOptions

# Interface: GridRowSelectionMixinOptions

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L12)

Options for the [GridRowSelectionMixin](../classes/GridRowSelectionMixin.md).

## Properties

### selectable()?

> `optional` **selectable**: (`item`) => `boolean`

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L16)

A function that determines whether an item can be selected.

#### Parameters

##### item

`any`

#### Returns

`boolean`

***

### selectGroups?

> `optional` **selectGroups**: `boolean`

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx#L23)

Whether the checkbox of a group row selects all the rows of the group, and deselects them when
they are all selected. Defaults to `true`. Set it to `false` for the views that don't have the
rows of a group on the client, like a virtual scroll view, where the checkbox is hidden anyway
because the ids of the rows are not known, or when the groups should not be selectable at all.
