# PassiveRequestExtensions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Extensions for the requests that the pages make by themselves, see [`PassiveRequestAttribute`](./PassiveRequestAttribute.md).

```csharp
public static class PassiveRequestExtensions
```

## Public Members

| name | description |
| --- | --- |
| static [AddPassiveRequests](PassiveRequestExtensions/AddPassiveRequests.md)(…) | Makes the requests of [`PassiveRequestAttribute`](./PassiveRequestAttribute.md) not extend the sign-in cookie. |
| static [IsPassiveRequest](PassiveRequestExtensions/IsPassiveRequest.md)(…) | Gets whether a request is one that a page made by itself. The routing has to run before, as it does in front of the authentication. |

## See Also

* **Source:** *[PassiveRequestExtensions.cs](https://github.com/serenity-is/Serenity/blob/8025826e575bf8130aad802ad86062a525cebfd7/common-features/src/extensions/Modules/PassiveRequests/PassiveRequestExtensions.cs)*