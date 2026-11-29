# PropertyItemsLocalTextRegistration.GetPropertyItemsTextPrefix method

Gets the local text key prefix of the property items of the given type, which one of its attributes that implement [`IPropertyItemsTextPrefixProvider`](../../Serenity.Abstractions/IPropertyItemsTextPrefixProvider.md) tells, e.g. a [`FormScriptAttribute`](../../Serenity.ComponentModel/FormScriptAttribute.md) (`Forms.Northwind.Customer.`) or a [`ColumnsScriptAttribute`](../../Serenity.ComponentModel/ColumnsScriptAttribute.md). When a type has several, the one of a form comes first, then the one of columns, as before, and then the others.

```csharp
public static string? GetPropertyItemsTextPrefix(Type type)
```

| parameter | description |
| --- | --- |
| type | The type with a form, columns or another such attribute. |

## Return Value

The local text key prefix, or `null` if the type has no attribute that gives one.

## See Also

* class [PropertyItemsLocalTextRegistration](../PropertyItemsLocalTextRegistration.md)