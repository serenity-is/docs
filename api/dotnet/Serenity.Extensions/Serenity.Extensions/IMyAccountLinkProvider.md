# IMyAccountLinkProvider interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gives the links of the my account page for what a feature lets the users manage, e.g. the password, the two-factor authentication, or the external logins. Register one with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IMyAccountLinkProvider, MyProvider>())`.

```csharp
public interface IMyAccountLinkProvider
```

## Members

| name | description |
| --- | --- |
| [GetLinks](IMyAccountLinkProvider/GetLinks.md)(…) | Gets the links for the signed-in user, if any. |

## See Also

* **Source:** *[IMyAccountLinkProvider.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/Membership/MyAccount/IMyAccountLinkProvider.cs)*