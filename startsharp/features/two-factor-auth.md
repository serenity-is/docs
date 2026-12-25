# Two Factor Authentication

With two-factor authentication (2FA), a password is not enough to sign in: the user also enters a code from their email, phone
or authenticator app. So a stolen password can't be used on its own.

| Method | How the user gets the code |
| --- | --- |
| Email | It is sent to an email address of the user. |
| SMS | It is sent to a mobile phone number of the user. |
| Authenticator app | An app like Google Authenticator or Microsoft Authenticator shows it. It needs the `Business` level or above. |

## Setting It Up as a User

Each user turns it on for themselves, with *Two-factor authentication* on the
[My account](../../framework/accounts.md#my-account-startsharp) page (`~/2FA/UserSettings`). The page lists the methods that are
available. A user can set up more than one and choose which one is preferred at sign-in.

The page asks users to confirm their password first, see [Account Elevation](account-elevation.md), and it can't be used while
[logged in as another user](login-as-user.md).

Browsers where the user signed in before go on without a code. When there are any, the page offers to sign them out once the method is set up. The
[My account](../../framework/accounts.md#my-account-startsharp) page can do it at any time.

## Requiring It

A user who must have two-factor authentication and has not set it up is kept on the page that does it after signing in, see
[Account Setup](../../framework/accounts.md#account-setup). Administrators require it for a user in the *Security* tab of the
[User Management](user-management-page.md) page. The settings require it for everyone, or by role or permission:

```json
{
  "2FA": {
    "RequiredForAll": false,
    "RequiredForRoles": "Administrators, Managers",
    "RequiredForPermissions": "Administration:Security"
  }
}
```

`RequiredForRoles` has the keys of the roles, or the names of the ones without a key. Separate them with commas, as a name can have
spaces, e.g. `"Administrators, Site Managers"`. A super admin has every role and permission,
so must have it when any of them is listed.

It applies to the users who signed in with their passwords. The ones who sign in with an external provider are left to that
provider, unless `RequiredAuthTypes` has its authentication type too.

When a user loses their phone, an administrator who has the `Administration:Credentials` permission resets the methods in the same
*Security* tab. If two-factor authentication is
required for the user, they set it up again at the next sign-in.

## Turning On the Methods

The template registers the email and SMS methods in `Startup.cs`:

```cs
services.AddTwoFactorAuth();
```

The settings of a method are in a section of its own:

```json
{
  "2FA": {
    "Enabled": true,
    "Email": { "Enabled": true, "MaxAttempts": 3, "ThrottleDuration": 120, "ThrottleLimit": 5 },
    "SMS": { "Enabled": false }
  }
}
```

`MaxAttempts` is how many times a code can be tried. `ThrottleLimit` is how many codes can be sent in `ThrottleDuration` seconds.

The wrong codes of a user are also counted together, for all the methods. After 10 of them in 15 minutes, codes are refused for the
rest of that time. Set `MaxFailedCodes` and `FailedCodeMinutes` in the `2FA` section to change it, or `MaxFailedCodes` to 0 to turn it off.

To set up email or SMS, a user can request up to 10 codes in a day. Codes to sign in don't count. Set `MaxSetupCodesPerDay` in the `2FA`
section to change it, or to 0 to turn it off.

### Email

It uses the email settings of the application, see [Sending Emails](../../framework/emails.md). The codes go to the address that the
user verified for this method, also when the email address of the account changes later.

### SMS

The messages are sent by the `ISMSService` of the application. The one in the template, `FakeSMSService`, only writes them to text
files in `App_Data/SMS`, so it is registered only in development. Without an `ISMSService`, the method is not available. To have it in
production, register one that calls your SMS provider:

```cs
public class MySMSService : ISMSService
{
    public void Send(string phoneNumber, string text, string reason)
    {
        // call the API of the SMS provider
    }
}
```

The phone number has only digits, with a `+` before them when the user typed one, e.g. `+905551234567` or `5551234567`. If your
provider needs the country code, add it to a number without a `+`.

### Authenticator App

This method is in the `Serenity.Pro.BusinessExtensions` package (`Serenity.Pro.TwoFactorAuthenticator` before 10.17.0). The template
registers it when the project is created with the *Two-factor Authenticator* option:

```cs
services.AddTwoFactorAuth();
services.AddAuthenticatorTwoFactorMethod();
```

It is off by default. To turn it on, set its name in the app (`Issuer`), and an RSA key that encrypts the secrets of the users in
the database:

```json
{
  "2FA": {
    "Authenticator": {
      "Enabled": true,
      "Issuer": "My Application",
      "EncryptionKey": {
        "CertificateThumbprint": "..."
      }
    }
  }
}
```

The key is a certificate from the certificate store (`CertificateThumbprint`), a certificate or key file (`CertificatePath`, with
its `Password`), or the key itself (`PrivateKey`). Keep the key out of source control, and don't lose it: without it, the
users have to set up their apps again.

## Adding Your Own Method

Implement `ITwoFactorMethod`, whose `Notify` sends the code and `Validate` checks the one that the user enters, and register it:

```cs
services.AddSingleton<ITwoFactorMethod, MyTwoFactorMethod>();
```

The settings page of the user links to `~/2FA/Configure{TypeKey}`, so the application also needs a page there to set it up. The
source of the email method in Pro.Extensions is a good example to start from.

## Where It Is Checked

The login page shows a box for each digit of the code, and checks the code once its last digit is typed. It takes the number of digits from
the `Code` of the result of `Notify`, or its `CodeLength` for a method that doesn't send one, like an authenticator app. When a method gives
neither, the login page has a plain number input, so set `CodeLength` in a method of your own.

![Typing a two-factor code at sign-in](img/two-factor-code.webp)

The login page calls `ITwoFactorManager.HandleLogin`, which sends the code and then checks it. The
[token endpoints](../../framework/accounts.md#token-endpoints) don't give a token for the password of a user who has two-factor
authentication, as they can't ask for the code.
