# PermissionGrantServiceCollectionExtensions class
**namespace:** *[Serenity.Extensions.DependencyInjection](../README.md#serenity.extensions.dependencyinjection-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Contains extensions to register the checks of who can grant which permissions.

```csharp
public static class PermissionGrantServiceCollectionExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddPermissionGrants](PermissionGrantServiceCollectionExtensions/AddPermissionGrants.md)(…) | Adds [`PermissionGrantValidator`](../Serenity.Extensions/PermissionGrantValidator.md) as the [`IPermissionGrantValidator`](../Serenity.Extensions/IPermissionGrantValidator.md), with the [`PermissionGrantOptions`](../Serenity.Extensions/PermissionGrantOptions.md) that `ConfigureSections` reads from the "PermissionGrants" section of the settings. The application also registers its [`IUserGrantedPermissionsProvider`](../Serenity.Extensions/IUserGrantedPermissionsProvider.md), without which only super admins are protected from administrators changing their accounts. |

## See Also

* **Source:** *[PermissionGrantServiceCollectionExtensions.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionGrantServiceCollectionExtensions.cs)*