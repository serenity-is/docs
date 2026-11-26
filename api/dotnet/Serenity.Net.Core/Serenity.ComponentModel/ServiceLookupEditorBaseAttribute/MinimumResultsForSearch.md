# ServiceLookupEditorBaseAttribute.MinimumResultsForSearch property

The minimum number of results that must be initially (after opening the dropdown for the first time) populated in order to keep the search field. This is useful for cases where local data is used with just a few results, in which case the search box is not very useful and wastes screen space. [`AlwaysShowSearch`](./AlwaysShowSearch.md) shows it for any number of results, which is what the editor does when it is not set, unless ComboboxEditor.defaults.minimumResultsForSearch says otherwise, and [`NeverShowSearch`](./NeverShowSearch.md), or any other negative value, hides it permanently.

```csharp
public int MinimumResultsForSearch { get; set; }
```

## See Also

* class [ServiceLookupEditorBaseAttribute](../ServiceLookupEditorBaseAttribute.md)