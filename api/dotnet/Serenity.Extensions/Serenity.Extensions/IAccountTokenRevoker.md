# IAccountTokenRevoker interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Revokes the tokens of a user that are not sign-in cookies, e.g. the refresh tokens of an OpenID server, when the sessions of the user are ended for security, e.g. after a password change, see [`IAccountSessionManager`](./IAccountSessionManager.md).

```csharp
public interface IAccountTokenRevoker
```

## Members

| name | description |
| --- | --- |
| [RevokeAll](IAccountTokenRevoker/RevokeAll.md)(…) | Revokes all the tokens of a user. |

## See Also

* **Source:** *[IAccountTokenRevoker.cs](https://github.com/serenity-is/Serenity/blob/a6cededc9d9df5200b21be39a4da522de04139f1/common-features/src/extensions/Modules/AccountSessions/IAccountTokenRevoker.cs)*