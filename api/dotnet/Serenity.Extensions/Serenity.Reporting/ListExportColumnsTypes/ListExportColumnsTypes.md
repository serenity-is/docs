# ListExportColumnsTypes constructor

Finds the columns types of exports by their keys, which are the keys of their columns scripts, with the permissions of those scripts.

```csharp
public ListExportColumnsTypes(ITypeSource typeSource, 
    IOptions<PropertyItemsScriptOptions>? scriptOptions = null)
```

| parameter | description |
| --- | --- |
| typeSource | The type source. |
| scriptOptions | The options of the columns scripts, which tell their permissions. |

## See Also

* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* class [PropertyItemsScriptOptions](../../../Serenity.Net.Web/Serenity.Web/PropertyItemsScriptOptions.md)
* class [ListExportColumnsTypes](../ListExportColumnsTypes.md)