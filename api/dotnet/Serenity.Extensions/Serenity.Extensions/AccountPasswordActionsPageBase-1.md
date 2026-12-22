# AccountPasswordActionsPageBase&lt;TUserRow&gt; class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Base class for account password action pages, such as change password, set password, forgot password, and reset password.

```csharp
public abstract class AccountPasswordActionsPageBase<TUserRow> : MembershipPageBase<TUserRow>
    where TUserRow : class, IRow, IIdRow, IEmailRow, IPasswordRow, new()
```

## Public Members

| name | description |
| --- | --- |
| virtual [ChangePassword](AccountPasswordActionsPageBase-1/ChangePassword.md)(…) | Renders the change password page, or the set password page if the user has no password set. (2 methods) |
| virtual [ForgotPassword](AccountPasswordActionsPageBase-1/ForgotPassword.md)() | Renders the forgot password page. |
| virtual [ForgotPassword](AccountPasswordActionsPageBase-1/ForgotPassword.md)(…) | Sends a reset password email to the user with the specified email address, up to [`ForgotPasswordLimit`](./AccountPasswordActionsPageBase-1/ForgotPasswordLimit.md) times in [`ForgotPasswordLimitDuration`](./AccountPasswordActionsPageBase-1/ForgotPasswordLimitDuration.md). The response doesn't tell whether an email is sent. |
| virtual [ResetPassword](AccountPasswordActionsPageBase-1/ResetPassword.md)(…) | Validates the reset token and renders the reset password page if it is valid. (2 methods) |
| virtual [SendResetPassword](AccountPasswordActionsPageBase-1/SendResetPassword.md)(…) | Sends a reset password email to the current user, or returns a demo link in public demo mode. |
| [SetPassword](AccountPasswordActionsPageBase-1/SetPassword.md)() | Renders the set password page. |

## Protected Members

| name | description |
| --- | --- |
| [AccountPasswordActionsPageBase](AccountPasswordActionsPageBase-1/AccountPasswordActionsPageBase.md)() | The default constructor. |
| virtual [ForgotPasswordLimit](AccountPasswordActionsPageBase-1/ForgotPasswordLimit.md) { get; } | How many reset password emails a user can get in [`ForgotPasswordLimitDuration`](./AccountPasswordActionsPageBase-1/ForgotPasswordLimitDuration.md), whoever asks for them, 3 by default. Zero or less means no limit. |
| virtual [ForgotPasswordLimitDuration](AccountPasswordActionsPageBase-1/ForgotPasswordLimitDuration.md) { get; } | The duration of [`ForgotPasswordLimit`](./AccountPasswordActionsPageBase-1/ForgotPasswordLimit.md), 15 minutes by default. |
| virtual [ModuleFolder](AccountPasswordActionsPageBase-1/ModuleFolder.md) { get; } | The folder containing the password action module scripts. |
| virtual [ResetPasswordTokenLifetime](AccountPasswordActionsPageBase-1/ResetPasswordTokenLifetime.md) { get; } | How long a reset password link works, 3 hours by default. |
| virtual [GenerateResetPasswordToken](AccountPasswordActionsPageBase-1/GenerateResetPasswordToken.md)(…) | Generates a protected reset password token for the specified user. |
| virtual [GetForgotPasswordPageModel](AccountPasswordActionsPageBase-1/GetForgotPasswordPageModel.md)() | Gets the module page model for the forgot password page. |
| virtual [GetResetPasswordPageModel](AccountPasswordActionsPageBase-1/GetResetPasswordPageModel.md)(…) | Gets the module page model for the reset password page. |
| virtual [ModulePath](AccountPasswordActionsPageBase-1/ModulePath.md)(…) | Gets the module script path for the specified key. |
| virtual [PublishPasswordChanged](AccountPasswordActionsPageBase-1/PublishPasswordChanged.md)(…) | Tells the account event handlers, e.g. the one that emails the user, that the password of a user was changed, when the transaction is committed, if there is an [`IAccountEventPublisher`](./IAccountEventPublisher.md). |

## See Also

* class [MembershipPageBase&lt;TUserRow&gt;](./MembershipPageBase-1.md)
* interface [IRow](../../Serenity.Net.Services/Serenity.Data/IRow.md)
* interface [IIdRow](../../Serenity.Net.Services/Serenity.Data/IIdRow.md)
* interface [IEmailRow](../../Serenity.Net.Services/Serenity.Data/IEmailRow.md)
* interface [IPasswordRow](../../Serenity.Net.Services/Serenity.Data/IPasswordRow.md)
* **Source:** *[AccountPasswordActionsPageBase.cs](https://github.com/serenity-is/Serenity/blob/7c0f582cf36afe8ab94e273aec530b82444aa3c6/common-features/src/extensions/Modules/Membership/PasswordActions/AccountPasswordActionsPageBase.cs)*