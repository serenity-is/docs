# AccountSessionCookieValidator class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Ties the sign-in cookies to the sessions of the users ([`IAccountSessionStore`](./IAccountSessionStore.md)): a sign-in starts a session, whose ID the cookie has as a claim; the session is checked at most every [`ValidationMinutes`](./AccountSessionOptions/ValidationMinutes.md), and a cookie of a session that ended, or of a user (or an impersonator) who is no longer active, is signed out; a sign-out ends the session. A cookie of before the sessions gets one when it is checked. Without a store, or when the sessions are turned off, it is only checked that the user of the cookie, and the impersonator, are still active and have the same username. [`AccountSessionCookieSetup`](./AccountSessionCookieSetup.md) calls it from the events of the cookie scheme.

```csharp
public class AccountSessionCookieValidator
```

| parameter | description |
| --- | --- |
| options | The session options. |
| userRetriever | Gives the users. |
| sessions | Ends the other sessions of a user, for SignOutOthers. |
| store | The store, without which the sessions are not tracked. |
| logger | Logs the errors of the store, which don't fail the requests. |
| timeProvider | Gives the time. |

## Public Members

| name | description |
| --- | --- |
| [AccountSessionCookieValidator](AccountSessionCookieValidator/AccountSessionCookieValidator.md)(…) | Ties the sign-in cookies to the sessions of the users ([`IAccountSessionStore`](./IAccountSessionStore.md)): a sign-in starts a session, whose ID the cookie has as a claim; the session is checked at most every [`ValidationMinutes`](./AccountSessionOptions/ValidationMinutes.md), and a cookie of a session that ended, or of a user (or an impersonator) who is no longer active, is signed out; a sign-out ends the session. A cookie of before the sessions gets one when it is checked. Without a store, or when the sessions are turned off, it is only checked that the user of the cookie, and the impersonator, are still active and have the same username. [`AccountSessionCookieSetup`](./AccountSessionCookieSetup.md) calls it from the events of the cookie scheme. |
| virtual [SigningIn](AccountSessionCookieValidator/SigningIn.md)(…) | Notes the time of a sign-in, and starts a session for it, ending the one of the cookie it replaces, if any, and the other sessions of the user when only one is allowed. An impersonator who returns goes on with the own session, and is signed out if it ended meanwhile. |
| virtual [SigningOut](AccountSessionCookieValidator/SigningOut.md)(…) | Ends the session of a cookie that is signed out, and the one of its impersonator, if any. |
| virtual [ValidatePrincipalAsync](AccountSessionCookieValidator/ValidatePrincipalAsync.md)(…) | Checks the session of a cookie, when it was not checked lately, and signs it out when the session ended or its user is not active, else notes that it is used and renews the cookie with the time it was checked. |
| const [ValidatedItem](AccountSessionCookieValidator/ValidatedItem.md) | The item of the properties of the cookie with the time its session was last checked. |

## Protected Members

| name | description |
| --- | --- |
| virtual [AdoptCookie](AccountSessionCookieValidator/AdoptCookie.md)(…) | Starts a session for a cookie of before the sessions, so it is tracked from now on without signing in again. |
| virtual [CheckSession](AccountSessionCookieValidator/CheckSession.md)(…) | Checks a session, and notes that it is used, unless it ended or its user is not active. |
| virtual [StartSession](AccountSessionCookieValidator/StartSession.md)(…) | Adds a session for a user to the store, and its ID to the claims of the identity. |

## See Also

* **Source:** *[AccountSessionCookieValidator.cs](https://github.com/serenity-is/Serenity/blob/3987f0dc838122f776da5102c3da363f79935802/common-features/src/extensions/Modules/AccountSessions/AccountSessionCookieValidator.cs)*