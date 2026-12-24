# PermissionGrantEndpoint class
**namespace:** *[Serenity.Extensions.Endpoints](../README.md#serenity.extensions.endpoints-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Tells which permissions the current user can't grant or revoke, by the [`PermissionGrantOptions`](../Serenity.Extensions/PermissionGrantOptions.md), so that the pages that manage permissions show them as read-only; the services that save them check them anyway. It tells only about the current user.

```csharp
public class PermissionGrantEndpoint : ServiceEndpoint
```

## Public Members

| name | description |
| --- | --- |
| [PermissionGrantEndpoint](PermissionGrantEndpoint/PermissionGrantEndpoint.md)() | The default constructor. |
| [List](PermissionGrantEndpoint/List.md)(…) | Lists the permissions, among the given ones, that the current user can't grant or revoke. |

## See Also

* class [ServiceEndpoint](../../Serenity.Net.Web/Serenity.Services/ServiceEndpoint.md)
* **Source:** *[PermissionGrantEndpoint.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Authorization/PermissionGrantEndpoint.cs)*