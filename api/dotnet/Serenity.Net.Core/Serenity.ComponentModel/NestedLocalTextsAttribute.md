# NestedLocalTextsAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Indicates that this class contains local texts with optional subclasses that also contain local texts with keys joined by "." between each class name. The topmost class has no local text prefix by default and its name doesn't take part in local text key generation.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class NestedLocalTextsAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [NestedLocalTextsAttribute](NestedLocalTextsAttribute/NestedLocalTextsAttribute.md)() | Initializes a new instance of the [`NestedLocalTextsAttribute`](./NestedLocalTextsAttribute.md) class. |
| [LanguageID](NestedLocalTextsAttribute/LanguageID.md) { get; set; } | Gets or sets the optional language identifier. |
| [Permission](NestedLocalTextsAttribute/Permission.md) { get; set; } | When set, and local texts sent to the client are filtered by permission (LocalTextPermissions:Enabled), the texts declared by this class are only sent to users with this permission, instead of the usual rules for their prefix. Use it to protect the texts of a module's pages (e.g. "Site.MyModule." texts), or to send a few row captions a profile page uses to users without access to the row. Use "*" for texts anonymous pages use. A text that a form or columns script the user can access uses is still sent. |
| [Prefix](NestedLocalTextsAttribute/Prefix.md) { get; set; } | Gets or sets the optional local text prefix. |

## See Also

* **Source:** *[NestedLocalTextsAttribute.cs](https://github.com/serenity-is/Serenity/blob/9cc251ffac6efcdd52562f63af91fb0f9fa79f43/src/core/ComponentModel/Extensibility/NestedLocalTextsAttribute.cs)*