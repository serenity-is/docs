# Serenity.Extensions assembly

## Serenity.Abstractions namespace

| public type | description |
| --- | --- |
| interface [IElevationHandler](./Serenity.Abstractions/IElevationHandler.md) | Interface for account elevation. |

## Serenity.ComponentModel namespace

| public type | description |
| --- | --- |
| class [RowEditActionsColumnAttribute](./Serenity.ComponentModel/RowEditActionsColumnAttribute.md) | Marks a property as the row edit actions column in a grid editor. |

## Serenity.Data namespace

| public type | description |
| --- | --- |
| interface [IRolePermissionRow](./Serenity.Data/IRolePermissionRow.md) | Role permission row interface |
| interface [IUserPermissionRow](./Serenity.Data/IUserPermissionRow.md) | User permission row interface |
| interface [IUserRoleRow](./Serenity.Data/IUserRoleRow.md) | User role row interface |

## Serenity.Extensions namespace

| public type | description |
| --- | --- |
| class [AccountEvent](./Serenity.Extensions/AccountEvent.md) | Something that happened to an account, e.g. its password was changed, which [`IAccountEventPublisher`](./Serenity.Extensions/IAccountEventPublisher.md) tells the [`IAccountEventHandler`](./Serenity.Extensions/IAccountEventHandler.md)s of, e.g. one that emails the user. The publisher fills what the code that raises it leaves out: the user from [`UserId`](./Serenity.Extensions/AccountEvent/UserId.md), who did it, when, and from where. |
| class [AccountEventEmailHandler](./Serenity.Extensions/AccountEventEmailHandler.md) | Emails a user when the account changes, e.g. the password, so the user learns of a change that the user did not do. The email of a changed email address goes to the old address. See [`AccountEventEmailOptions`](./Serenity.Extensions/AccountEventEmailOptions.md) to turn it off, or leave some kinds out. |
| class [AccountEventEmailModel](./Serenity.Extensions/AccountEventEmailModel.md) | The model of the email that tells a user that the account changed, see [`AccountEventEmailHandler`](./Serenity.Extensions/AccountEventEmailHandler.md). |
| class [AccountEventEmailOptions](./Serenity.Extensions/AccountEventEmailOptions.md) | Options of [`AccountEventEmailHandler`](./Serenity.Extensions/AccountEventEmailHandler.md), which emails the users when their account changes, read from the "AccountEventEmails" section of the settings. |
| static class [AccountEventEmailTexts](./Serenity.Extensions/AccountEventEmailTexts.md) | The texts of the emails that tell the users their account changed, see [`AccountEventEmailHandler`](./Serenity.Extensions/AccountEventEmailHandler.md). The placeholders are {0} for the old value and {1} for the new one, or {0} for the two-factor method. |
| enum [AccountEventKind](./Serenity.Extensions/AccountEventKind.md) | What happened to an account, see [`AccountEvent`](./Serenity.Extensions/AccountEvent.md). |
| class [AccountEventPublisher](./Serenity.Extensions/AccountEventPublisher.md) | The default [`IAccountEventPublisher`](./Serenity.Extensions/IAccountEventPublisher.md), which fills the user of an event from its ID, who did it from the current user, and the time, IP address and user agent of the request, and tells the handlers one after another, in the request, so they can use its services, e.g. to render an email. An exception of a handler is logged. |
| abstract class [AccountPasswordActionsPageBase&lt;TUserRow&gt;](./Serenity.Extensions/AccountPasswordActionsPageBase-1.md) | Base class for account password action pages, such as change password, set password, forgot password, and reset password. |
| class [AccountRateLimitOptions](./Serenity.Extensions/AccountRateLimitOptions.md) | Options for the rate limiter registered by [`AddAccountRateLimiter`](./Serenity.Extensions.DependencyInjection/AccountRateLimiterServiceCollectionExtensions/AddAccountRateLimiter.md), which limits POST requests to account actions like login and forgot password per client IP address. |
| class [AccountRateLimitPathOptions](./Serenity.Extensions/AccountRateLimitPathOptions.md) | Per path overrides for [`Paths`](./Serenity.Extensions/AccountRateLimitOptions/Paths.md). Null values fall back to [`PermitLimit`](./Serenity.Extensions/AccountRateLimitOptions/PermitLimit.md) and [`WindowSeconds`](./Serenity.Extensions/AccountRateLimitOptions/WindowSeconds.md). |
| static class [AccountRateLimitTexts](./Serenity.Extensions/AccountRateLimitTexts.md) | Local text keys for account rate limiting. |
| class [AccountSession](./Serenity.Extensions/AccountSession.md) | A session of a user, from a sign-in to its end, which the sign-in cookie refers to by [`SessionId`](./Serenity.Extensions/AccountSession/SessionId.md), see [`IAccountSessionStore`](./Serenity.Extensions/IAccountSessionStore.md). The times are in UTC. |
| static class [AccountSessionClaimTypes](./Serenity.Extensions/AccountSessionClaimTypes.md) | The claims of the sessions of the users, see `AddAccountSessions`. |
| enum [AccountSessionConcurrency](./Serenity.Extensions/AccountSessionConcurrency.md) | Whether a user can have more than one session at a time, see [`Concurrent`](./Serenity.Extensions/AccountSessionOptions/Concurrent.md). |
| class [AccountSessionCookieSetup](./Serenity.Extensions/AccountSessionCookieSetup.md) | Calls the [`AccountSessionCookieValidator`](./Serenity.Extensions/AccountSessionCookieValidator.md) from the events of the default cookie scheme, after the handlers that the application set, if any, so the sessions work without a change in the code that signs the users in. An application that gives its events as a type (`EventsType`) calls the validator from them instead. |
| class [AccountSessionCookieValidator](./Serenity.Extensions/AccountSessionCookieValidator.md) | Ties the sign-in cookies to the sessions of the users ([`IAccountSessionStore`](./Serenity.Extensions/IAccountSessionStore.md)): a sign-in starts a session, whose ID the cookie has as a claim; the session is checked at most every [`ValidationMinutes`](./Serenity.Extensions/AccountSessionOptions/ValidationMinutes.md), and a cookie of a session that ended, or of a user who is no longer active, is signed out; a sign-out ends the session. A cookie of before the sessions gets one when it is checked. [`AccountSessionCookieSetup`](./Serenity.Extensions/AccountSessionCookieSetup.md) calls it from the events of the cookie scheme. |
| enum [AccountSessionEndReason](./Serenity.Extensions/AccountSessionEndReason.md) | Why a session of a user ended, see [`EndReason`](./Serenity.Extensions/AccountSession/EndReason.md). |
| class [AccountSessionEventHandler](./Serenity.Extensions/AccountSessionEventHandler.md) | Ends the sessions of a user when the account changes for security: the other sessions when the user changes the password, and all of them when an administrator sets it or a reset link does, or an administrator resets the two-factor authentication. A deactivated user is signed out by [`AccountSessionCookieValidator`](./Serenity.Extensions/AccountSessionCookieValidator.md). |
| class [AccountSessionManager](./Serenity.Extensions/AccountSessionManager.md) | The default [`IAccountSessionManager`](./Serenity.Extensions/IAccountSessionManager.md). |
| class [AccountSessionOptions](./Serenity.Extensions/AccountSessionOptions.md) | Options of the sessions of the users, see `AddAccountSessions`. |
| class [AccountSetupFilter](./Serenity.Extensions/AccountSetupFilter.md) | Keeps a signed in user who must still set up the account, e.g. change a password that an administrator set, from the application until it is done, by the first [`IAccountSetupRequirement`](./Serenity.Extensions/IAccountSetupRequirement.md) that the user must do: a page redirects to the page that does it, and a service fails with the [`SetupRequiredCode`](./Serenity.Extensions/AccountSetupFilter/SetupRequiredCode.md) error code, whose arguments are the path of that page, which a page handles by going there. The actions with [`AllowDuringAccountSetupAttribute`](./Serenity.Extensions/AllowDuringAccountSetupAttribute.md) are allowed. It is checked on each request, so a requirement takes effect at once, and ends when it is done. |
| class [AccountSetupMvcOptionsSetup](./Serenity.Extensions/AccountSetupMvcOptionsSetup.md) | Adds [`AccountSetupFilter`](./Serenity.Extensions/AccountSetupFilter.md) to the global filters of MVC, once. |
| class [AccountSetupPasswordGrantPolicy](./Serenity.Extensions/AccountSetupPasswordGrantPolicy.md) | Refuses a token with the password, e.g. the password grant of a token endpoint, to a user who must set something up before using the application, e.g. change a password that an administrator set (see [`IAccountSetupRequirement`](./Serenity.Extensions/IAccountSetupRequirement.md)), as a token is used without the pages, so [`AccountSetupFilter`](./Serenity.Extensions/AccountSetupFilter.md) can't keep the user to the page that does it. The user signs in with the browser once and does it. |
| static class [AccountSetupTexts](./Serenity.Extensions/AccountSetupTexts.md) | The texts of what a user must do before using the application, see [`IAccountSetupRequirement`](./Serenity.Extensions/IAccountSetupRequirement.md). |
| class [AllowDuringAccountSetupAttribute](./Serenity.Extensions/AllowDuringAccountSetupAttribute.md) | Marks a controller or an action that a user who must still set up the account (see [`IAccountSetupRequirement`](./Serenity.Extensions/IAccountSetupRequirement.md)) can use before it is done, e.g. the pages and services that change the password or set up two-factor authentication, the confirmation of the password, and signing out. [`AccountSetupFilter`](./Serenity.Extensions/AccountSetupFilter.md) refuses the other ones until then. |
| abstract class [BasePermissionKeyLister](./Serenity.Extensions/BasePermissionKeyLister.md) | Base class for permission key listers that enumerate permission keys from a type source, including nested, assembly, and type-level permissions. |
| abstract class [BasePermissionService&lt;TUserPermissionRow,TUserRoleRow&gt;](./Serenity.Extensions/BasePermissionService-2.md) | Base permission service that provides common functionality for permission services. |
| abstract class [BasePermissionService](./Serenity.Extensions/BasePermissionService.md) | Base permission service that provides common functionality for permission services. |
| abstract class [BaseRoleListService&lt;TRow&gt;](./Serenity.Extensions/BaseRoleListService-1.md) | Base role list service that lists the roles from their rows. The name of a role is the name field of the row, and its key is read from it when it has [`IRoleKeyRow`](./Serenity.Extensions/IRoleKeyRow.md). |
| abstract class [BaseRolePermissionService&lt;TRolePermissionRow&gt;](./Serenity.Extensions/BaseRolePermissionService-1.md) | Base permission service that provides common functionality for permission services. |
| class [BaseTranslationOptions](./Serenity.Extensions/BaseTranslationOptions.md) | Options for the translation feature. |
| abstract class [BaseUserListService&lt;TRow&gt;](./Serenity.Extensions/BaseUserListService-1.md) | Base user list service that lists the users from their rows. The username is the name field of the row, and the display name, email and active state are read from it when it has IDisplayNameRow, IEmailRow and IIsActiveRow. Only these fields are selected, so nothing like the password hash is loaded. |
| abstract class [BaseUserRetrieveService&lt;TRow&gt;](./Serenity.Extensions/BaseUserRetrieveService-1.md) | Base user retrieve service that provides common functionality for user retrieve services. |
| abstract class [BaseUserRetrieveService](./Serenity.Extensions/BaseUserRetrieveService.md) | Base user retrieve service that provides common functionality for user retrieve services. |
| class [BasicEmailMessageRenderer](./Serenity.Extensions/BasicEmailMessageRenderer.md) | Renders an email that code builds as simple HTML, without the layout of the emails, for when there is no [`IEmailMessageRenderer`](./Serenity.Extensions/IEmailMessageRenderer.md), e.g. outside a web application, or in a test. |
| static class [BasicProgressDialogTexts](./Serenity.Extensions/BasicProgressDialogTexts.md) | Local text keys for the basic progress dialog. |
| static class [BulkServiceActionTexts](./Serenity.Extensions/BulkServiceActionTexts.md) | Local text keys for bulk service actions. |
| static class [ChangePasswordFormTexts](./Serenity.Extensions/ChangePasswordFormTexts.md) | Local text keys for the change password form. |
| class [ChangePasswordRequest](./Serenity.Extensions/ChangePasswordRequest.md) | The request model for a change password service. |
| static class [ChangePasswordValidationTexts](./Serenity.Extensions/ChangePasswordValidationTexts.md) | Local text keys for change password validation. |
| class [ClamAVSettings](./Serenity.Extensions/ClamAVSettings.md) | Settings for ClamAV |
| class [ClamAVUploadScanner](./Serenity.Extensions/ClamAVUploadScanner.md) | Implementation of IUploadAVScanner which connects to ClamAV service |
| class [ConfigureForwardedHeadersOptions](./Serenity.Extensions/ConfigureForwardedHeadersOptions.md) | Applies [`ForwardedHeadersSettings`](./Serenity.Extensions/ForwardedHeadersSettings.md) to ForwardedHeadersOptions. |
| class [DefaultDBAttribute](./Serenity.Extensions/DefaultDBAttribute.md) | Marks a migration to run on the default database. |
| class [DefaultElevationHandler](./Serenity.Extensions/DefaultElevationHandler.md) | Default implementation of [`IElevationHandler`](./Serenity.Abstractions/IElevationHandler.md) |
| class [DeleteRowActionFormatterAttribute](./Serenity.Extensions/DeleteRowActionFormatterAttribute.md) | An attribute that sets the formatter type to `Serenity.Extensions.DeleteRowActionFormatter` and its options. |
| static class [DialogUtilsTexts](./Serenity.Extensions/DialogUtilsTexts.md) | Local text keys for dialog utilities. |
| record [EmailAssociation](./Serenity.Extensions/EmailAssociation.md) | A record a message is about, e.g. the order of an invoice email, which the email queue keeps so that the emails of the record can be listed, e.g. on a tab of its dialog. |
| class [EmailButtonModel](./Serenity.Extensions/EmailButtonModel.md) | A button of an email, see the `_EmailButton` view, e.g. the link that resets the password. |
| enum [EmailDeliveryMode](./Serenity.Extensions/EmailDeliveryMode.md) | How a message with several recipients is sent. |
| static class [EmailLayoutTexts](./Serenity.Extensions/EmailLayoutTexts.md) | The texts of the layout of the emails, see `~/Areas/Serenity.Extensions/Shared/_EmailLayout.cshtml`. |
| class [EmailMessageModel](./Serenity.Extensions/EmailMessageModel.md) | An email that code builds, e.g. an invitation or a two-factor code, which the `EmailMessage` view shows in the layout of the emails, see [`IEmailMessageRenderer`](./Serenity.Extensions/IEmailMessageRenderer.md). The texts are plain, and encoded when they are shown. |
| class [EmailPersonalizer](./Serenity.Extensions/EmailPersonalizer.md) | Makes the messages that are sent for a message with [`EmailSendOptions`](./Serenity.Extensions/EmailSendOptions.md): one with the recipients of the options, or one for each recipient, filled with its values when the message is personalized. The templates of the message are parsed once, so a bulletin to many recipients is parsed only once. |
| static class [EmailPurposes](./Serenity.Extensions/EmailPurposes.md) | What the emails the framework sends are for, for [`Purpose`](./Serenity.Extensions/EmailSendOptions/Purpose.md). These stay the same when the templates the emails are rendered from change. |
| record [EmailRecipient](./Serenity.Extensions/EmailRecipient.md) | A recipient of a message, with what is known about it besides its address: the user it is, which the email queue keeps to list the emails of a user, and the values the placeholders of a personalized message are filled with, e.g. `Dear {{ DisplayName }}` or `{{ Branch }}`. |
| enum [EmailRecipientKind](./Serenity.Extensions/EmailRecipientKind.md) | The header a recipient of a message is in. |
| class [EmailSender](./Serenity.Extensions/EmailSender.md) | Default implementation of [`IEmailSender`](./Serenity.Extensions/IEmailSender.md) that sends emails via SMTP, a pickup folder, or an email queue. |
| static class [EmailSenderExtensions](./Serenity.Extensions/EmailSenderExtensions.md) | Extension methods for [`IEmailSender`](./Serenity.Extensions/IEmailSender.md). |
| class [EmailSendOptions](./Serenity.Extensions/EmailSendOptions.md) | What is known about a message besides itself, for [`Send`](./Serenity.Extensions/IEmailSender/Send.md) and [`Enqueue`](./Serenity.Extensions/IEmailQueue/Enqueue.md): how it is sent to several recipients, who they are, what it is about, and how the email queue shows it. |
| class [EmailTemplateException](./Serenity.Extensions/EmailTemplateException.md) | The exception thrown for a template of an email that has errors, or that fails when it is rendered. |
| enum [EmailTemplateFormat](./Serenity.Extensions/EmailTemplateFormat.md) | The format of the text an email template renders, which decides whether the values are HTML encoded. |
| class [EnumSelectFormatterAttribute](./Serenity.Extensions/EnumSelectFormatterAttribute.md) | An attribute that sets the formatter type to `Serenity.Extensions.EnumSelectFormatter` and its options. |
| class [EnvironmentSettings](./Serenity.Extensions/EnvironmentSettings.md) | Settings related to the environment the application runs in, such as the externally and internally accessible URLs of the web site. |
| class [ExcelImportRequest](./Serenity.Extensions/ExcelImportRequest.md) | The request model for an Excel import service. |
| class [ExcelImportResponse](./Serenity.Extensions/ExcelImportResponse.md) | The response model for an Excel import service. |
| static class [ExtensionsTexts](./Serenity.Extensions/ExtensionsTexts.md) |  |
| class [ExtensionsTypeSource](./Serenity.Extensions/ExtensionsTypeSource.md) | Base type source for apps using Serenity.Extensions assembly and its reference chain |
| class [ExternalElevationProvider](./Serenity.Extensions/ExternalElevationProvider.md) | An external login provider that a user can confirm a sensitive action with, instead of the password, see [`IExternalElevationProviders`](./Serenity.Extensions/IExternalElevationProviders.md). |
| static class [ForgotPasswordFormTexts](./Serenity.Extensions/ForgotPasswordFormTexts.md) | Local text keys for the forgot password form. |
| class [ForgotPasswordRequest](./Serenity.Extensions/ForgotPasswordRequest.md) | The request model for a forgot password service. |
| class [ForwardedHeadersSettings](./Serenity.Extensions/ForwardedHeadersSettings.md) | Settings for the ASP.NET Core forwarded headers middleware (`app.UseForwardedHeaders()`), applied to ForwardedHeadersOptions by [`AddForwardedHeadersSettings`](./Serenity.Extensions.DependencyInjection/ForwardedHeadersServiceCollectionExtensions/AddForwardedHeadersSettings.md). |
| static class [GetNextNumberHelper](./Serenity.Extensions/GetNextNumberHelper.md) | Helper for generating the next number in a sequence with a prefix. |
| class [GetNextNumberRequest](./Serenity.Extensions/GetNextNumberRequest.md) | The request model for a get next number service. |
| class [GetNextNumberResponse](./Serenity.Extensions/GetNextNumberResponse.md) | The response model for a get next number service. |
| static class [HostMigrationExtensions](./Serenity.Extensions/HostMigrationExtensions.md) | Helper methods for app host migration commands, e.g. "migrate" to run database migrations before starting the app. |
| interface [IAccountEventHandler](./Serenity.Extensions/IAccountEventHandler.md) | Handles the events of the accounts, e.g. emails the user that the password was changed, see [`IAccountEventPublisher`](./Serenity.Extensions/IAccountEventPublisher.md). Register one with `services.AddSingleton<IAccountEventHandler, MyHandler>()`, as there can be many. An exception that it throws is logged, and does not undo the change. |
| interface [IAccountEventPublisher](./Serenity.Extensions/IAccountEventPublisher.md) | Tells the [`IAccountEventHandler`](./Serenity.Extensions/IAccountEventHandler.md)s of something that happened to an account, e.g. the password was changed. |
| interface [IAccountSessionManager](./Serenity.Extensions/IAccountSessionManager.md) | Lists and ends the sessions of the users, see [`IAccountSessionStore`](./Serenity.Extensions/IAccountSessionStore.md). Ending sessions tells the account event handlers (SessionsRevoked), and, but for a new sign-in that replaces the others, revokes the other tokens of the user too ([`IAccountTokenRevoker`](./Serenity.Extensions/IAccountTokenRevoker.md)). |
| interface [IAccountSessionStore](./Serenity.Extensions/IAccountSessionStore.md) | Stores the sessions of the users, see [`AccountSession`](./Serenity.Extensions/AccountSession.md) and `AddAccountSessions`. The times are in UTC. |
| interface [IAccountSetupRequirement](./Serenity.Extensions/IAccountSetupRequirement.md) | Something that a signed in user must do before using the application, e.g. change a password that an administrator set, or set up two-factor authentication. [`AccountSetupFilter`](./Serenity.Extensions/AccountSetupFilter.md) keeps the user to the page that does it, until it is done. Register one with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IAccountSetupRequirement, MyRequirement>())`. |
| interface [IAccountTokenRevoker](./Serenity.Extensions/IAccountTokenRevoker.md) | Revokes the tokens of a user that are not sign-in cookies, e.g. the refresh tokens of an OpenID server, when the sessions of the user are ended for security, e.g. after a password change, see [`IAccountSessionManager`](./Serenity.Extensions/IAccountSessionManager.md). |
| interface [IDataMigrations](./Serenity.Extensions/IDataMigrations.md) | Applies the migrations of the application. Implemented by the project template (`AppServices.DataMigrations`) and resolved by [`RunMigrationsIf`](./Serenity.Extensions/HostMigrationExtensions/RunMigrationsIf.md) for the `migrate` command, and by `Startup` on every normal start. |
| interface [IEmailMessageRenderer](./Serenity.Extensions/IEmailMessageRenderer.md) | Renders the HTML of an email that code builds, e.g. an invitation or a two-factor code, in the layout of the emails. `AddEmailSender` registers [`RazorEmailMessageRenderer`](./Serenity.Extensions/RazorEmailMessageRenderer.md). |
| interface [IEmailQueue](./Serenity.Extensions/IEmailQueue.md) | Abstraction for an email queue that stores messages to be sent later. |
| interface [IEmailSender](./Serenity.Extensions/IEmailSender.md) | Abstraction for sending email messages. |
| interface [IEmailTemplate](./Serenity.Extensions/IEmailTemplate.md) | A parsed email template, which is rendered once for each recipient. |
| interface [IEmailTemplateRenderer](./Serenity.Extensions/IEmailTemplateRenderer.md) | Parses the templates of personalized emails, see [`Personalize`](./Serenity.Extensions/EmailSendOptions/Personalize.md). |
| interface [IExternalElevationProviders](./Serenity.Extensions/IExternalElevationProviders.md) | Gives the external login providers that a user can confirm a sensitive action with, instead of the password (see [`IElevationHandler`](./Serenity.Abstractions/IElevationHandler.md)): the ones linked to the account that can prove a new sign-in, e.g. Google. The external login feature registers one, e.g. `AddExternalLoginElevation` of Pro. |
| interface [IHasPasswordChangeRequired](./Serenity.Extensions/IHasPasswordChangeRequired.md) | A user definition that tells whether the user must change the password at the next sign-in, e.g. after an administrator set it, see [`PasswordChangeRequirement`](./Serenity.Extensions/PasswordChangeRequirement.md). |
| interface [IImpersonationManager](./Serenity.Extensions/IImpersonationManager.md) | Decides whether a user can impersonate another one, from its options, the checks that always apply, and the [`IImpersonationPolicy`](./Serenity.Extensions/IImpersonationPolicy.md)s. Pro registers one with `AddImpersonation`. |
| interface [IImpersonationPolicy](./Serenity.Extensions/IImpersonationPolicy.md) | Decides whether a user can impersonate another one, see [`IImpersonationManager`](./Serenity.Extensions/IImpersonationManager.md): a denial of any policy wins, else at least one must allow it, so nobody can impersonate unless a policy says so. The default one of Pro (`DefaultImpersonationPolicy`) allows the holders of a permission, and denies the super admins as targets; an application adds its own, e.g. one that lets a teacher impersonate the own students, with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IImpersonationPolicy, MyPolicy>())`. |
| interface [IInvitationManager](./Serenity.Extensions/IInvitationManager.md) | Sends the invitations to sign up, and accepts them, see [`Invitation`](./Serenity.Extensions/Invitation.md). Who can invite whom, with which roles, is decided by the [`IInvitationPolicy`](./Serenity.Extensions/IInvitationPolicy.md)s. The application creates the user when an invitation is accepted, on its sign-up page, and gives the user the roles of [`Accept`](./Serenity.Extensions/IInvitationManager/Accept.md). Pro registers one with `AddInvitations`. |
| interface [IInvitationPolicy](./Serenity.Extensions/IInvitationPolicy.md) | Decides whether a user can invite someone, with the roles of the invitation, see [`IInvitationManager`](./Serenity.Extensions/IInvitationManager.md): a denial of any policy wins, else at least one must allow it, so nobody can invite unless a policy says so. The default one of Pro (`DefaultInvitationPolicy`) allows the holders of a permission to invite with the roles whose permissions they could grant; an application adds its own, e.g. one that lets a teacher invite students into the students role, with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IInvitationPolicy, MyPolicy>())`. The policies are asked again for each role when the invitation is accepted, as the inviter, and the roles that the inviter can no longer give are left out. |
| enum [ImpersonationDecision](./Serenity.Extensions/ImpersonationDecision.md) | What an [`IImpersonationPolicy`](./Serenity.Extensions/IImpersonationPolicy.md) says about a user impersonating another one. |
| static class [ImpersonationExtensions](./Serenity.Extensions/ImpersonationExtensions.md) | Tells whether a user is impersonated, and by whom. |
| static class [ImpersonationTexts](./Serenity.Extensions/ImpersonationTexts.md) | The text of an action that is not available while the user is impersonated, see [`ValidateNotImpersonating`](./Serenity.Extensions/ImpersonationExtensions/ValidateNotImpersonating.md). |
| interface [IMyAccountLinkProvider](./Serenity.Extensions/IMyAccountLinkProvider.md) | Gives the links of the my account page for what a feature lets the users manage, e.g. the password, the two-factor authentication, or the external logins. Register one with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IMyAccountLinkProvider, MyProvider>())`. |
| interface [INormalizedEmailRow](./Serenity.Extensions/INormalizedEmailRow.md) | Implemented by user rows that store the value calculated by [`NormalizeEmail`](./Serenity.Extensions/BaseUserRetrieveService/NormalizeEmail.md) in a separate field. Users are looked up by that field when they request a password reset, instead of comparing the email by the collation of its column. |
| interface [INormalizedUsernameRow](./Serenity.Extensions/INormalizedUsernameRow.md) | Implemented by user rows that store the value calculated by [`NormalizeUsername`](./Serenity.Extensions/BaseUserRetrieveService/NormalizeUsername.md) in a separate field. [`BaseUserRetrieveService`](./Serenity.Extensions/BaseUserRetrieveService-1.md) looks these users up by that field, instead of comparing the username by the collation of its column. |
| class [Invitation](./Serenity.Extensions/Invitation.md) | An invitation to sign up, see [`IInvitationManager`](./Serenity.Extensions/IInvitationManager.md). The link of the invitation has a token, which is stored only hashed, so the invitations can't be accepted from the stored ones. |
| class [InvitationAcceptance](./Serenity.Extensions/InvitationAcceptance.md) | The result of accepting an invitation, see [`Accept`](./Serenity.Extensions/IInvitationManager/Accept.md): the roles that the application gives the new user, and the ones that were left out, as the inviter can no longer give them. |
| enum [InvitationDecision](./Serenity.Extensions/InvitationDecision.md) | What an [`IInvitationPolicy`](./Serenity.Extensions/IInvitationPolicy.md) decides about an invitation. |
| class [InvitationDraft](./Serenity.Extensions/InvitationDraft.md) | An invitation that someone would send, which the [`IInvitationPolicy`](./Serenity.Extensions/IInvitationPolicy.md)s decide about: who is invited, and the roles the user will have when the invitation is accepted. |
| enum [InvitationStatus](./Serenity.Extensions/InvitationStatus.md) | The state of an [`Invitation`](./Serenity.Extensions/Invitation.md). |
| interface [IPasswordChangeRequiredRow](./Serenity.Extensions/IPasswordChangeRequiredRow.md) | A user row with a field that tells whether the user must change the password at the next sign-in, which the password pages clear when the user changes or resets the password, see [`AccountPasswordActionsPageBase`](./Serenity.Extensions/AccountPasswordActionsPageBase-1.md). |
| interface [IPasswordGrantPolicy](./Serenity.Extensions/IPasswordGrantPolicy.md) | Refuses a sign-in with the password that can't ask the user anything more, e.g. the password grant of a token endpoint, which can't ask for a two-factor code or send the user to a page that sets something up. The [`IPasswordSignInPolicy`](./Serenity.Extensions/IPasswordSignInPolicy.md)s are asked first, see [`GetPasswordGrantDenial`](./Serenity.Extensions/PasswordGrantPolicyExtensions/GetPasswordGrantDenial.md). Register one with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IPasswordGrantPolicy, MyPolicy>())`. |
| interface [IPasswordSignInPolicy](./Serenity.Extensions/IPasswordSignInPolicy.md) | Decides whether a user can sign in with the password of the application, which the sign-in pages and services ask after the password is checked, e.g. one that refuses the users who are linked to an external provider, as the password would get around the sign-in of the provider. See [`GetPasswordSignInDenial`](./Serenity.Extensions/PasswordSignInPolicyExtensions/GetPasswordSignInDenial.md). |
| interface [IPermissionGrantValidator](./Serenity.Extensions/IPermissionGrantValidator.md) | Checks whether the current user can grant or revoke permissions, by the [`PermissionGrantOptions`](./Serenity.Extensions/PermissionGrantOptions.md), and can change the account of a user, which only someone who could have granted all the permissions of the user can, so an administrator can't take over the account of someone with more rights, e.g. by setting its password. |
| interface [IRoleGrantedPermissionsProvider](./Serenity.Extensions/IRoleGrantedPermissionsProvider.md) | Gives the permissions that roles grant, so that the ones who give a role can be checked to be able to grant them all, e.g. by [`IInvitationPolicy`](./Serenity.Extensions/IInvitationPolicy.md)s for the roles of an invitation. The application implements it with its own tables. |
| interface [IRoleKeyRow](./Serenity.Extensions/IRoleKeyRow.md) | Implemented by role rows that have a key besides their name, which does not change when the role is renamed. [`BaseRoleListService`](./Serenity.Extensions/BaseRoleListService-1.md) lists it as the key of the role. |
| interface [ITranslateTextHandler](./Serenity.Extensions/ITranslateTextHandler.md) | Interface for handlers that translate texts. |
| interface [ITwoFactorStatus](./Serenity.Extensions/ITwoFactorStatus.md) | Tells whether a user has two-factor authentication, for the features that don't depend on its implementation, e.g. a sign-in policy that lets a user with it sign in with the password. |
| interface [IUserGrantedPermissionsProvider](./Serenity.Extensions/IUserGrantedPermissionsProvider.md) | Gives the permissions that a user is granted, from the roles and the user's own grants, without the revoked ones, so that [`IPermissionGrantValidator`](./Serenity.Extensions/IPermissionGrantValidator.md) can tell whether the current user could have granted them all before changing the account of the user, e.g. its password. The application implements it with its own tables. |
| abstract class [MembershipPageBase&lt;TUserRow&gt;](./Serenity.Extensions/MembershipPageBase-1.md) | Base class for membership pages that provides common helpers for password hashing, salt generation, and user lookup. |
| class [MembershipSettings](./Serenity.Extensions/MembershipSettings.md) | Settings for membership. |
| abstract class [MigrationAttributeBase](./Serenity.Extensions/MigrationAttributeBase.md) | Base attribute for migration attributes that validates the migration version format. |
| class [MigrationKeyAttribute](./Serenity.Extensions/MigrationKeyAttribute.md) | Marks a migration with a version key. |
| static class [MigrationTagUtils](./Serenity.Extensions/MigrationTagUtils.md) | Tag matching utilities for migrations that use dimensioned tags, e.g. `db:Default` for the database a migration targets, or `env:Staging` for the environments it may run in. |
| static class [MigrationUtils](./Serenity.Extensions/MigrationUtils.md) | Helper methods for FluentMigrator migrations, including table creation with identity keys and database type detection. |
| class [MyAccountLink](./Serenity.Extensions/MyAccountLink.md) | A link of the my account page, to a page where the user manages something of the account, e.g. the password or the two-factor authentication, which an [`IMyAccountLinkProvider`](./Serenity.Extensions/IMyAccountLinkProvider.md) gives. |
| enum [MyAccountLinkState](./Serenity.Extensions/MyAccountLinkState.md) | The state of what a link of the my account page is for, which its badge shows, see [`State`](./Serenity.Extensions/MyAccountLink/State.md). |
| static class [MyAccountTexts](./Serenity.Extensions/MyAccountTexts.md) | The texts of the links of the my account page that the extensions give, see [`PasswordMyAccountLinkProvider`](./Serenity.Extensions/PasswordMyAccountLinkProvider.md). |
| class [NotDuringImpersonationAttribute](./Serenity.Extensions/NotDuringImpersonationAttribute.md) | Marks the actions, or the controllers, that are not available while the user is impersonated, e.g. the ones on the security of the account, like the password or the two-factor authentication, which the filter of Pro's `AddImpersonation` refuses. |
| class [PasswordChangeRequirement](./Serenity.Extensions/PasswordChangeRequirement.md) | Requires a user to change the password, e.g. one that an administrator set, before using the application, when the user definition says so (see [`IHasPasswordChangeRequired`](./Serenity.Extensions/IHasPasswordChangeRequired.md)) and the user signed in with the password. |
| static class [PasswordGrantPolicyExtensions](./Serenity.Extensions/PasswordGrantPolicyExtensions.md) | Asks the [`IPasswordSignInPolicy`](./Serenity.Extensions/IPasswordSignInPolicy.md)s and the [`IPasswordGrantPolicy`](./Serenity.Extensions/IPasswordGrantPolicy.md)s whether a user can get a token with the password, e.g. the password grant of a token endpoint. |
| class [PasswordMyAccountLinkProvider](./Serenity.Extensions/PasswordMyAccountLinkProvider.md) | The link of the my account page to the page that changes the password, or sets one for a user who has none, e.g. one who signs in with an external provider, see IHasPassword. |
| static class [PasswordSignInPolicyExtensions](./Serenity.Extensions/PasswordSignInPolicyExtensions.md) | Asks the [`IPasswordSignInPolicy`](./Serenity.Extensions/IPasswordSignInPolicy.md)s whether a user can sign in with the password. |
| class [PasswordStrengthRules](./Serenity.Extensions/PasswordStrengthRules.md) | The password strength rules. |
| class [PasswordStrengthRulesDataScript](./Serenity.Extensions/PasswordStrengthRulesDataScript.md) | This declares a dynamic script with key 'PasswordStrengthRules' that will be available from client side. |
| static class [PasswordStrengthValidationTexts](./Serenity.Extensions/PasswordStrengthValidationTexts.md) | Local text keys for password strength validation. |
| class [PasswordStrengthValidator](./Serenity.Extensions/PasswordStrengthValidator.md) | Validates passwords against the configured password strength rules. |
| static class [PermissionGrantDefaults](./Serenity.Extensions/PermissionGrantDefaults.md) | Collects the tiers that the permission keys declare with [`PermissionGrantTierAttribute`](./Serenity.Extensions/PermissionGrantTierAttribute.md), in the NestedPermissionKeysAttribute classes and the classes nested in them. |
| enum [PermissionGrantDenial](./Serenity.Extensions/PermissionGrantDenial.md) | Why the current user can't grant a permission, or change the account of a user, see [`IPermissionGrantValidator`](./Serenity.Extensions/IPermissionGrantValidator.md). |
| class [PermissionGrantListRequest](./Serenity.Extensions/PermissionGrantListRequest.md) | The request of the permissions that the current user can't grant or revoke. |
| class [PermissionGrantListResponse](./Serenity.Extensions/PermissionGrantListResponse.md) | The permissions that the current user can't grant or revoke, so a page can show them as read-only. |
| class [PermissionGrantOptions](./Serenity.Extensions/PermissionGrantOptions.md) | Who can grant or revoke which permissions, read from the "PermissionGrants" section of the settings, as a list of permission key patterns (see [`PermissionPattern`](./Serenity.Extensions/PermissionPattern.md)) for each [`PermissionGrantTier`](./Serenity.Extensions/PermissionGrantTier.md), separated by commas, semicolons or white space (see [`SettingsList`](./Serenity.Extensions/SettingsList.md)), e.g. |
| static class [PermissionGrantTexts](./Serenity.Extensions/PermissionGrantTexts.md) | The messages of [`PermissionGrantValidator`](./Serenity.Extensions/PermissionGrantValidator.md). |
| enum [PermissionGrantTier](./Serenity.Extensions/PermissionGrantTier.md) | Who can grant or revoke a permission, from the least to the most restrictive, see [`PermissionGrantOptions`](./Serenity.Extensions/PermissionGrantOptions.md). |
| class [PermissionGrantTierAttribute](./Serenity.Extensions/PermissionGrantTierAttribute.md) | Declares who can grant or revoke a permission by default, on the constant of its key in a NestedPermissionKeysAttribute class, so a feature brings the tier of its permissions with it instead of each application listing them in the "PermissionGrants" settings, e.g. |
| class [PermissionGrantValidator](./Serenity.Extensions/PermissionGrantValidator.md) | The default [`IPermissionGrantValidator`](./Serenity.Extensions/IPermissionGrantValidator.md): a permission can be granted by the tier of the [`PermissionGrantOptions`](./Serenity.Extensions/PermissionGrantOptions.md) that it and each permission it implies have; a super admin can grant anything. The account of a user can be changed by the user, by a super admin, or by someone who could grant all the permissions that [`IUserGrantedPermissionsProvider`](./Serenity.Extensions/IUserGrantedPermissionsProvider.md) gives for the user, but not by anyone else for a super admin. Only the permissions that the IPermissionKeyLister lists can be added, when there is one. |
| static class [PermissionPattern](./Serenity.Extensions/PermissionPattern.md) | Matches a permission key against a pattern, where "*" stands for any text, e.g. "Northwind:*" or "*:Delete", ignoring case. |
| class [PermissionServiceOptions](./Serenity.Extensions/PermissionServiceOptions.md) | Options of the permission service of the application, see [`BasePermissionService`](./Serenity.Extensions/BasePermissionService.md), read from the "PermissionService" section of the settings. |
| class [RazorEmailMessageRenderer](./Serenity.Extensions/RazorEmailMessageRenderer.md) | Renders an email that code builds with the `EmailMessage` view, in the layout of the emails (`~/Areas/Serenity.Extensions/Shared/_EmailLayout.cshtml`), which an application can replace with views of the same paths in its own project. |
| static class [RegexWithDefault](./Serenity.Extensions/RegexWithDefault.md) | Combines a regular expression that adds to a default one, so that configuring a pattern can't lose what the default covers by accident, like sensitive tables. Leaving out the default takes setting an option for that. |
| class [ReportTree](./Serenity.Extensions/ReportTree.md) | A tree of report categories and reports. |
| class [ResetPasswordEmailModel](./Serenity.Extensions/ResetPasswordEmailModel.md) | The model for the reset password email. |
| static class [ResetPasswordEmailTexts](./Serenity.Extensions/ResetPasswordEmailTexts.md) | The texts of the email with the link that resets the password, see the `ResetPasswordEmail` view. Its subject is [`EmailSubject`](./Serenity.Extensions/ResetPasswordFormTexts/EmailSubject.md). |
| static class [ResetPasswordFormTexts](./Serenity.Extensions/ResetPasswordFormTexts.md) | Local text keys for the reset password form. |
| class [ResetPasswordOptions](./Serenity.Extensions/ResetPasswordOptions.md) | A class that mirrors the `ResetPasswordOptions` script type. |
| class [ResetPasswordRequest](./Serenity.Extensions/ResetPasswordRequest.md) | The request model for a reset password service. |
| class [ResetPasswordResponse](./Serenity.Extensions/ResetPasswordResponse.md) | The response model for a reset password service. |
| class [SampleDataAttribute](./Serenity.Extensions/SampleDataAttribute.md) | Marks a migration that adds sample data, so it only runs when the migration runner requests either all the sample data via [`AllTag`](./Serenity.Extensions/SampleDataAttribute/AllTag.md), or the sample data of a module via [`GetTag`](./Serenity.Extensions/SampleDataAttribute/GetTag.md), e.g. `sample:Dashboards`. |
| class [ScribanEmailTemplateRenderer](./Serenity.Extensions/ScribanEmailTemplateRenderer.md) | The default [`IEmailTemplateRenderer`](./Serenity.Extensions/IEmailTemplateRenderer.md), which reads the templates with Scriban, e.g. `Dear {{ DisplayName }},` or `{{ if Branch == "North" }}...{{ end }}`. |
| class [SendResetPasswordResponse](./Serenity.Extensions/SendResetPasswordResponse.md) | The response model for a send reset password service. |
| static class [SetPasswordFormTexts](./Serenity.Extensions/SetPasswordFormTexts.md) | Local text keys for the set password form. |
| static class [SettingsList](./Serenity.Extensions/SettingsList.md) | Splits a list that a setting holds as a single text, e.g. "admin, ops", separated by commas, semicolons or white space. A text, unlike an array, replaces the value of a setting as a whole in every settings file and environment variable, where the items of an array would be merged by their index. |
| static class [SignInEventExtensions](./Serenity.Extensions/SignInEventExtensions.md) | Publishes the sign-in events of the accounts, see [`IAccountEventPublisher`](./Serenity.Extensions/IAccountEventPublisher.md), when the application registers one. A username that no user has is not stored, as it may be a password typed in the wrong box. |
| static class [SignInFailureReasons](./Serenity.Extensions/SignInFailureReasons.md) | Why a sign-in failed, the [`Reason`](./Serenity.Extensions/AccountEvent/Reason.md) of SignInFailed. |
| enum [SignUpMode](./Serenity.Extensions/SignUpMode.md) | Who can sign up, see [`SignUp`](./Serenity.Extensions/MembershipSettings/SignUp.md). |
| class [SingleLineTextFormatterAttribute](./Serenity.Extensions/SingleLineTextFormatterAttribute.md) | An attribute that sets the formatter type to `Serenity.Extensions.SingleLineTextFormatter` and its options. |
| class [SiteAbsoluteUrl](./Serenity.Extensions/SiteAbsoluteUrl.md) | Default implementation for ISiteAbsoluteUrl |
| class [SmtpSettings](./Serenity.Extensions/SmtpSettings.md) | Settings for SMTP email sending. |
| class [StaticTextBlockAttribute](./Serenity.Extensions/StaticTextBlockAttribute.md) | An attribute that sets the editor type to `Serenity.Extensions.StaticTextBlock` and its options. |
| class [TargetDBAttribute](./Serenity.Extensions/TargetDBAttribute.md) | Marks a migration to run only on the specified database type. |
| class [TranslateTextInput](./Serenity.Extensions/TranslateTextInput.md) | A single text to be translated. |
| class [TranslateTextOutput](./Serenity.Extensions/TranslateTextOutput.md) | A single translated text. |
| class [TranslateTextRequest](./Serenity.Extensions/TranslateTextRequest.md) | The request model for translating one or more texts. |
| class [TranslateTextResponse](./Serenity.Extensions/TranslateTextResponse.md) | The response model for a text translation request. |
| class [TranslationItem](./Serenity.Extensions/TranslationItem.md) | Represents a single translation entry in the translation grid. |
| class [TranslationListRequest](./Serenity.Extensions/TranslationListRequest.md) | The request model for listing translations. |
| class [TranslationListResponse](./Serenity.Extensions/TranslationListResponse.md) | The response model for a translation list request. |
| static class [TranslationTexts](./Serenity.Extensions/TranslationTexts.md) | Local text keys for the translation module. |
| class [TranslationUpdateRequest](./Serenity.Extensions/TranslationUpdateRequest.md) | The request model for updating user translations. |
| class [TranslationUpdateResponse](./Serenity.Extensions/TranslationUpdateResponse.md) | The response model for a translation update request. |
| class [UserPreferenceRetrieveRequest](./Serenity.Extensions/UserPreferenceRetrieveRequest.md) | The request model for retrieving a user preference. |
| class [UserPreferenceRetrieveResponse](./Serenity.Extensions/UserPreferenceRetrieveResponse.md) | The response model for retrieving a user preference. |
| class [UserPreferenceUpdateRequest](./Serenity.Extensions/UserPreferenceUpdateRequest.md) | The request model for updating a user preference. |

## Serenity.Extensions.DependencyInjection namespace

| public type | description |
| --- | --- |
| static class [AccountEventServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/AccountEventServiceCollectionExtensions.md) | Contains extensions to register the events of the accounts. |
| static class [AccountRateLimiterServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/AccountRateLimiterServiceCollectionExtensions.md) | Contains extensions to register the account rate limiter |
| static class [AccountSessionServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/AccountSessionServiceCollectionExtensions.md) | Contains extensions to register the sessions of the users. |
| static class [AccountSetupServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/AccountSetupServiceCollectionExtensions.md) | Contains extensions to register what users must do before using the application. |
| static class [ClamAVUploadServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ClamAVUploadServiceCollectionExtensions.md) | DI extension methods related to ClamAVUploadScanner |
| static class [ElevationServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ElevationServiceCollectionExtensions.md) | Contains extensions to register elevation services in Extensions |
| static class [EmailServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/EmailServiceCollectionExtensions.md) | Contains extensions to register email services in Extensions |
| static class [ForwardedHeadersServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ForwardedHeadersServiceCollectionExtensions.md) | Contains extensions to configure the forwarded headers middleware from settings |
| static class [PasswordStrengthServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/PasswordStrengthServiceCollectionExtensions.md) | Contains extensions to register password streng validator in Extensions |
| static class [PermissionGrantServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/PermissionGrantServiceCollectionExtensions.md) | Contains extensions to register the checks of who can grant which permissions. |
| static class [ReportingServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ReportingServiceCollectionExtensions.md) | Contains extensions to register reporting services in Extensions |

## Serenity.Extensions.Endpoints namespace

| public type | description |
| --- | --- |
| class [PermissionGrantEndpoint](./Serenity.Extensions.Endpoints/PermissionGrantEndpoint.md) | Tells which permissions the current user can't grant or revoke, by the [`PermissionGrantOptions`](./Serenity.Extensions/PermissionGrantOptions.md), so that the pages that manage permissions show them as read-only; the services that save them check them anyway. It tells only about the current user. |
| class [UserPreferenceEndpoint](./Serenity.Extensions.Endpoints/UserPreferenceEndpoint.md) | Service endpoint for managing user preferences. |

## Serenity.Extensions.Entities namespace

| public type | description |
| --- | --- |
| abstract class [LoggingRow&lt;TFields&gt;](./Serenity.Extensions.Entities/LoggingRow-1.md) | This is a sample base class for rows that does insert/update date and user audit logging automatically. It is recommended to create your own base class, if your auditing field names are different than these. You should implement IInsertLogRow and/or IUpdateLogRow interfaces. ILoggingRow is a combination of these two. There is also an optional IDeleteLogRow interface that supports auditing on delete but for it to work you need to also implement IIsActiveDeletedRow so that your rows aren't actually deleted. |
| class [LoggingRowFields](./Serenity.Extensions.Entities/LoggingRowFields.md) | Fields for a [`LoggingRow`](./Serenity.Extensions.Entities/LoggingRow-1.md). |
| class [UserPreferenceRow](./Serenity.Extensions.Entities/UserPreferenceRow.md) | Row for user preferences. |

## Serenity.Extensions.MVC namespace

| public type | description |
| --- | --- |
| static class [ESM](./Serenity.Extensions.MVC/ESM.md) | Provides paths to ECMAScript module entry points. |
| static class [TextKeys](./Serenity.Extensions.MVC/TextKeys.md) | The local text keys of the project, a constant for each of their segments. |
| static class [Views](./Serenity.Extensions.MVC/Views.md) | Provides paths to view files. |

## Serenity.Extensions.Pages namespace

| public type | description |
| --- | --- |
| class [ReportController](./Serenity.Extensions.Pages/ReportController.md) | Controller for rendering and downloading reports. |

## Serenity.Extensions.Repositories namespace

| public type | description |
| --- | --- |
| class [UserPreferenceRepository](./Serenity.Extensions.Repositories/UserPreferenceRepository.md) | Repository for managing user preferences. |

## Serenity.Localization namespace

| public type | description |
| --- | --- |
| abstract class [BaseJsonTextsGenerator](./Serenity.Localization/BaseJsonTextsGenerator.md) | Regenerates the JSON texts of the projects of an application: the base template of the texts of each project, `*.texts.__.json`, from the local texts in its assembly, and the other languages from it, keeping the translations that are there. An application derives from this class and says which feature projects it has, see [`GetFeatureTargets`](./Serenity.Localization/BaseJsonTextsGenerator/GetFeatureTargets.md), and runs it from the command line, e.g. with `json-texts`, see [`RunIf`](./Serenity.Localization/BaseJsonTextsGenerator/RunIf.md), or from a module initializer, so that a new project can have the texts of its own. |

## Serenity.Reporting namespace

| public type | description |
| --- | --- |
| class [DataReportExcelRenderer](./Serenity.Reporting/DataReportExcelRenderer.md) | Default implementation of IDataReportExcelRenderer that renders a data report to an Excel package. |
| class [DefaultReportRetrieveHandler](./Serenity.Reporting/DefaultReportRetrieveHandler.md) | Default implementation for report retrieve handler |
| class [DefaultReportTreeFactory](./Serenity.Reporting/DefaultReportTreeFactory.md) | Default implementation of [`IReportTreeFactory`](./Serenity.Reporting/IReportTreeFactory.md). |
| class [ExcelExporter](./Serenity.Reporting/ExcelExporter.md) | Default implementation of IExcelExporter that exports data to Excel. |
| static class [ExcelReportGenerator](./Serenity.Reporting/ExcelReportGenerator.md) | Helper for generating Excel packages from report columns and data. |
| class [HtmlReportCallbackUrlBuilder](./Serenity.Reporting/HtmlReportCallbackUrlBuilder.md) | Default implementation for IHtmlReportRenderUrlBuilder |
| class [HtmlReportCallbackUrlInterceptor](./Serenity.Reporting/HtmlReportCallbackUrlInterceptor.md) | Implementation for IReportCallbackInterceptor that uses callback report cookie to impersonate / transient grant permissions |
| class [HtmlReportPdfRenderer](./Serenity.Reporting/HtmlReportPdfRenderer.md) | Default implementation for IHtmlReportPdfRenderer |
| interface [IReportTreeFactory](./Serenity.Reporting/IReportTreeFactory.md) | Abstraction for a factory that builds report trees. |
| class [ReportRetrieveResult](./Serenity.Reporting/ReportRetrieveResult.md) | Extending Serenity ReportRetrieveResponse class to add extra information |

## Serenity.Web namespace

| public type | description |
| --- | --- |
| static class [ModulePageExtensions](./Serenity.Web/ModulePageExtensions.md) | Extension methods for creating module and grid pages from controllers. |
| class [ModulePageLayoutAttribute](./Serenity.Web/ModulePageLayoutAttribute.md) | Sets the layout of the module pages of a controller, e.g. the ones created with `GridPage` or `PanelPage`, when the page does not set a layout of its own. It lets a controller, and the ones that derive from it, tell the layout of its pages in one place, which a page that is not based on a view file, e.g. a panel page created from a module script only, has no other way to do. |
| class [ModulePageModel](./Serenity.Web/ModulePageModel.md) | The model for a module page. |
| class [ModulePageResult](./Serenity.Web/ModulePageResult.md) | The result of a module page action, which renders a module page view. |
| class [RequiresElevationAttribute](./Serenity.Web/RequiresElevationAttribute.md) | Used for critical methods that needs additional authentication. Like account link/unlinking. |