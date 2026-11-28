# PermissionGrantListResponse.Denied property

The permission keys that the current user can't grant or revoke, with the reason: "SuperAdminOnly" or "NotHeld", see [`PermissionGrantDenial`](../PermissionGrantDenial.md).

```csharp
public Dictionary<string, string>? Denied { get; set; }
```

## See Also

* class [PermissionGrantListResponse](../PermissionGrantListResponse.md)