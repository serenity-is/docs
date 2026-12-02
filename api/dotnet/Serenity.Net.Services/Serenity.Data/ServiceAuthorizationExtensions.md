# ServiceAuthorizationExtensions class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Contains static extension methods for DbField and Meta objects.

```csharp
public static class ServiceAuthorizationExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AuthorizeCreate&lt;TRow&gt;](ServiceAuthorizationExtensions/AuthorizeCreate.md)(…) | Authorizes create request access similar to [AuthorizeCreate] attribute. (2 methods) |
| static [AuthorizeDelete&lt;TRow&gt;](ServiceAuthorizationExtensions/AuthorizeDelete.md)(…) | Authorizes update request access similar to [AuthorizeDelete] attribute. (2 methods) |
| static [AuthorizeHistory](ServiceAuthorizationExtensions/AuthorizeHistory.md)(…) | Authorizes seeing the history of the records of a row type, by its History, else Read permission attribute. |
| static [AuthorizeList&lt;TRow&gt;](ServiceAuthorizationExtensions/AuthorizeList.md)(…) | Authorizes list request access similar to [AuthorizeList] attribute. (2 methods) |
| static [AuthorizeUndelete&lt;TRow&gt;](ServiceAuthorizationExtensions/AuthorizeUndelete.md)(…) | Authorizes undelete request access similar to [AuthorizeUndelete] attribute. (2 methods) |
| static [AuthorizeUpdate&lt;TRow&gt;](ServiceAuthorizationExtensions/AuthorizeUpdate.md)(…) | Authorizes delete request access similar to [AuthorizeUpdate] attribute. (2 methods) |
| static [GetHistoryPermission](ServiceAuthorizationExtensions/GetHistoryPermission.md)(…) | Gets the permission to see the history of the records of a row type: its HistoryPermissionAttribute, else its ReadPermissionAttribute, or null when it has neither, which should be denied. |

## See Also

* **Source:** *[ServiceAuthorizationExtensions.cs](https://github.com/serenity-is/Serenity/blob/2293509409817b7e5d7de05a4ce7e392d77c1c31/src/services/ServiceAuthorizationExtensions.cs)*