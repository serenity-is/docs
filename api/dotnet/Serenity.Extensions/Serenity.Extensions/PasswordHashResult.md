# PasswordHashResult structure
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The values that are saved for the password of a user, see IPasswordRow.

```csharp
public struct PasswordHashResult : IEquatable<PasswordHashResult>
```

| parameter | description |
| --- | --- |
| Hash | The value of the hash column. |
| Salt | The value of the salt column. |

## Public Members

| name | description |
| --- | --- |
| [PasswordHashResult](PasswordHashResult/PasswordHashResult.md)(…) | The values that are saved for the password of a user, see IPasswordRow. |
| [Hash](PasswordHashResult/Hash.md) { get; set; } | The value of the hash column. |
| [Salt](PasswordHashResult/Salt.md) { get; set; } | The value of the salt column. |

## See Also

* **Source:** *[PasswordHashResult.cs](https://github.com/serenity-is/Serenity/blob/master/common-features/src/extensions/Modules/Membership/PasswordHashing/PasswordHashResult.cs)*