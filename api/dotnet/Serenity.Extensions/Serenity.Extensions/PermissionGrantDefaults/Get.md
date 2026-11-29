# PermissionGrantDefaults.Get method

Gets the tiers the permission keys declare, from the cache, which keeps them for the lifetime of the application.

```csharp
public static IReadOnlyDictionary<string, PermissionGrantTier> Get(IMemoryCache memoryCache, 
    ITypeSource typeSource)
```

| parameter | description |
| --- | --- |
| memoryCache | The memory cache. |
| typeSource | The type source. |

## See Also

* enum [PermissionGrantTier](../PermissionGrantTier.md)
* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* class [PermissionGrantDefaults](../PermissionGrantDefaults.md)