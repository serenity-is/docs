# BaseUserPasswordValidator&lt;TUserRow&gt;.RenewHash method

Saves a new hash for the right password of a user, whose hash is one of an earlier version, or has fewer rounds than the settings. It is not a change of the password, so nobody is told about it.

```csharp
protected virtual void RenewHash(IPasswordUserDefinition user, string password)
```

| parameter | description |
| --- | --- |
| user | The user |
| password | The password |

## See Also

* interface [IPasswordUserDefinition](../IPasswordUserDefinition.md)
* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)