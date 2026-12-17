# MigrationUtils.AsUserIdType method (1 of 2)

Sets the type of a column that is added to a table based on the user ID field type in the given user entity options.

```csharp
public static IAlterTableColumnOptionOrAddColumnOrAlterColumnSyntax AsUserIdType(
    this IAlterTableColumnAsTypeSyntax syntax, IOptions<UserEntityOptions>? userEntityOptions)
```

| parameter | description |
| --- | --- |
| syntax | The column syntax. |
| userEntityOptions | The user entity options. |

## See Also

* class [UserEntityOptions](../../../Serenity.Net.Services/Serenity.Data/UserEntityOptions.md)
* class [MigrationUtils](../MigrationUtils.md)

---

# MigrationUtils.AsUserIdType method (2 of 2)

Sets the column type based on the UserEntityOptions.IdFieldType, which can be Int32Field, Int64Field, StringField, or GuidField.

```csharp
public static ICreateTableColumnOptionOrWithColumnSyntax AsUserIdType(
    this ICreateTableColumnAsTypeSyntax syntax, IOptions<UserEntityOptions>? userEntityOptions)
```

| parameter | description |
| --- | --- |
| syntax | The column syntax to set the type for. |
| userEntityOptions | User entity options, will default to Int32Field if null. |

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | Thrown when the UserEntityOptions.IdFieldType is not supported. |

## See Also

* class [UserEntityOptions](../../../Serenity.Net.Services/Serenity.Data/UserEntityOptions.md)
* class [MigrationUtils](../MigrationUtils.md)