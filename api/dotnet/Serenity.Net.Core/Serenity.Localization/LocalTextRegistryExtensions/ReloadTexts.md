# LocalTextRegistryExtensions.ReloadTexts method

Replaces all the texts of a registry with the ones that a method adds to it. A registry that is an [`IReloadTexts`](../IReloadTexts.md) returns the texts it had until the new ones are complete, any other one is cleared first when it is an [`IRemoveAll`](../../Serenity.Abstractions/IRemoveAll.md). Reset the dynamic scripts afterwards, not before, as they would be created with the old texts again.

```csharp
public static void ReloadTexts(this ILocalTextRegistry registry, Action load)
```

| parameter | description |
| --- | --- |
| registry | The text registry. |
| load | Adds the texts to the registry. |

## See Also

* interface [ILocalTextRegistry](../../Serenity.Abstractions/ILocalTextRegistry.md)
* class [LocalTextRegistryExtensions](../LocalTextRegistryExtensions.md)