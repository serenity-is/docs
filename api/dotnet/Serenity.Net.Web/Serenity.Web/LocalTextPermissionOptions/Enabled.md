# LocalTextPermissionOptions.Enabled property

When true, local text packages sent to the client only contain the texts the current user may see. The texts of a row ("Db.{LocalTextPrefix}.") require its ReadPermission (denied when it has none), the texts of a form or columns type require the permission of its script, the texts of an enum require its RequiredPermission (or ReadPermission) attribute, or when it has none, are only sent when a form or columns script the user can access uses that enum, the texts of a NestedLocalTexts class with a Permission require that permission, and permission key texts require [`PermissionTextsPermission`](./PermissionTextsPermission.md). Texts used by the forms and columns the user can access are always sent, as are texts that don't belong to any of these, like "Controls.", "Dialogs.", "Pages.", "Validation." or "Site." texts. Defaults to false.

```csharp
public bool Enabled { get; set; }
```

## See Also

* class [LocalTextPermissionOptions](../LocalTextPermissionOptions.md)