[@serenity-is/corelib](../README.md) / SelectEditorOptions

# Interface: SelectEditorOptions

Defined in: [src/ui/editors/selecteditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/selecteditor.ts)

Options for the [SelectEditor](../classes/SelectEditor.md).

## Extends

- [`ComboboxCommonOptions`](ComboboxCommonOptions.md)

## Extended by

- [`DateYearEditorOptions`](DateYearEditorOptions.md)

## Properties

### emptyOptionText?

> `optional` **emptyOptionText**: `string`

Text for the empty option.

***

### items?

> `optional` **items**: `any`[]

Items to display; each is a value, a [value, text] pair, or an object with the fields of a combobox item, e.g.
`{ id, text, textKey, icon }`, whose text key is localized when the editor gives its field, see
[ComboboxCommonOptions.textKeyField](ComboboxCommonOptions.md#textkeyfield).

## Inherited Members

From [`ComboboxCommonOptions`](ComboboxCommonOptions.md): [`allowClear`](ComboboxCommonOptions.md#allowclear), [`autoComplete`](ComboboxCommonOptions.md#autocomplete), [`checkList`](ComboboxCommonOptions.md#checklist), [`cssClassField`](ComboboxCommonOptions.md#cssclassfield), [`delimited`](ComboboxCommonOptions.md#delimited), [`dropdownAutoWidth`](ComboboxCommonOptions.md#dropdownautowidth), [`iconField`](ComboboxCommonOptions.md#iconfield), [`keepUnlistedValues`](ComboboxCommonOptions.md#keepunlistedvalues), [`maxSummaryItems`](ComboboxCommonOptions.md#maxsummaryitems), [`minimumResultsForSearch`](ComboboxCommonOptions.md#minimumresultsforsearch), [`multiple`](ComboboxCommonOptions.md#multiple), [`placeholderIcon`](ComboboxCommonOptions.md#placeholdericon), [`selectAll`](ComboboxCommonOptions.md#selectall), [`textKeyField`](ComboboxCommonOptions.md#textkeyfield)
