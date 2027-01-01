# AllowDuringAccountSetupAttribute class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Marks a controller or an action that a user who must still set up the account (see [`IAccountSetupRequirement`](./IAccountSetupRequirement.md)) can use before it is done, e.g. the pages and services that change the password or set up two-factor authentication, the confirmation of the password, and signing out. [`AccountSetupFilter`](./AccountSetupFilter.md) refuses the other ones until then.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AllowDuringAccountSetupAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [AllowDuringAccountSetupAttribute](AllowDuringAccountSetupAttribute/AllowDuringAccountSetupAttribute.md)() | The default constructor. |

## See Also

* **Source:** *[AllowDuringAccountSetupAttribute.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/AccountSetup/AllowDuringAccountSetupAttribute.cs)*