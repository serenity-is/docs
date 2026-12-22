# PasswordVerification enumeration
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The result of checking a password, see [`Verify`](./IPasswordHashService/Verify.md).

```csharp
public enum PasswordVerification
```

## Values

| name | value | description |
| --- | --- | --- |
| Failed | `0` | The password is wrong, or the user has no password. |
| Success | `1` | The password is right. |
| SuccessRehashNeeded | `2` | The password is right, but its hash is weaker than the ones made now, so it should be hashed again and saved. |

## See Also

* **Source:** *[PasswordVerification.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/Membership/PasswordHashing/PasswordVerification.cs)*