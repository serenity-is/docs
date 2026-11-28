# NotDuringImpersonationAttribute class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Marks the actions, or the controllers, that are not available while the user is impersonated, e.g. the ones on the security of the account, like the password or the two-factor authentication, which the filter of Pro's `AddImpersonation` refuses.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class NotDuringImpersonationAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [NotDuringImpersonationAttribute](NotDuringImpersonationAttribute/NotDuringImpersonationAttribute.md)() | The default constructor. |

## See Also

* **Source:** *[NotDuringImpersonationAttribute.cs](https://github.com/serenity-is/Serenity/blob/84daa5b01968b657fa77edf0ab1aa21ae5ddd65d/common-features/src/extensions/Modules/Impersonation/NotDuringImpersonationAttribute.cs)*