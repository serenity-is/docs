# ILayoutCssFileProvider.GetFiles method

Gets the list of app relative (`~/`) CSS file urls to include in the layout, in the order they should be included, with duplicates removed. Files with a permission the current user lacks are left out.

```csharp
public IReadOnlyList<string> GetFiles()
```

## Return Value

The list of CSS file urls.

## See Also

* interface [ILayoutCssFileProvider](../ILayoutCssFileProvider.md)