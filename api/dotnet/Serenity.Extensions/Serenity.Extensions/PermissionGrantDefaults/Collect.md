# PermissionGrantDefaults.Collect method

Collects the tiers the permission keys declare. A key declared more than once gets the most restrictive tier.

```csharp
public static Dictionary<string, PermissionGrantTier> Collect(ITypeSource typeSource)
```

| parameter | description |
| --- | --- |
| typeSource | The type source. |

## See Also

* enum [PermissionGrantTier](../PermissionGrantTier.md)
* interface [ITypeSource](../../../Serenity.Net.Core/Serenity.Abstractions/ITypeSource.md)
* class [PermissionGrantDefaults](../PermissionGrantDefaults.md)