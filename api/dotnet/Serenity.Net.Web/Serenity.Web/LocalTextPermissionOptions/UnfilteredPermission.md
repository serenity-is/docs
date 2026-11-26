# LocalTextPermissionOptions.UnfilteredPermission property

Users with this permission get all texts, as if filtering was disabled. For example "?" only filters the texts sent to anonymous users, which is simpler, and still hides the application structure from visitors that are not logged in. Combine permissions with "&#x7C;" and "&amp;" when needed. Null by default, e.g. all users are filtered.

```csharp
public string? UnfilteredPermission { get; set; }
```

## See Also

* class [LocalTextPermissionOptions](../LocalTextPermissionOptions.md)