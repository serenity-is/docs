# TabularDataReport.GetPropertyItemsFor method

Gets the property items of a columns type, after its customization, if any

```csharp
public static IReadOnlyList<PropertyItem> GetPropertyItemsFor(Type columnsType, 
    IServiceProvider serviceProvider)
```

| parameter | description |
| --- | --- |
| columnsType | The columns type |
| serviceProvider | Service provider |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | *columnsType* or *serviceProvider* is `null`. |

## See Also

* class [PropertyItem](../../../Serenity.Net.Core/Serenity.ComponentModel/PropertyItem.md)
* class [TabularDataReport](../TabularDataReport.md)