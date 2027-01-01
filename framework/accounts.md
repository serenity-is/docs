# Accounts, Sessions and Sign-in

Serenity.Extensions has a set of account services that the StartSharp template builds its membership pages on: policies that
decide who may sign in with a password, requirements that keep a user on a setup page until it is done, account events that
record and email the changes of an account, sessions that tie the sign-in cookies to records that can be ended, and
invitations. They are small abstractions in the `Serenity.Extensions` namespace, so an application can replace or extend
each of them; **Serenity.Pro.Extensions** provides the stores, the pages and the settings that the StartSharp template uses,
and the template registers them in `Startup.cs`, or in `Startup.Accounts.cs` in StartSharp. `AddAccountServices()`
registers the basic ones with one call, see [Initialization and Startup](initialization.md#the-startup-class).

The pages that change the security of an account are also the ones that are not available while a user is impersonated,
see [Impersonation](authorization.md#impersonation-in-the-same-browser).

## Who Can Sign In With a Password

A sign-in with a password can be refused *after* the password is checked, for a reason that has nothing to do with the
password itself, e.g. an account that signs in with an external provider, whose password would get around the multi-factor
authentication of the provider. `IPasswordSignInPolicy` decides this:

```cs
public class MyPasswordSignInPolicy : IPasswordSignInPolicy
{
    public string? GetDenial(IUserDefinition user)
    {
        return (user as UserDefinition)?.Source == "ldap" ? "This account signs in with the directory." : null;
    }
}

// Startup.cs
services.TryAddEnumerable(ServiceDescriptor.Singleton<IPasswordSignInPolicy, MyPasswordSignInPolicy>());
```

A sign-in page asks the policies after the password is valid, with `ValidatePasswordSignIn`, which throws a `ValidationError`
with the `PasswordSignInDeniedCode` (`"PasswordSignInDenied"`) code and the message of the first denial:

```cs
HttpContext.RequestServices.ValidatePasswordSignIn(username!);
```

`GetPasswordSignInDenial(username)` returns the message instead, for code that wants to show it in another way. Both live in
[PasswordSignInPolicyExtensions](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PasswordSignInPolicyExtensions.md).

The sign-in page of StartSharp and the password grant of its OpenID server call them. The sign-in page of Serene does not,
so a policy registered there has no effect until its `Login` action calls `ValidatePasswordSignIn`.

### Who Can Change the Password

Some users have a password that your application only knows a copy of, e.g. the ones of a directory. A change in the application would soon be
lost. `IPasswordChangePolicy` tells why such a user can't change it, or returns null:

```cs
public class DirectoryPasswordChangePolicy(ITextLocalizer localizer, IDirectoryService? directoryService = null) : IPasswordChangePolicy
{
    public string? GetDenial(IUserDefinition user)
    {
        return directoryService != null && user is UserDefinition { Source: "ldap" } ?
            ChangePasswordValidationTexts.PasswordManagedByDirectory.ToString(localizer) : null;
    }
}

// Startup.cs, or Startup.Accounts.cs in StartSharp
services.AddSingleton<IPasswordChangePolicy, AppServices.DirectoryPasswordChangePolicy>();
```

Both templates have this one. The change, set and reset password pages (`AccountPasswordActionsPageBase`) show the message instead of the form, and
their services fail with the `PasswordChangeDenied` code. *My account* shows it without a *Manage* button, and `PasswordChangeRequirement` doesn't
ask these users for a new password. The *Forgot password* page answers as always and sends the email, as it must not tell who has an account; the
link in it shows the message.

An administrator can't set the password of such a user either: the user service of both templates asks the policy too, with a message of its own.

### Token Endpoints

The password grant of a token endpoint can't ask for a two-factor code, nor send the user to a page that sets something up,
so a password alone should not get a token for such a user. `IPasswordGrantPolicy` refuses those; the sign-in policies are
asked first, as anything that refuses a sign-in with the password refuses a token too:

```cs
var denial = HttpContext.RequestServices.GetPasswordGrantDenial(username);
if (denial != null)
    return new BadRequestResult(); // e.g. an invalid_grant with this error_description
```

[GetPasswordGrantDenial](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PasswordGrantPolicyExtensions/GetPasswordGrantDenial.md)
asks the `IPasswordSignInPolicy`s, then the `IPasswordGrantPolicy`s, and returns the first denial.
`AddAccountSetup()` registers `AccountSetupPasswordGrantPolicy`, and the two-factor feature of Pro registers
`TwoFactorPasswordGrantPolicy`, so `AddAccountSetup()` and `AddTwoFactorAuth()` are enough for the common cases.

A policy can check two-factor authentication without depending on its implementation, through
[ITwoFactorStatus](../api/dotnet/Serenity.Extensions/Serenity.Extensions/ITwoFactorStatus.md)
(`IsActiveFor(username)`).

## Account Setup

Some users must do something before they can use the application, e.g. change a password that an administrator set, or set
up two-factor authentication. An
[IAccountSetupRequirement](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IAccountSetupRequirement.md) says what, and
[AccountSetupFilter](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountSetupFilter.md) keeps the user on the page
that does it:

```cs
services.AddAccountSetup(); // the filter, PasswordChangeRequirement and the password grant policy
```

- A page redirects to the `SetupUrl` of the first requirement the user must do, ordered by `Order`.
- A service fails with the `AccountSetupRequired` code ([AccountSetupFilter.SetupRequiredCode](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountSetupFilter/SetupRequiredCode.md)),
  whose error arguments are the path of that page, which a page handles by going there.
- An action or a controller with [AllowDuringAccountSetup](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AllowDuringAccountSetupAttribute.md)
  can still be used, e.g. the password and two-factor pages, the confirmation of the password, and signing in and out.
- It is checked on each request, so a requirement applies at once, and ends when it is done.

An application adds its own requirements, e.g. to accept the terms of use:

```cs
public class AcceptTermsRequirement : IAccountSetupRequirement
{
    public int Order => 30;
    public string SetupUrl => "~/Account/AcceptTerms";
    public bool IsRequired(ClaimsPrincipal user) => /* fast, e.g. from the cached user definition */;
    public string GetMessage(ITextLocalizer localizer) => localizer.TryGet("Site.Account.AcceptTermsRequired")!;
}

services.TryAddEnumerable(ServiceDescriptor.Singleton<IAccountSetupRequirement, AcceptTermsRequirement>());
```

`AddAccountSetup()` also registers [PasswordChangeRequirement](../api/dotnet/Serenity.Extensions/Serenity.Extensions/PasswordChangeRequirement.md),
which requires a password change for the users whose definitions say so, for the sign-ins with the password (an external
provider has no password of the application to change). That means the user definition implements
[IHasPasswordChangeRequired](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IHasPasswordChangeRequired.md), and the
user row implements [IPasswordChangeRequiredRow](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IPasswordChangeRequiredRow.md),
so the flag is cleared when the password is changed or reset, by `AccountPasswordActionsPageBase`. StartSharp adds a nullable
`PasswordChangeRequired` column to `Users` for this.

### The Default Password

The `admin` user of a new project has the password `serenity`, which anyone can read in this documentation. So in the `Development` environment
you can go on using it, but in any other one, e.g. `Production` or `Staging`, a user who signs in with it goes to the change password
page, and can't do anything else until it is changed. Services and tokens are refused too. While the first user still has it, the application logs a
warning each time it starts.

The rule is in your project: `DefaultPassword.cs` decides who must change it, and `DefaultPasswordHelper` of Serenity.Extensions checks the password when the
user signs in. There is no flag in the database that could be copied from one environment to another. The public demo is left out.

> Sign in and change the password right after you publish a new site. The first one who signs in chooses the new password, and that
> should be you.

## Account Events

An [IAccountEventPublisher](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IAccountEventPublisher.md) tells the
[IAccountEventHandler](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IAccountEventHandler.md)s about what happened to
an account, so the user can be emailed about a change that the user did not make, and the changes can be logged:

```cs
services.AddAccountEvents(); // the publisher and the email handler
```

- An event has a kind ([AccountEventKind](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountEventKind.md)), the
  user, who did it (`ActorUserId`, `ActorUsername`), when, and from where (`IPAddress`, `UserAgent`), plus what the kind
  needs: `OldValue` / `NewValue` (e.g. an old and a new email address), `Method` (e.g. `"Password"` or the name of an
  external provider), and `Reason` (e.g. why a sign-in failed).
- The kind covers the changes (password, email, username, two-factor methods, reset of the two-factor authentication), the
  sign-ins (`SignedIn`, `SignInFailed`, `SignedOut`), the confirmations (`Elevated`, `ElevationFailed`),
  `PasswordResetRequested`, `SessionsRevoked`, `ImpersonationStarted` / `ImpersonationEnded` and the invitations.
- `Publish` fills what the event leaves out and tells the handlers **when the unit of work is committed**, so a change that
  rolls back is not announced. The user is read after the commit, as reading it inside the transaction can wait on the row
  lock of the change. An exception of a handler is logged and does not undo the change.

```cs
accountEvents.Publish(new AccountEvent { Kind = AccountEventKind.PasswordChanged, UserId = userId }, uow);

services.AddSingleton<IAccountEventHandler, MyAccountChangeLog>(); // an application adds its own handlers
```

The sign-in events have convenience methods in
[SignInEventExtensions](../api/dotnet/Serenity.Extensions/Serenity.Extensions/SignInEventExtensions.md): `PublishSignIn`,
`PublishSignInFailed` (with a `SignInFailureReasons` reason, or a `PasswordValidationResult`) and `PublishSignOut`. A failed
sign-in with a username that no user has is published without it, as it may be a password typed in the wrong box.

### Emails About the Changes

`AddAccountEvents()` also registers [AccountEventEmailHandler](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountEventEmailHandler.md),
which emails the user only about the changes of the account (`IsEmailed`), not about the sign-ins, and sends the email of
a changed address to the old one. The `AccountEventEmails` section turns it off or leaves some kinds out:

```json
"AccountEventEmails": {
  "Enabled": true,
  "Skip": "UsernameChanged"
}
```

The email is the `Membership/AccountEvents/AccountEventEmail.cshtml` view of the `Serenity.Extensions` area, which an
application replaces with a view of the same path, and its texts are under `Emails.AccountEvent.`. A kind can have a view of
its own, e.g. `AccountEventEmail.PasswordChanged.cshtml`, which `GetViewName` prefers.

StartSharp stores the events in the [audit log](../startsharp/features/data-audit-log.md) with `AddAccountEventLog()`,
with the `AccountEventLog` settings (`RetentionDays`, `ViewPermission`), and lists them on the activity tabs of the user
management page and on the Audit Log page, see
[Sign-in Log and Account Activity](../release-notes/10.9.0.md#sign-in-log-and-account-activity-startsharp). The events of
the earlier versions, in the `acc_Events` table, are imported into the audit log by the *Audit log import* background
job, and the *Audit log cleanup* job removes the account events older than `RetentionDays`.

### The Emails of the Account

The password reset, account change, activation, invitation and two-factor code emails share a layout,
`~/Areas/Serenity.Extensions/Shared/_EmailLayout.cshtml`, with the title of the site, the content in a box, a button for the
link (`_EmailButton`, `EmailButtonModel`) and the signature. It uses tables and inline styles, as email clients ignore style
sheets. An application changes the look of all of them with a view of the same path in its own project.

An email that code builds is an [EmailMessageModel](../api/dotnet/Serenity.Extensions/Serenity.Extensions/EmailMessageModel.md)
(greeting, paragraphs, a code, a button, notes), rendered by an `IEmailMessageRenderer`. `AddEmailSender()` registers
`RazorEmailMessageRenderer`, which uses the `EmailMessage` view; without it, `BasicEmailMessageRenderer` renders simple HTML.

The account emails are sent with an [EmailSendOptions](emails.md#what-an-email-is-for-and-who-it-goes-to) that gives
their `Purpose` (`EmailPurposes.AccountChanged`, `PasswordReset`, `Activation`, `Invitation` or `TwoFactorCode`), their
`Recipients` as `EmailRecipient` records with the user they belong to, and, where there is one, the template they were
rendered from, so the [email queue](../startsharp/features/batch-mail-queue.md) can categorize them and list them by user.
The password reset email is `Sensitive`, as the queue must not show the reset link on its page.

The texts are localizable (`ResetPasswordEmailTexts`, `EmailLayoutTexts`, `AccountEventEmailTexts`, the `ActivateEmail*` texts
of `SignUpFormTexts`), and `AccountPasswordActionsPageBase.ResetPasswordTokenLifetime` (3 hours), which a subclass of the
page overrides, decides how long a password reset link works, which the email tells.

When several active users have the email address typed on the *Forgot password* page, they get one email with a link for each, next to the
username. `FindUsersToReset` of the same class finds these users, and `ForgotPasswordMaxUsers` (20) limits them. Your own version of
`ResetPasswordEmail.cshtml` should show the `Links` of its model, as `ResetLink` is only the first of them.

The links of a user only go to the email address of that user, and each different address gets an email of its own.

The activation email greets the user by the email address, not by the display name, as the address isn't verified yet. The password reset
email does the same for a user who isn't active yet.

A new password must differ from the current one. The *Change password* page checks this. The reset link checks it too, for a user who
has to change the password.

## Password Hashing

The passwords are not stored, only a hash of them. It is slow on purpose, so somebody who gets a copy of the users table can try only a few
passwords in a second. `AddPasswordHashing()`, which `AddAccountServices()` of the templates calls, registers `IPasswordHashService` for it:

```cs
services.AddPasswordHashing();
```

```cs
var result = passwordHash.Hash(password); // result.Hash and result.Salt are for the two columns

if (passwordHash.Verify(password, user.PasswordHash, user.PasswordSalt) == PasswordVerification.Failed)
    throw new ValidationError("InvalidPassword", "The password is wrong.");
```

- It uses the `PasswordHasher` of ASP.NET Core Identity (PBKDF2 with HMAC-SHA512). The hash has its own random salt in it, so
  `PasswordSalt` only has the text `pbkdf2`. The hash is 84 characters long, so the columns of the older versions are enough.
- `Membership:PasswordHashIterations` is the number of rounds, 210,000 by default. A sign-in then takes about a tenth of a second of one processor core.
- `Verify` also knows the hashes of the versions before, and returns `SuccessRehashNeeded` for them, and for the ones with fewer rounds than the
  setting. The `UserPasswordValidator` of the templates then saves a new hash, so the old ones are renewed as the users sign in.
- Check the password also when there is no such user, with `null` for the hash, and it takes the same time. Otherwise the time would tell which
  usernames exist.

Without `AddPasswordHashing()`, the change and reset password pages write the hashes of the older versions, for the projects whose
`UserPasswordValidator` doesn't know the new ones. So take all the changes of the templates together, see the release notes.

## Sessions

A sign-in cookie used to be valid until it expired, so a password change, a sign-out elsewhere, or a deactivated user could
not end it early. `AddAccountSessions()` ties the sign-in cookies of the default cookie scheme to sessions:

```cs
services.AddAccountSessions();
```

- A sign-in starts a session whose ID the cookie carries as a claim ([AccountSessionClaimTypes.SessionId](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountSessionClaimTypes/SessionId.md)).
- The session is checked at most every `AccountSessions:ValidationMinutes` (1), and a cookie of a session that ended, or of a
  user who is no longer active or has another username now, is signed out. A cookie issued before the sessions adopts one on its next check, so nobody is
  signed out by the upgrade.
- A sign-out ends the session, and a password change ends the other sessions of the user, or all of them when an
  administrator or a reset link sets the password. A reset of the two-factor authentication by an administrator, and a
  change of the username, end all of them too ([AccountSessionEventHandler](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountSessionEventHandler.md)).
- The cookie also keeps when the user signed in, in the
  [AccountSessionClaimTypes.SignInTime](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountSessionClaimTypes/SignInTime.md)
  claim. Read it with `User.GetSignInTime()`, which returns null for a cookie from an earlier version.
- The sign-in cookie events do the work, so no sign-in code changes. An application that gives the cookie events as a type
  (`EventsType`) calls `AccountSessionCookieValidator` from them instead.

The [AccountSessionOptions](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountSessionOptions.md) come from the
`AccountSessions` section:

| Setting | Default | Meaning |
| --- | --- | --- |
| `Enabled` | `true` | Tracks and checks the sessions. |
| `ValidationMinutes` | `1` | How often a cookie's session is checked. |
| `IdleMinutes` | the cookie expiration | When a session that was not used is no longer listed as active. |
| `Concurrent` | `Allow` | `SignOutOthers` lets a user have one session only: a new sign-in ends the others. |
| `RetentionDays` | `90` | How long the sessions that ended are kept. `0` keeps them forever. |

If your pages call a service by themselves, e.g. every minute to check for something new, an open page would keep its user
signed in. Put `[PassiveRequest]` on the action, and call `services.AddPassiveRequests()`:

```cs
[HttpPost, PassiveRequest]
public OrderCountResponse WaitingOrders(ServiceRequest request, IDbConnection connection)
```

A call of such an action is authorized like any other, but it doesn't extend the sign-in cookie, or change when the session
was last used. `AddNotifications()` of [Notifications](../startsharp/features/notifications.md) calls `AddPassiveRequests()` too.

The sessions are stored by an `IAccountSessionStore` that the application registers. Without one, or with `Enabled: false`, only the user of
the cookie is checked, on each request, and signed out when deactivated, deleted or renamed. `AddSignInCookieValidation()` registers
only this check, which is what Serene does.
StartSharp registers the `acc_Sessions` table with `AddAccountSessionStore()`. The pages use
[IAccountSessionManager](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IAccountSessionManager.md) to list the active
sessions of a user (`ListActive`) and end one (`End`) or all but one (`EndAll`), which records why on the session with an
`AccountSessionEndReason` and publishes `AccountEventKind.SessionsRevoked`. With an `IAccountTokenRevoker`, ending the
sessions for security also revokes the tokens of the user, e.g. the ones that the OpenID server gave to the apps. Ending one session only
stops the apps that were [connected in it](../startsharp/features/openid-integration.md#ending-a-session).
`AddAccountSessionStore()` also registers the *Account session cleanup* background job, which removes the sessions that ended
(or were not seen) more than `RetentionDays` ago every hour. Until that job runs, the store still removes them while it adds
a session.

## Invitations and Sign-up

Instead of creating an account and choosing a password for someone, an administrator can invite the person by email.
`IInvitationManager` holds the invitation's email address, name and roles, and its link, whose token is stored only hashed;
the link works once, until it expires, or is sent again or revoked:

| Member | Purpose |
| --- | --- |
| `Invite(InvitationDraft)` | Sends an invitation, after the policies allow it. |
| `Resend(id)` | Sends it again with a new link, so the old one no longer works. |
| `Revoke(id)` | Makes its link stop working. |
| `Delete(ids)` | Deletes the accepted, revoked and expired invitations, revoking a pending one first; returns how many. |
| `FindPending(token)` | Gets the invitation of a link that can still be accepted. |
| `Accept(token, userId, uow)` | Accepts it for the user the application creates, and gives the roles the inviter can still give. |

Who can invite whom, with which roles, is decided by the
[IInvitationPolicy](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IInvitationPolicy.md)s: a denial of any wins, else at
least one must allow it, so nothing is invited unless a policy says so:

```cs
public class TeacherInvitationPolicy(IPermissionService permissions) : IInvitationPolicy
{
    private const string StudentRoleId = "5";

    public InvitationDecision Check(ClaimsPrincipal inviter, InvitationDraft invitation, out string? reason)
    {
        reason = null;
        return permissions.HasPermission("School:InviteStudents") && invitation.RoleIds.All(x => x == StudentRoleId) ?
            InvitationDecision.Allow : InvitationDecision.Abstain;
    }
}
```

StartSharp registers the manager, its store and the default policy with `AddInvitations()` of Serenity.Pro.Extensions,
which also has the `InvitationEndpoint` (`~/Services/Serenity.Pro.Invitation/...`) that the user management page calls.
The default policy lets the holders of `Invitations:Permission` (`Administration:Invite`) invite. The ones who also have
`Invitations:UserManagementPermission` (`Administration:Security`) invite with the roles whose permissions they could grant
([IRoleGrantedPermissionsProvider](../api/dotnet/Serenity.Extensions/Serenity.Extensions/IRoleGrantedPermissionsProvider.md)).
The others only give the roles whose permissions they all have themselves. Set `UserManagementPermission` to an empty text to let
everyone who can invite give the roles whose permissions they could grant.
Whichever policy allows an invitation, the manager asks for the password confirmation when one of its roles has a sensitive
permission. The invitation is accepted on the sign-up page, with a password or an external login of the same verified address.

```json
"Invitations": {
  "Enabled": true,
  "Permission": "Administration:Invite",
  "UserManagementPermission": "Administration:Security",
  "ExpirationDays": 7
}
```

`Enabled: false` turns the invitations off, and the links already sent stop working. An address that a user has, or that
has a pending invitation, can't be invited again (a validation error); the pending invitation can be sent again with
`Resend` instead, which the Invitations view of the user management page does.

[MembershipSettings.SignUp](../api/dotnet/Serenity.Extensions/Serenity.Extensions/MembershipSettings/SignUp.md)
(`Membership:SignUp`) tells who can sign up with a password or an external login:
`Open` (anyone, the default), `InvitationOnly` (only the invited ones), or `Closed` (nobody). The sign-up page of
StartSharp, also for the external logins, and the sign-up link of its sign-in page follow it; the sign-up page of Serene
does not read it.

### Activating an Account

A user who signs up with a password gets an email with an activation link. The link opens the sign-in page, and signing in with the password
of the sign-up activates the account. The click alone doesn't, as anybody can sign up with the address of someone else, and would then have
an active account in that name, with a password they know.

The owner of the address who doesn't know the password uses *Forgot password* to choose a new one, and then opens the activation link again. A
link works once, for three hours, and does not activate a user that an administrator deactivated later.

Someone who missed the link signs up again with the same address. This replaces the name and password of the account and sends a new link. It
is only possible while the account was never activated and nobody else changed it or gave it a role; otherwise the address is in use.

### Signing Up with an External Account (StartSharp)

A user who signs up with an external account, e.g. Google, is linked to it at once when the email address of the sign-up is the
one that the provider verified. Otherwise the address may belong to someone else, so the user gets an activation email first,
and the external account is linked when both of these are proved in the same browser:

1. The activation link is opened, which activates the account.
2. The user signs in with the same external account, within 7 days (`PendingExternalLogin.CookieLifetime` of the template).

For the user this is only clicking the link and signing in. Some providers, like GitHub, don't tell whether the address is verified,
so their users always get the email. Someone who opens the link in one browser and signs in with another, or signs in too late,
can set a password with *Forgot password*, and then link the external account on the *My account* page.

## My Account (StartSharp)

The pages where the users manage how they sign in are collected on a **My account** page, which lists the links that the
features give through `IMyAccountLinkProvider`s. The page (`MyAccountPageBase`) and `AddMyAccount()` come from
Serenity.Pro.Extensions; `MyAccountLink` and `IMyAccountLinkProvider` are in Serenity.Extensions, so a feature can add its
links without depending on Pro. Serene has no My account page.

```cs
services.AddMyAccount(); // the password link; the page is a controller of the template
```

A [MyAccountLink](../api/dotnet/Serenity.Extensions/Serenity.Extensions/MyAccountLink.md) has a title, a description, an
icon, a URL and an optional state (e.g. whether two-factor authentication is on, or required and not set up). Without a URL it
only shows its texts, e.g. for a password that can't be changed here. StartSharp adds
the links of the two-factor authentication (`AddTwoFactorAuth()`) and of the external logins
(`AddExternalAuthentication()`). The page also has:

- **Preferences**, with the format of dates and numbers, and a button that opens the
  [notification settings](../startsharp/features/notifications.md#preferences). `~/Account/MyAccount#notifications` opens them directly.
- **Sessions**, with a button that opens the user's own recent activity.

## See Also

- [Authentication & Authorization](authorization.md) — users, permissions, elevation and impersonation
- [Web Security](security.md) — account rate limiting and data-protector tokens
- [Account Elevation](../startsharp/features/account-elevation.md) — the StartSharp elevation page
- [Two Factor Authentication](../startsharp/features/two-factor-auth.md)
- [Login As User](../startsharp/features/login-as-user.md)
