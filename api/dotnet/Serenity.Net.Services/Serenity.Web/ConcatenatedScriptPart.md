# ConcatenatedScriptPart class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

A part of a [`ConcatenatedScript`](./ConcatenatedScript.md), which may only be included when the current user has the permission for it.

```csharp
public class ConcatenatedScriptPart
```

| parameter | description |
| --- | --- |
| getScript | Returns the content of the part |
| hasPermission | Returns true if the current user can access this part. When null, the part is always included. |
| getCacheSuffix | Returns the cache suffix of the part, e.g. when its content changes based on the current user, like another concatenated script with permission checked parts. When null, the content is considered not to vary. |

## Public Members

| name | description |
| --- | --- |
| [ConcatenatedScriptPart](ConcatenatedScriptPart/ConcatenatedScriptPart.md)(…) | A part of a [`ConcatenatedScript`](./ConcatenatedScript.md), which may only be included when the current user has the permission for it. |
| [GetCacheSuffix](ConcatenatedScriptPart/GetCacheSuffix.md) { get; } | Returns the cache suffix of the part when its content varies, e.g. based on the current user. |
| [GetScript](ConcatenatedScriptPart/GetScript.md) { get; } | Returns the content of the part |
| [HasPermission](ConcatenatedScriptPart/HasPermission.md) { get; } | Returns true if the current user can access this part. When null, the part is always included. |

## See Also

* **Source:** *[ConcatenatedScriptPart.cs](https://github.com/serenity-is/Serenity/blob/bbc37dd0921ed941646baa8f467277d37bfe09a8/src/services/DynamicScript/ConcatenatedScriptPart.cs)*