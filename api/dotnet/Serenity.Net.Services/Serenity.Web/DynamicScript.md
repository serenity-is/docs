# DynamicScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Base abstract implementation for IDynamicScript.

```csharp
public abstract class DynamicScript : IDynamicScript
```

## Public Members

| name | description |
| --- | --- |
| [Expiration](DynamicScript/Expiration.md) { get; set; } |  |
| [GroupKey](DynamicScript/GroupKey.md) { get; set; } |  |
| [Permission](DynamicScript/Permission.md) { get; set; } |  |
| abstract [GetScript](DynamicScript/GetScript.md)() |  |
| virtual [HasPermission](DynamicScript/HasPermission.md)(…) | Returns true if the current user has the [`Permission`](./DynamicScript/Permission.md). Access is denied if no [`Permission`](./DynamicScript/Permission.md) is set. |

## Protected Members

| name | description |
| --- | --- |
| [DynamicScript](DynamicScript/DynamicScript.md)() | Creates a new instance of the class. |

## See Also

* interface [IDynamicScript](../../Serenity.Net.Core/Serenity.Web/IDynamicScript.md)
* **Source:** *[DynamicScript.cs](https://github.com/serenity-is/Serenity/blob/bbc37dd0921ed941646baa8f467277d37bfe09a8/src/services/DynamicScript/DynamicScript.cs)*