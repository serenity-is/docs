# DefaultPasswordHelper.IsUsedBy&lt;TUserRow&gt; method

Gets whether a user has the default password, also if it is set again with another salt.

```csharp
public static bool IsUsedBy<TUserRow>(TUserRow user, IPasswordHashService passwordHash, 
    IMemoryCache? cache = null)
    where TUserRow : class, IRow, IPasswordRow
```

| parameter | description |
| --- | --- |
| TUserRow | User row type |
| user | The user, with the hash, the salt, and the source if the row has it |
| passwordHash | The service that checks the password, which takes a while on purpose |
| cache | Keeps the answer for the hash of the user, which changes with the password |

## See Also

* interface [IPasswordHashService](../IPasswordHashService.md)
* interface [IRow](../../../Serenity.Net.Services/Serenity.Data/IRow.md)
* interface [IPasswordRow](../../../Serenity.Net.Services/Serenity.Data/IPasswordRow.md)
* class [DefaultPasswordHelper](../DefaultPasswordHelper.md)