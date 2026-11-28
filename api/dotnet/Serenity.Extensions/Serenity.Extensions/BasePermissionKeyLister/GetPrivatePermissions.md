# BasePermissionKeyLister.GetPrivatePermissions method

Gets a list of permissions that are private and should not be listed. Default implementation returns ["ImpersonateAs"]. Prefer [`IsPrivatePermission`](./IsPrivatePermission.md), which also covers keys that start with a text.

```csharp
protected virtual IEnumerable<string> GetPrivatePermissions()
```

## See Also

* class [BasePermissionKeyLister](../BasePermissionKeyLister.md)