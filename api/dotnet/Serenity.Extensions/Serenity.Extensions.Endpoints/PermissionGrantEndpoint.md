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
* **Source:** *[PermissionGrantEndpoint.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionGrantEndpoint.cs)*