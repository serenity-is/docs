# SignUpMode enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Who can sign up, see [`SignUp`](./MembershipSettings/SignUp.md).

```csharp
public enum SignUpMode
```

## Values

| name | value | description |
| --- | --- | --- |
| Open | `0` | Anyone can sign up, with a password or an external login. |
| InvitationOnly | `1` | Only the ones with an invitation can sign up, see [`IInvitationManager`](./IInvitationManager.md). |
| Closed | `2` | Nobody can sign up; the administrators add the users. |

## See Also

* **Source:** *[SignUpMode.cs](https://github.com/serenity-is/Serenity/blob/20aac52833ee92b7577d4bf2242ec652cccc0243/common-features/src/extensions/Modules/Membership/SignUpMode.cs)*