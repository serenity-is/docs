# AccountPasswordActionsPageBase&lt;TUserRow&gt;.FindUsersToReset method

Finds the users that a reset password email has links for: the active ones with the email address, as more than one can have it, up to [`ForgotPasswordMaxUsers`](./ForgotPasswordMaxUsers.md). When none of them is active it is the first one, who may not have activated the account yet.

```csharp
protected virtual IReadOnlyList<TUserRow> FindUsersToReset(IDbConnection connection, string email)
```

| parameter | description |
| --- | --- |
| connection | The connection. |
| email | The email address. |

## Return Value

The users, none if there is no such user.

## See Also

* class [AccountPasswordActionsPageBase&lt;TUserRow&gt;](../AccountPasswordActionsPageBase-1.md)