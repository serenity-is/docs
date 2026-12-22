# FileReadAccessAttribute.Permission property

Permission to check for file read access. Unless [`PermissionOnly`](./PermissionOnly.md) is true, the users who can open the record can read the file without it. Use "*" for public/unrestricted, "?" for any logged in user, "DENY" for only the ones who can open the record, or a specific permission key. If using LogicOperatorPermissionService, permission can also be a logical expression like A&#x7C;B&amp;!C.

```csharp
public string? Permission { get; protected internal set; }
```

## See Also

* class [FileReadAccessAttribute](../FileReadAccessAttribute.md)