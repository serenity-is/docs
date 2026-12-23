# BaseUserPasswordValidator&lt;TUserRow&gt;.ValidateInDirectory method

Checks a password in the directory. It is only called when there is one, see [`HasDirectory`](./HasDirectory.md). An exception means that the directory can't be reached.

```csharp
protected virtual DirectoryUserInfo? ValidateInDirectory(string username, string password)
```

| parameter | description |
| --- | --- |
| username | The username |
| password | The password |

## Return Value

The user, or null if there is no such user or the password is wrong.

## See Also

* class [DirectoryUserInfo](../DirectoryUserInfo.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)