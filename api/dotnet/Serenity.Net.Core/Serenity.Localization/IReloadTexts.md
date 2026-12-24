# IReloadTexts interface
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

A text registry that can load its texts again while it is used: the texts it has are returned until the new ones are complete.

```csharp
public interface IReloadTexts
```

## Members

| name | description |
| --- | --- |
| [ReloadTexts](IReloadTexts/ReloadTexts.md)(…) | Replaces all the texts with the ones that a method adds to the registry. They are only seen by the method itself until it returns. When it fails, the registry keeps the texts it had. |

## See Also

* **Source:** *[IReloadTexts.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/Localization/IReloadTexts.cs)*