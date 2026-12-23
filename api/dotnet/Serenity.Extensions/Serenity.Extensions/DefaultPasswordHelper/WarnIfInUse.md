# DefaultPasswordHelper.WarnIfInUse&lt;TUserRow&gt; method

Logs a warning if the first user, see SystemUserId, is active and must change the default password.

```csharp
public static void WarnIfInUse<TUserRow>(IServiceProvider services, Func<TUserRow, bool> mustChange)
    where TUserRow : class, IRow, IIdRow, INameRow, IPasswordRow, new()
```

| parameter | description |
| --- | --- |
| TUserRow | User row type |
| services | The services of the application |
| mustChange | Tells whether the user, who has the fields that [`IsUsedBy`](./IsUsedBy.md) needs, must change the password |

## See Also

* interface [IRow](../../../Serenity.Net.Services/Serenity.Data/IRow.md)
* interface [IIdRow](../../../Serenity.Net.Services/Serenity.Data/IIdRow.md)
* interface [INameRow](../../../Serenity.Net.Services/Serenity.Data/INameRow.md)
* interface [IPasswordRow](../../../Serenity.Net.Services/Serenity.Data/IPasswordRow.md)
* class [DefaultPasswordHelper](../DefaultPasswordHelper.md)