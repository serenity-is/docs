# BaseUserPasswordValidator&lt;TUserRow&gt;.UpdateDirectoryUser method

Updates a user, and the copy of the password, from the directory.

```csharp
protected virtual void UpdateDirectoryUser(IPasswordUserDefinition user, DirectoryUserInfo entry, 
    string password)
```

| parameter | description |
| --- | --- |
| user | The user |
| entry | The user in the directory |
| password | The password |

## See Also

* interface [IPasswordUserDefinition](../IPasswordUserDefinition.md)
* class [DirectoryUserInfo](../DirectoryUserInfo.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)