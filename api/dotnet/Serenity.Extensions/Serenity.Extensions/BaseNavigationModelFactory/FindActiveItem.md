# BaseNavigationModelFactory.FindActiveItem method

Finds the link of the page with an address, or else the one of the page that the address is a part of, e.g. the link "/Northwind/Order" for one of its records, "/Northwind/Order/11077".

```csharp
public static NavigationItem? FindActiveItem(IEnumerable<NavigationItem> items, string currentUrl, 
    Func<string?, string?> toAbsolute)
```

| parameter | description |
| --- | --- |
| items | The navigation items |
| currentUrl | The path and the query of the page |
| toAbsolute | Converts an address like "~/Northwind/Order" to an absolute path |

## See Also

* class [NavigationItem](../../../Serenity.Net.Core/Serenity.Navigation/NavigationItem.md)
* class [BaseNavigationModelFactory](../BaseNavigationModelFactory.md)