# LocalTextScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Local text dynamic script.

```csharp
public class LocalTextScript : DynamicScript, ICacheSuffix, INamedDynamicScript
```

| parameter | description |
| --- | --- |
| registry | The text registry. |
| package | The package key. |
| includes | The includes regex. |
| languageId | The language ID. |
| isPending | `true` to include pending texts. |
| permissionFilter | Optional filter for texts by the permissions of the current user. |

## Public Members

| name | description |
| --- | --- |
| [LocalTextScript](LocalTextScript/LocalTextScript.md)(…) | Local text dynamic script. |
| [CacheSuffix](LocalTextScript/CacheSuffix.md) { get; } | Gets the cache suffix, which identifies the texts the current user may see when texts are filtered by permission, otherwise empty. |
| [ScriptName](LocalTextScript/ScriptName.md) { get; } |  |
| override [GetScript](LocalTextScript/GetScript.md)() |  |
| static [GetLocalTextPackageScript](LocalTextScript/GetLocalTextPackageScript.md)(…) | Gets the local text package script content. (2 methods) |
| static [GetScriptName](LocalTextScript/GetScriptName.md)(…) | Gets the script registration name for a local text package. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | *registry* or *package* is `null`. |

## Remarks

Initializes a new instance of the [`LocalTextScript`](./LocalTextScript.md) class.

## See Also

* class [DynamicScript](../../Serenity.Net.Services/Serenity.Web/DynamicScript.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* interface [INamedDynamicScript](../../Serenity.Net.Core/Serenity.Web/INamedDynamicScript.md)
* **Source:** *[LocalTextScript.cs](https://github.com/serenity-is/Serenity/blob/9cc251ffac6efcdd52562f63af91fb0f9fa79f43/src/web/DynamicScript/DynamicScriptTypes/LocalTextScript.cs)*