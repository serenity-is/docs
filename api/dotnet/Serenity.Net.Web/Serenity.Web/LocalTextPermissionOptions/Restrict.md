# LocalTextPermissionOptions.Restrict property

Local text key prefixes and the permission they require, e.g. { "Site.MyModule.": "MyModule:General" }, for texts that can't have a NestedLocalTexts class with a Permission, like ones that only exist in JSON files. Texts used by the forms and columns the user can access are still sent.

```csharp
public Dictionary<string, string>? Restrict { get; set; }
```

## See Also

* class [LocalTextPermissionOptions](../LocalTextPermissionOptions.md)