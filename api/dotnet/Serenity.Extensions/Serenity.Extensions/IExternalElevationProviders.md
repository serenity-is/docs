# IExternalElevationProviders interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gives the external login providers that a user can confirm a sensitive action with, instead of the password (see [`IElevationHandler`](../Serenity.Abstractions/IElevationHandler.md)): the ones linked to the account that can prove a new sign-in, e.g. Google. The external login feature registers one, e.g. `AddExternalLoginElevation` of Pro.

```csharp
public interface IExternalElevationProviders
```

## Members

| name | description |
| --- | --- |
| [GetProviders](IExternalElevationProviders/GetProviders.md)(…) | Gets the providers that a user can confirm a sensitive action with. |

## See Also

* **Source:** *[IExternalElevationProviders.cs](https://github.com/serenity-is/Serenity/blob/87eb1eb1c76587c435972d3ac9d5447ea494a054/common-features/src/extensions/Modules/Elevation/IExternalElevationProviders.cs)*