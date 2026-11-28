# AccountSessionConcurrency enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Whether a user can have more than one session at a time, see [`Concurrent`](./AccountSessionOptions/Concurrent.md).

```csharp
public enum AccountSessionConcurrency
```

## Values

| name | value | description |
| --- | --- | --- |
| Allow | `0` | A user can sign in on many devices at once. |
| SignOutOthers | `1` | A sign-in ends the other sessions of the user. |

## See Also

* **Source:** *[AccountSessionConcurrency.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/AccountSessionConcurrency.cs)*