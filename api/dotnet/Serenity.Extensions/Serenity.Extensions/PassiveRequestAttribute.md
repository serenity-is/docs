# PassiveRequestAttribute class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Marks an action that the pages call by themselves, e.g. to check for something new every minute, so a call of it is not a sign that the user is there: it doesn't extend the sign-in cookie, and it doesn't change when the session was last used. An open page would otherwise keep the user signed in forever.

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class PassiveRequestAttribute : Attribute
```

## Public Members

| name | description |
| --- | --- |
| [PassiveRequestAttribute](PassiveRequestAttribute/PassiveRequestAttribute.md)() | The default constructor. |

## See Also

* **Source:** *[PassiveRequestAttribute.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/PassiveRequests/PassiveRequestAttribute.cs)*