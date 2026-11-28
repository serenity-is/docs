# ResetPasswordEmailTexts class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The texts of the email with the link that resets the password, see the `ResetPasswordEmail` view. Its subject is [`EmailSubject`](./ResetPasswordFormTexts/EmailSubject.md).

```csharp
public static class ResetPasswordEmailTexts
```

## Public Members

| name | description |
| --- | --- |
| static readonly [Button](ResetPasswordEmailTexts/Button.md) | The button that opens the page that sets the new password. |
| static readonly [Expires](ResetPasswordEmailTexts/Expires.md) | How long the link works, in hours. |
| static readonly [Greeting](ResetPasswordEmailTexts/Greeting.md) | The greeting, with the name of the user. |
| static readonly [Ignore](ResetPasswordEmailTexts/Ignore.md) | What to do if the user didn't ask for it. |
| static readonly [Intro](ResetPasswordEmailTexts/Intro.md) | Why the email was sent, with the title of the site. |
| static readonly [IntroNoSite](ResetPasswordEmailTexts/IntroNoSite.md) | Why the email was sent, when the site has no title. |

## See Also

* **Source:** *[ResetPasswordEmailTexts.cs](https://github.com/serenity-is/Serenity/blob/95da51d246831b809a139ae4a17f0dbb007db073/common-features/src/extensions/Modules/Membership/PasswordActions/ResetPasswordEmailTexts.cs)*