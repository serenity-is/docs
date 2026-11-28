# PermissionGrantEndpoint.List method

Lists the permissions, among the given ones, that the current user can't grant or revoke.

```csharp
public PermissionGrantListResponse List(PermissionGrantListRequest request, 
    IPermissionGrantValidator validator)
```

| parameter | description |
| --- | --- |
| request | The request with the permission keys. |
| validator | The validator of the grants. |

## Return Value

The permissions that are denied, with the reason.

## See Also

* class [PermissionGrantListResponse](../../Serenity.Extensions/PermissionGrantListResponse.md)
* class [PermissionGrantListRequest](../../Serenity.Extensions/PermissionGrantListRequest.md)
* interface [IPermissionGrantValidator](../../Serenity.Extensions/IPermissionGrantValidator.md)
* class [PermissionGrantEndpoint](../PermissionGrantEndpoint.md)