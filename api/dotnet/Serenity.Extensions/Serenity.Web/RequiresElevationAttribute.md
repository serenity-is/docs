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

* **Source:** *[RequiresElevationAttribute.cs](https://github.com/serenity-is/Serenity/blob/5bd9577eaf1e456565b5fad3b1cba2999e4445e0/common-features/src/extensions/Modules/Elevation/RequiresElevationAttribute.cs)*