# BaseUserPasswordValidator&lt;TUserRow&gt;.InsertUser method

Inserts a user. An ID that isn't an identity column is a new one if it is a Guid. Override it to give another type of ID.

```csharp
protected virtual string? InsertUser(IDbConnection connection, TUserRow row)
```

| parameter | description |
| --- | --- |
| connection | The connection |
| row | The user |

## Return Value

The ID of the user.

## See Also

* class [BaseUserPasswordValidator&lt;TUserRow&gt;](../BaseUserPasswordValidator-1.md)