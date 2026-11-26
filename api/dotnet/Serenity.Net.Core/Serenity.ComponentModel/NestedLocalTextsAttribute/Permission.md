# NestedLocalTextsAttribute.Permission property

When set, and local texts sent to the client are filtered by permission (LocalTextPermissions:Enabled), the texts declared by this class are only sent to users with this permission, instead of the usual rules for their prefix. Use it to protect the texts of a module's pages (e.g. "Site.MyModule." texts), or to send a few row captions a profile page uses to users without access to the row. Use "*" for texts anonymous pages use. A text that a form or columns script the user can access uses is still sent.

```csharp
public string? Permission { get; set; }
```

## See Also

* class [NestedLocalTextsAttribute](../NestedLocalTextsAttribute.md)