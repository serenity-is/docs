# PermissionGrantListResponse class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The permissions that the current user can't grant or revoke, so a page can show them as read-only.

```csharp
public class PermissionGrantListResponse : ServiceResponse
```

## Public Members

| name | description |
| --- | --- |
| [PermissionGrantListResponse](PermissionGrantListResponse/PermissionGrantListResponse.md)() | The default constructor. |
| [Denied](PermissionGrantListResponse/Denied.md) { get; set; } | The permission keys that the current user can't grant or revoke, with the reason: "SuperAdminOnly" or "NotHeld", see [`PermissionGrantDenial`](./PermissionGrantDenial.md). |
| [IsSuperAdmin](PermissionGrantListResponse/IsSuperAdmin.md) { get; set; } | Whether the current user is a super admin, who can grant anything. |

## See Also

* class [ServiceResponse](../../Serenity.Net.Services/Serenity.Services/ServiceResponse.md)
* **Source:** *[PermissionGrantListResponse.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/PermissionGrantListResponse.cs)*