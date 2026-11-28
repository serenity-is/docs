# RequiresElevationAttribute class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Used for critical methods that needs additional authentication. Like account link/unlinking.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequiresElevationAttribute : Attribute, IResourceFilter
```

## Public Members

| name | description |
| --- | --- |
| [RequiresElevationAttribute](RequiresElevationAttribute/RequiresElevationAttribute.md)() | The default constructor. |
| [OnResourceExecuted](RequiresElevationAttribute/OnResourceExecuted.md)(…) |  |
| [OnResourceExecuting](RequiresElevationAttribute/OnResourceExecuting.md)(…) |  |

## See Also

* **Source:** *[RequiresElevationAttribute.cs](https://github.com/serenity-is/Serenity/blob/d6c82fa21019f44e8a19b061dcfb92d9b8c3a439/common-features/src/extensions/Modules/Elevation/RequiresElevationAttribute.cs)*