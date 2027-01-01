# LocalTextRegistryExtensions class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Extensions for [`ILocalTextRegistry`](../Serenity.Abstractions/ILocalTextRegistry.md).

```csharp
public static class LocalTextRegistryExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [ReloadTexts](LocalTextRegistryExtensions/ReloadTexts.md)(…) | Replaces all the texts of a registry with the ones that a method adds to it. A registry that is an [`IReloadTexts`](./IReloadTexts.md) returns the texts it had until the new ones are complete, any other one is cleared first when it is an [`IRemoveAll`](../Serenity.Abstractions/IRemoveAll.md). Reset the dynamic scripts afterwards, not before, as they would be created with the old texts again. |

## See Also

* **Source:** *[LocalTextRegistryExtensions.cs](https://github.com/serenity-is/Serenity/blob/master/src/core/Localization/LocalTextRegistryExtensions.cs)*