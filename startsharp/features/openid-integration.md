# OpenId Server Integration

We offer a package that integrates the Serenity Framework with the [OpenIddict](https://github.com/openiddict/openiddict-core) package, making it easy to incorporate OAuth authentication into your application. 

Making it easy for third-party applications to use your services.

You can try out our mobile application that is using OpenId package to connect worklog example in our demo.

[Android](https://play.google.com/store/apps/details?id=com.serenity.demoapp), [IOS](https://apps.apple.com/app/serenity-demo/id1661650380)

To give you an idea of how our package works, here's an example authorization code flow.

[Start Example Authorization Code Flow](https://demo.serenity.is/connect/authorize?client_id=serenity_documentation&response_type=code&scope=openid&redirect_uri=https%3A%2F%2Fdemo.serenity.is%2FAdministration%2FOpenId%2FExampleRedirect&code_challenge=uFmJvmNeYE3ZvHTmXNSBmvGPMzQIozTwt0K6OS5KHWE&code_challenge_method=S256&prompt=login%20consent)

![OpenId Integration](./img/openid-integration.png)

## Enabling the Server

The settings are in the `OpenIdSettings` section of `appsettings.json`. Set `EnableServer` to true, and list the applications that can use
your site:

```json
"OpenIdSettings": {
  "EnableServer": true,
  "RequirePkce": true,
  "Applications": [
    {
      "ClientId": "my_mobile_app",
      "DisplayName": "My Mobile App",
      "Type": "public",
      "RedirectUris": [ "mymobileapp:/oauth2redirect" ],
      "Permissions": [
        "ept:authorization", "ept:token", "gt:authorization_code", "gt:refresh_token",
        "rst:code", "scp:profile", "scp:email", "scp:offline_access"
      ]
    }
  ]
}
```

The addresses of the server are `connect/authorize`, `connect/token`, `connect/revoke` and `connect/logout`.

### Permissions of an Application

An application can only use what is in its `Permissions`:

| Permission | Description |
| --- | --- |
| `ept:authorization`, `ept:token` | The endpoints to sign in and to get a token. |
| `ept:revocation`, `ept:end_session` | The endpoints to revoke a token and to sign the user out. |
| `gt:authorization_code`, `rst:code` | The authorization code flow, where the user signs in on your site. |
| `gt:refresh_token`, `scp:offline_access` | Renews the access token without a new sign-in. |
| `gt:password` | The application asks for the password itself. Avoid it, except for an application of your own. |
| `scp:<name>` | A scope that the application can ask for, e.g. `scp:email`. |

`IconUrl` is the icon of the application on the consent page, e.g. `~/images/my-app.png`. To show its name in the language of the user,
add the translations to `DisplayNames`, e.g. `"DisplayNames": { "de": "Meine App" }`.

### Limiting What an Application Can Do

A scope can limit the permission keys that a token has, with its `PermissionFilters`:

```json
"OpenIdSettings": {
  "Scopes": [
    { "Name": "profile" },
    { "Name": "email" },
    { "Name": "worklog", "PermissionFilters": [ "Regex:^WorkLog:.*" ] }
  ]
}
```

A token with the `worklog` scope can only use the permissions of its user that start with `WorkLog:`. A filter is a permission key, a
`Regex:` pattern, or `Role:` with the name of a role. Add `scp:worklog` to the `Permissions` of the applications that can ask for it.

If a scope has filters, the others without any, like `profile` here, don't give permissions. If none has them, a token can use all the
permissions of its user. New StartSharp projects have these three scopes.

### Requiring PKCE

PKCE (Proof Key for Code Exchange) makes sure that only the application that asked for an authorization code can use it. With
`RequirePkce`, the server refuses an application that asks for a code without it.

It is off when the setting is missing, and on in new StartSharp projects. If you have applications that don't use PKCE yet, leave it off
and require it for the others with their `Requirements`:

```json
{
  "ClientId": "my_mobile_app",
  "Requirements": [ "ft:pkce" ]
}
```

### Asking for a New Sign-In

An application can ask the user to sign in again, e.g. before a payment, with these parameters of `connect/authorize`:

- `prompt=login` always asks for a new sign-in.
- `max_age` asks for it when the user signed in more than this number of seconds ago.

The `auth_time` claim of the identity token tells the application when the user signed in. In the code of your site,
`User.GetSignInTime()` returns the same time from the sign-in cookie, see [Accounts](../../framework/accounts.md#sessions).

### Ending a Session

An application is tied to the session that the user connected it in. If the user ends that session in the session list of the **My account** page,
the application can't renew its tokens anymore, and stops when its current access token expires. The applications that were connected in other
sessions go on.

- A normal sign-out, or a session that expires, doesn't stop the application.
- **Sign out of all other sessions**, a password change, and **Sign out everywhere** of an administrator, revoke the tokens of all applications.
- An application that was connected before you upgraded stops only with these, until the user connects it again.
- Keep `RetentionDays` of the [sessions](../../framework/accounts.md#sessions) at 14 or more, which is how long an unused refresh token is
  valid. If you set a longer `RefreshToken` [lifetime](#token-lifetimes), raise it to that.

### Token Lifetimes

`TokenLifetime` sets how long the tokens are valid. An application can have its own, which is used instead:

```json
"OpenIdSettings": {
  "TokenLifetime": {
    "AccessToken": "00:30:00",
    "RefreshToken": "30.00:00:00"
  },
  "Applications": [
    {
      "ClientId": "my_mobile_app",
      "TokenLifetime": { "AccessToken": "00:10:00" }
    }
  ]
}
```

| Setting | Default | Description |
| --- | --- | --- |
| `AccessToken` | `01:00:00` | How long an application can use your services before it needs a new token. |
| `RefreshToken` | `14.00:00:00` | How long an application can stay unused before the user must connect it again. |
| `IdentityToken` | `00:20:00` | How long the token that tells who the user is can be used. |
| `AuthorizationCode` | `00:05:00` | The time to exchange the code of a sign-in for the tokens. |

The values are `hours:minutes:seconds`, with the days and a dot before them if needed. A number alone means days, so `30` is 30 days.

### Token Cleanup

The *OpenID token cleanup* job runs every day at 03:30. It removes the tokens and authorizations that are no longer valid, and were created
more than `TokenRetentionDays` ago. The default is 14 days, and 0 keeps them forever:

```json
"OpenIdSettings": {
  "TokenRetentionDays": 30
}
```

You can see its runs on the [Background Jobs](./background-task-system.md) page. Tokens that are still valid are never removed.

### Certificates

The server encrypts and signs its tokens with certificates. Without any settings it creates development certificates on the machine it runs
on. Don't use them on a published site: another server can't read the tokens, and all tokens are lost with the machine. The site logs a
warning when it uses them outside the development environment.

Install your own certificates, and set their thumbprints:

```json
"OpenIdSettings": {
  "EncryptionCertificateThumbprint": "...",
  "SigningCertificateThumbprint": "..."
}
```

## Signing In with External Providers

The other direction is also possible: your users can sign in to your site with a Google, GitHub, Microsoft or Apple account. This doesn't
need the server. Set `EnableClient` to true, and add the providers you want:

```json
"OpenIdSettings": {
  "EnableClient": true,
  "ExternalProviders": {
    "Google": {
      "ClientId": "...",
      "ClientSecret": "..."
    }
  }
}
```

In the account of the provider, register `https://<your site>/callback/login/google` as the redirect address. For the others, the last part
is `github`, `microsoft` or `apple`.

### Sign in with Apple

Apple has no client secret. Give the provider these settings instead, and leave `ClientSecret` out:

| Setting | Value |
| --- | --- |
| `ClientId` | The identifier of your Services ID |
| `TeamId` | The ID of your team in the Apple developer account |
| `KeyId` | The ID of the key that you created for *Sign in with Apple* |
| `SigningKey` | The contents of the `.p8` file of that key, with or without its first and last lines |

```json
"OpenIdSettings": {
  "EnableClient": true,
  "ExternalProviders": {
    "Apple": {
      "ClientId": "com.example.web",
      "TeamId": "ABCDE12345",
      "KeyId": "FGHIJ67890",
      "SigningKey": "..."
    }
  }
}
```

> Keep client secrets and the signing key in a secret store or in environment variables, not in `appsettings.json`.

`Startup.cs` of StartSharp already registers the four providers with `AddExternalAuthentication`. One without settings is left out.

## See Also

- [Accounts](../../framework/accounts.md) — sessions, sign-up with an external account and password policies
- [Confirming With an External Provider](../../framework/authorization.md#confirming-with-an-external-provider)
- [Mobile Application](./mobile-application.md)
