# IPropertyItemsTextPrefixProvider.GetPropertyItemsTextPrefix method

Gets the prefix of the local text keys of the property items of a type, which ends with a dot, e.g. `Forms.Northwind.Customer.`, or null when the type has none.

```csharp
public string? GetPropertyItemsTextPrefix(Type type)
```

| parameter | description |
| --- | --- |
| type | The type that has the attribute. |

## See Also

* interface [IPropertyItemsTextPrefixProvider](../IPropertyItemsTextPrefixProvider.md)