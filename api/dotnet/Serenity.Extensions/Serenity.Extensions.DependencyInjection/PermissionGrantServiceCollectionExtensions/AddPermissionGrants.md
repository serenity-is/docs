# PermissionGrantServiceCollectionExtensions.AddPermissionGrants method

Adds [`PermissionGrantValidator`](../../Serenity.Extensions/PermissionGrantValidator.md) as the [`IPermissionGrantValidator`](../../Serenity.Extensions/IPermissionGrantValidator.md), with the [`PermissionGrantOptions`](../../Serenity.Extensions/PermissionGrantOptions.md) that `ConfigureSections` reads from the "PermissionGrants" section of the settings. The application also registers its [`IUserGrantedPermissionsProvider`](../../Serenity.Extensions/IUserGrantedPermissionsProvider.md), without which only super admins are protected from administrators changing their accounts.

```csharp
public static IServiceCollection AddPermissionGrants(this IServiceCollection collection)
```

| parameter | description |
| --- | --- |
| collection | The service collection. |

## See Also

* class [PermissionGrantServiceCollectionExtensions](../PermissionGrantServiceCollectionExtensions.md)