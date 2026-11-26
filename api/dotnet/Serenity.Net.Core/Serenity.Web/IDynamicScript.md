# IDynamicScript interface
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Dynamic script abstraction

```csharp
public interface IDynamicScript
```

## Members

| name | description |
| --- | --- |
| [Expiration](IDynamicScript/Expiration.md) { get; } | Cache expiration timespan |
| [GroupKey](IDynamicScript/GroupKey.md) { get; } | Group key for cached items |
| [GetScript](IDynamicScript/GetScript.md)() | Gets the script content |
| [HasPermission](IDynamicScript/HasPermission.md)(…) | Returns true if the current user has the permissions required to access this script. |

## See Also

* **Source:** *[IDynamicScript.cs](https://github.com/serenity-is/Serenity/blob/bbc37dd0921ed941646baa8f467277d37bfe09a8/src/core/DynamicScript/IDynamicScript.cs)*