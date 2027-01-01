[@serenity-is/corelib](../README.md) / EnumEditorOptions

# Interface: EnumEditorOptions

Defined in: [src/ui/editors/enumeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/enumeditor.ts)

Options for the [EnumEditor](../classes/EnumEditor.md).

## Extends

- [`ComboboxCommonOptions`](ComboboxCommonOptions.md)

## Properties

### enumKey?

> `optional` **enumKey**: `string`

Key of the enum to load items from.

***

### enumType?

> `optional` **enumType**: `any`

The enum type to load items from.

***

### flags?

> `optional` **flags**: `boolean`

Whether the enum is a set of flags, like a [Flags] enum on the server side. Along with the multiple option, the value is a
number, the members selected OR-ed together, or null for none, and the members combining others, like SourceAdapter of the
list request capabilities, are offered too, while none (zero) is not. Without multiple, a single member is selected as usual.
When it is not set, it is what the enum is registered with, see the enumFlags option of registerEnum.

## Inherited Members

From [`ComboboxCommonOptions`](ComboboxCommonOptions.md): [`allowClear`](ComboboxCommonOptions.md#allowclear), [`autoComplete`](ComboboxCommonOptions.md#autocomplete), [`checkList`](ComboboxCommonOptions.md#checklist), [`cssClassField`](ComboboxCommonOptions.md#cssclassfield), [`delimited`](ComboboxCommonOptions.md#delimited), [`dropdownAutoWidth`](ComboboxCommonOptions.md#dropdownautowidth), [`iconField`](ComboboxCommonOptions.md#iconfield), [`keepUnlistedValues`](ComboboxCommonOptions.md#keepunlistedvalues), [`maxSummaryItems`](ComboboxCommonOptions.md#maxsummaryitems), [`minimumResultsForSearch`](ComboboxCommonOptions.md#minimumresultsforsearch), [`multiple`](ComboboxCommonOptions.md#multiple), [`placeholderIcon`](ComboboxCommonOptions.md#placeholdericon), [`selectAll`](ComboboxCommonOptions.md#selectall), [`textKeyField`](ComboboxCommonOptions.md#textkeyfield)
