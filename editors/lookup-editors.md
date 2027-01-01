# Lookup Editors

Lookup editors are dropdowns that let users pick a value from a list of options. There are two main kinds:

- **`LookupEditor`** — loads options from a **lookup script** (a server-side `[LookupScript]`).
- **`ServiceLookupEditor`** — loads options from a **service** (a list endpoint).

Both are combobox-based and support searching, in-place add, and cascading.

## LookupEditor

`LookupEditor` renders a combobox over items from a lookup script. The lookup key is determined from the `lookupKey` option, or derived from the editor class name.

On the server side, a form property uses `[LookupEditor]`:

```cs
[LookupEditor(typeof(CustomerRow))]
public string CustomerID { get; set; }
```

The generated form declares the editor type:

```ts
export interface UserForm {
    Roles: LookupEditor;
    // ...
}
```

### LookupEditor Options

| Option | Description |
| --- | --- |
| `lookupKey` | Key of the lookup to load items from. |
| `async` | Whether items are loaded asynchronously. |
| `inplaceAdd` | Whether the editor supports adding new items in place. |
| `dialogType` | Dialog type used for in-place add. |

The editor subscribes to lookup changes, so when the lookup script is reloaded, the editor updates its items automatically.

## ServiceLookupEditor

`ServiceLookupEditor` loads options from a service list endpoint instead of a lookup script. This is useful when the option list is too large or dynamic for a lookup script.

On the server side:

```cs
[ServiceLookupEditor(typeof(MyRow))]
public string SomeID { get; set; }
```

The editor can work with services that are not standard Serenity list handlers: it can infer the lookup endpoint and the service URL from the row's metadata / endpoint type (so `service` or `endpointType` often don't need to be specified), infers ID and text fields for both row and non-row (POCO) item types, and supports primitive services returning `List<string>` and other array responses.

### ServiceLookupEditor Options

| Option | Description |
| --- | --- |
| `service` | Service endpoint to load items from. |
| `idField` | Id field name. |
| `textField` | Text field name. |
| `textKeyField` | Field holding the local text key of an item, or `"text"` when the text is its key; the editor localizes only the items it is told about (it is inferred from a `TextKey` / `LocalTextKey` field). |
| `cssClassField` | Field holding the CSS class of an item (inferred from `CssClass`, `CssClasses` or `CssClassName`). |
| `pageSize` | Page size for paged searches (100 when not set). The `PageSize` of the attribute is an `int`, not an `int?`, since 10.8.0, as an attribute property cannot be nullable. |
| `sort` | Sort order for results. |
| `includeColumns` / `excludeColumns` | Columns to include/exclude. |
| `includeDeleted` | Whether to include deleted rows. |
| `containsField` | Field used for contains-text search. |
| `equalityFilter` | Equality filter applied to the request. |
| `criteria` | Criteria applied to the request. |
| `capabilities` | [`ListRequestCapabilities`](../api/js/corelib/enumerations/ListRequestCapabilities.md) flags describing which list request options the endpoint applies. |
| `quickSearchFields` | Fields used when contains-text search is run locally. |
| `iconField` | Field whose value is rendered as an icon in results and selections. Can also be inferred from `IconClass` / `Icon`; on the server side, set it with `[ServiceLookupEditor(IconField = nameof(MyRow.Fields.Icon))]`. |

### Capabilities and Local Processing

The `capabilities` option takes a [`ListRequestCapabilities`](../api/js/corelib/enumerations/ListRequestCapabilities.md) flags value describing which `ListRequest` options the target endpoint actually applies:

```ts
const editor = new ServiceLookupEditor({
    service: "Northwind/Product",
    // run ContainsText locally if the endpoint does not support it
    capabilities: ListRequestCapabilities.Baseline & ~ListRequestCapabilities.ContainsText
});
```

When omitted, all standard properties are sent. When set, the editor infers capabilities from the endpoint actions when possible, and falls back to client-side processing for unsupported operations. Local processing covers contains text (with optional `quickSearchFields`), equality filtering, criteria, sorting and paging, and is used automatically when the endpoint lacks the matching capability. Endpoints can declare what they support with `[ListRequestCapabilities]` — see [List Request Capabilities](../services/list_request_handler.md#list-request-capabilities).

### Loading State and Selected Items

`LookupEditor` and `ServiceLookupEditor` are built on the combobox, which gained an explicit API for the asynchronous selection load:

- `selectionLoadState` — `"idle"`, `"loading"` or `"error"`.
- `ensureSelectionLoaded(): Promise<void>` — waits for the pending initial selection load instead of racing it. Waiters are rejected with an `AbortError` when the load is aborted or superseded by a newer one, and the last failure is replayed to later callers.
- `getSelectedItemAsync()` / `getSelectedItemsAsync()` — return the selected item(s) once the load completes, so you don't have to subscribe to events and re-run the load yourself.

```ts
const editor = new ServiceLookupEditor({ service: "Northwind/Product" });

await editor.ensureSelectionLoaded();
const product = await editor.getSelectedItemAsync();
```

The `change` event raised by `setValue` is marked with a dataset flag, so listeners can tell a programmatic value change apart from a user edit (useful for avoiding reload loops in cascaded editors).

A value or a list of values that is set while the items of the editor are loading is kept, and applied once they arrive,
instead of being overwritten by the load, so an editor that is created and given its value right away, e.g. a quick
filter that the code of a grid sets, ends up with that value. Clearing the editor discards a pending load of the texts of
the old selection, as clearing doesn't start a load of its own; before, a cleared editor could show the value it had again
once those texts arrived.

### Request Optimizations

- When the editor is given a single id, it sends an equality criteria instead of an `IN` list.
- When `idList` is empty, it returns early without a service round trip.
- A **local (in-process)** service lookup now maps the request keys to the list capabilities explicitly instead of looking
  them up by name in the capabilities enum, so custom request properties that are not list options are no longer dropped,
  unrelated option names are not matched, and unsupported ones are still removed.
- `ComboboxOptions.formatResult` receives the result, the container and the `Select2QueryOptions`, like the Select2
  formatter, so a custom result renderer can use the query it belongs to.

## Inactive or Missing Values

A lookup editor clears a value that is not in its list, unless you turn on `KeepUnlistedValues`. See
[Values That Are Not in the List](readme.md#values-that-are-not-in-the-list).

## Checklists

A multiple lookup or service lookup can show its results as a **checklist** instead of one choice for each selected item:

```cs
[LookupEditor(typeof(ProductRow), Multiple = true, CheckList = true, SelectAll = false,
    PlaceholderIcon = "fa-boxes", MaxSummaryItems = 2)]
public List<int>? ProductIDs { get; set; }
```

- The results get check boxes and stay in the list once they are checked, and the first item selects every result that is
  shown, or clears them (`SelectAll = false` leaves it out).
- `PlaceholderIcon` gives the empty control an icon, and `MaxSummaryItems` decides how the selection is summarized
  (`-1`/`SummaryNamesAll`, a positive number, or `0`/`SummaryCountOnly`).
- A checklist implies `Multiple`; a property that cannot hold more than one value is reported as an error.

The same options exist on the client ([ComboboxCommonOptions](../api/js/corelib/interfaces/ComboboxCommonOptions.md)),
including `dropdownAutoWidth`, which sizes the dropdown to the names of its items, and `itemFilter`, which narrows the items
an editor with in-place items offers, e.g. by the value of another field. The current value keeps showing even when it does not
pass the filter, and a filter does not apply to an editor that searches on the server. `ServiceLookupEditor` asks its service
for the page size it is given (100 when not set) instead of always asking for 100 rows, and a paged lookup loads the size it is
given.

## Cascaded Editors

Lookup editors support cascading — a child editor filters its options based on the parent editor's value. This is done with the `cascadeFrom` and `cascadeField` options:

```cs
[LookupEditor(typeof(CityRow), CascadeFrom = "CountryID", CascadeField = "CountryId")]
public string CityID { get; set; }
```

- `cascadeFrom` — the id of the parent editor (e.g. `CountryID`).
- `cascadeField` — the field on the child's lookup items that must match the parent's value.

When the parent changes, the child editor reloads and filters its options to those matching the parent value. In a form, the child can also
be before its parent.

The `CascadedWidgetLink` class implements this behavior — it links a child widget to a parent widget and reacts to the parent's changes. `CheckLookupEditor` and `ComboboxEditor` unbind their cascade link when they are destroyed, instead of
leaving a handler on the parent widget.

See [How To: Setup Cascaded Editors](../howto/how_to_setup_cascaded_editors.md) for a full example.

## CheckLookupEditor

`CheckLookupEditor` renders a checkbox list from a lookup, for multi-select fields:

```cs
[CheckLookupEditor(typeof(MyRow))]
public List<int> MyIDs { get; set; }
```

Set `ShowSelectAll = true` to show a button that selects all items. While the user searches, it selects only the items that are found.

## See Also

- [LookupEditor (API reference)](../api/js/corelib/classes/LookupEditor.md) — the lookup editor.
- [LookupEditorBase (API reference)](../api/js/corelib/classes/LookupEditorBase.md) — the lookup editor base class.
- [ServiceLookupEditor (API reference)](../api/js/corelib/classes/ServiceLookupEditor.md) — the service lookup editor.
- [ServiceLookupEditorBase (API reference)](../api/js/corelib/classes/ServiceLookupEditorBase.md) — the service lookup editor base class.
- [CheckLookupEditor (API reference)](../api/js/corelib/classes/CheckLookupEditor.md) — the checkbox lookup editor.
- [CascadedWidgetLink (API reference)](../api/js/corelib/classes/CascadedWidgetLink.md) — cascading implementation.
- [Lookup (API reference)](../api/js/corelib/classes/Lookup.md) — the lookup class.
- [Editors](readme.md) — the editor guide.
- [How To: Setup Cascaded Editors](../howto/how_to_setup_cascaded_editors.md) — cascading example.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.