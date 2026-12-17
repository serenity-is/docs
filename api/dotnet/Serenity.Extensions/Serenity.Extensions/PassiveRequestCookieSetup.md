# PassiveRequestCookieSetup class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Keeps a request that a page makes by itself, see [`PassiveRequestAttribute`](./PassiveRequestAttribute.md), from extending the sign-in cookie, after the handler that the application set, if any.

```csharp
public class PassiveRequestCookieSetup : IPostConfigureOptions<CookieAuthenticationOptions>
```

## Public Members

| name | description |
| --- | --- |
| [PassiveRequestCookieSetup](PassiveRequestCookieSetup/PassiveRequestCookieSetup.md)() | The default constructor. |
| [PostConfigure](PassiveRequestCookieSetup/PostConfigure.md)(…) |  |

## See Also

* **Source:** *[PassiveRequestCookieSetup.cs](https://github.com/serenity-is/Serenity/blob/8025826e575bf8130aad802ad86062a525cebfd7/common-features/src/extensions/Modules/PassiveRequests/PassiveRequestCookieSetup.cs)*