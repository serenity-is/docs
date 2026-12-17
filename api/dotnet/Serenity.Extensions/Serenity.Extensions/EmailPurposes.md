# EmailPurposes class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

What the emails the framework sends are for, for [`Purpose`](./EmailSendOptions/Purpose.md). These stay the same when the templates the emails are rendered from change.

```csharp
public static class EmailPurposes
```

## Public Members

| name | description |
| --- | --- |
| const [AccountChanged](EmailPurposes/AccountChanged.md) | The email that tells a user that the account changed, e.g. the password. |
| const [Activation](EmailPurposes/Activation.md) | The email with the link to activate a new account. |
| const [ExceptionLogNotification](EmailPurposes/ExceptionLogNotification.md) | The email with the new and regressed issues of the exception log. |
| const [Invitation](EmailPurposes/Invitation.md) | The email with the invitation to sign up. |
| const [Notification](EmailPurposes/Notification.md) | The email of a notification that the user did not read in the application. |
| const [PasswordReset](EmailPurposes/PasswordReset.md) | The email with the link to reset the password. |
| const [ReportSchedule](EmailPurposes/ReportSchedule.md) | The email of a scheduled report. |
| const [TwoFactorCode](EmailPurposes/TwoFactorCode.md) | The email with a code for two-factor authentication. |

## See Also

* **Source:** *[EmailPurposes.cs](https://github.com/serenity-is/Serenity/blob/8025826e575bf8130aad802ad86062a525cebfd7/common-features/src/extensions/Modules/EmailSender/EmailPurposes.cs)*