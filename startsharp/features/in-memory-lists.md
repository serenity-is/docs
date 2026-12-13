# Lists from Other Sources

A grid sends a `ListRequest` with a search text, filters, a sort and a page. For a table, the list request handler turns it into
a query. For another source, like a web API, a file or a list in memory, you would have to write each of these yourself.

The list request source adapter of StartSharp does the parts that your source can't. You tell what the source can do, and the
adapter sorts, filters and pages the rest in memory.

## Setup

Register it in `Startup.cs`:

```cs
services.AddInMemoryServiceAdapters();
```

## A List in Memory

When the source can only return all its items, the adapter does everything:

```cs
[HttpPost]
public ListResponse<CountryItem> List(ListRequest request,
    [FromServices] IListRequestSourceAdapter<CountryItem> adapter,
    [FromServices] ICountryApi api)
{
    var plan = adapter.Plan(request, new ListRequestSourceAdapterOptions<CountryItem>(
        sourceCapabilities: ListRequestCapabilities.ColumnOptions));

    return plan.Process(new ListResponse<CountryItem>
    {
        Entities = api.GetAll()
    });
}
```

The grid of this service has its quick search, filters, sorting and pager as for a table. The item can be a row or a plain class.

`ColumnOptions` is needed for a grid, as it sends the names of its visible columns. A source that always returns all the fields can
declare it. Without it, the adapter raises an error for such a request, as it can't load a field that is not there.

## A Source That Can Do Some of It

Many APIs can search and page, but not sort by every field. Tell what yours can do, and send it the `SourceRequest` of the plan:

```cs
var plan = adapter.Plan(request, new ListRequestSourceAdapterOptions<CountryItem>(
    sourceCapabilities: ListRequestCapabilities.ColumnOptions | ListRequestCapabilities.ContainsText |
        ListRequestCapabilities.Skip | ListRequestCapabilities.Take,
    idField: "Code",
    maxLocalItems: 5000));

var response = api.Search(plan.SourceRequest);
return plan.Process(response);
```

`SourceRequest` only has what the source can do. The adapter also takes care of the order: rows can't be paged before they are
sorted. When the request has a sort here, `SourceRequest` asks for all the matching items from the first one, and
`plan.RequiresCompleteSourceSet` is `true`. The adapter sorts them, and returns the page that the grid asked for.

> Declare only what the source does correctly. The adapter doesn't check it, and a wrong one shows wrong rows.

## Options

| Option of `ListRequestSourceAdapterOptions` | Description |
| --- | --- |
| `sourceCapabilities` | What the source does itself. None by default. |
| `idField`, `textField` | The fields with the ID and the name of an item, when they can't be told from the class. |
| `quickSearchFields` | The fields that the quick search looks in. |
| `fieldValueAccessor`, `textAccessor` | Functions that read a field or the name of an item, e.g. for a dictionary. |
| `maxLocalItems` | The most items that are processed in memory, 10,000 by default. |
| `ignoreFieldPermissions` | Leaves the fields that the user has no permission to read in the response. They are cleared by default. |
| `comparer`, `searchCulture`, `searchIgnoreCase`, `isLikeCaseSensitive` | How texts are compared and searched. |

Set the defaults for all sources with `InMemoryServiceAdapterOptions`:

```cs
services.Configure<InMemoryServiceAdapterOptions>(options =>
{
    options.MaxLocalItems = 20_000;
    options.SearchIgnoreCase = true;
});
```

An error is raised when a source returns more items to process than the limit, so a list that grew over the years doesn't slow
down the server unnoticed.

## See Also

- [List Request Handler](../../services/list_request_handler.md)
- `ClientGrid` in [Page Components](page-components.md#grids-of-rows-you-already-have), when the rows are few and already in the browser
