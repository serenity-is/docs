# IElevationHandler interface
**namespace:** *[Serenity.Abstractions](../README.md#serenity.abstractions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Interface for account elevation.

```csharp
public interface IElevationHandler
```

## Members

| name | description |
| --- | --- |
| [AppendElevationTokenToCookies](IElevationHandler/AppendElevationTokenToCookies.md)() | Appends ElevationToken to cookies. |
| [DeleteToken](IElevationHandler/DeleteToken.md)() | Deletes ElevationToken. |
| [ValidateElevationToken](IElevationHandler/ValidateElevationToken.md)() | Checks to see if ElevationToken in cookies is valid. |

## See Also

* **Source:** *[IElevationHandler.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/Elevation/IElevationHandler.cs)*