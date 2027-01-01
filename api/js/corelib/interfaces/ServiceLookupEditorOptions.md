[@serenity-is/corelib](../README.md) / ServiceLookupEditorOptions

# Interface: ServiceLookupEditorOptions

Defined in: [src/ui/editors/servicelookupeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts)

Options for the [ServiceLookupEditor](../classes/ServiceLookupEditor.md).

## Extends

- [`ComboboxEditorOptions`](ComboboxEditorOptions.md)

## Properties

### capabilities?

> `optional` **capabilities**: [`ListRequestCapabilities`](../enumerations/ListRequestCapabilities.md)

Supported ListRequest capabilities. When omitted, all standard properties are sent.

***

### columnSelection?

> `optional` **columnSelection**: [`ColumnSelection`](../enumerations/ColumnSelection.md)

Column selection mode.

***

### containsField?

> `optional` **containsField**: `string`

Field used for contains-text search.

***

### criteria?

> `optional` **criteria**: `any`[]

Criteria applied to the request.

***

### equalityFilter?

> `optional` **equalityFilter**: `any`

Equality filter applied to the request.

***

### excludeColumns?

> `optional` **excludeColumns**: `string`[]

Columns to exclude.

***

### idField?

> `optional` **idField**: `string`

Id field name.

***

### includeColumns?

> `optional` **includeColumns**: `string`[]

Columns to include.

***

### includeDeleted?

> `optional` **includeDeleted**: `boolean`

Whether to include deleted rows.

***

### minimumResultsForSearch?

> `optional` **minimumResultsForSearch**: `any`

Minimum results required to show the search box.

#### Overrides

[`ComboboxCommonOptions`](ComboboxCommonOptions.md).[`minimumResultsForSearch`](ComboboxCommonOptions.md#minimumresultsforsearch)

***

### pageSize?

> `optional` **pageSize**: `number`

Page size for paged searches.

***

### quickSearchFields?

> `optional` **quickSearchFields**: `string`[]

Additional fields searched by the client-side ContainsText fallback.
The editor's itemText output is always searched unless ContainsField is set.
This fallback cannot reproduce server-side QuickSearch behavior exactly.

***

### service?

> `optional` **service**: `string`

Service endpoint to load items from.

***

### sort?

> `optional` **sort**: `string`[]

Sort order for results.

***

### textField?

> `optional` **textField**: `string`

Text field name.

## Inherited Members

From [`ComboboxFilterOptions`](ComboboxFilterOptions.md): [`cascadeField`](ComboboxFilterOptions.md#cascadefield), [`cascadeFrom`](ComboboxFilterOptions.md#cascadefrom), [`cascadeValue`](ComboboxFilterOptions.md#cascadevalue), [`filterField`](ComboboxFilterOptions.md#filterfield), [`filterValue`](ComboboxFilterOptions.md#filtervalue)

From [`ComboboxInplaceAddOptions`](ComboboxInplaceAddOptions.md): [`dialogType`](ComboboxInplaceAddOptions.md#dialogtype), [`inplaceAdd`](ComboboxInplaceAddOptions.md#inplaceadd), [`inplaceAddPermission`](ComboboxInplaceAddOptions.md#inplaceaddpermission), [`openDialogAsPanel`](ComboboxInplaceAddOptions.md#opendialogaspanel)

From [`ComboboxCommonOptions`](ComboboxCommonOptions.md): [`allowClear`](ComboboxCommonOptions.md#allowclear), [`autoComplete`](ComboboxCommonOptions.md#autocomplete), [`checkList`](ComboboxCommonOptions.md#checklist), [`cssClassField`](ComboboxCommonOptions.md#cssclassfield), [`delimited`](ComboboxCommonOptions.md#delimited), [`dropdownAutoWidth`](ComboboxCommonOptions.md#dropdownautowidth), [`iconField`](ComboboxCommonOptions.md#iconfield), [`keepUnlistedValues`](ComboboxCommonOptions.md#keepunlistedvalues), [`maxSummaryItems`](ComboboxCommonOptions.md#maxsummaryitems), [`multiple`](ComboboxCommonOptions.md#multiple), [`placeholderIcon`](ComboboxCommonOptions.md#placeholdericon), [`selectAll`](ComboboxCommonOptions.md#selectall), [`textKeyField`](ComboboxCommonOptions.md#textkeyfield)
