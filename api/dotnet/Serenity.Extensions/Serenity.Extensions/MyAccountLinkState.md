# MyAccountLinkState enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The state of what a link of the my account page is for, which its badge shows, see [`State`](./MyAccountLink/State.md).

```csharp
public enum MyAccountLinkState
```

## Values

| name | value | description |
| --- | --- | --- |
| None | `0` | No badge. |
| On | `1` | It is on, e.g. two-factor authentication is set up. |
| Off | `2` | It is off. |
| Warning | `3` | The user must do something, e.g. set up two-factor authentication that is required. |

## See Also

* **Source:** *[MyAccountLinkState.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/Membership/MyAccount/MyAccountLinkState.cs)*