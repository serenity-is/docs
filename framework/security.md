# Web Security

This page covers the web-layer security helpers Serenity ships for template applications: **reCAPTCHA** (bot protection on public forms), **data-protector tokens** (for links like email confirmation / password reset), the **membership provider** helper, and **Content Security Policy** (CSP) support. The core permission/user model is covered in [Authentication & Authorization](authorization.md).

## reCAPTCHA

Serenity provides server-side reCAPTCHA integration for public forms such as sign-up. It uses Google reCAPTCHA **V2** keys.

### Configuration

[RecaptchaSettings](../api/dotnet/Serenity.Net.Core/Serenity.Web/RecaptchaSettings.md) holds the keys, bound from the `Recaptcha` configuration section (via `[DefaultSectionKey]`):

```json
{
  "Recaptcha": {
    "SiteKey": "your-site-key",
    "SecretKey": "your-secret-key"
  }
}
```

Get the keys from the [Google reCAPTCHA admin](https://www.google.com/recaptcha/admin/) — generate keys for V2, not V3.

### The [Recaptcha] editor

[RecaptchaAttribute](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/RecaptchaAttribute.md) marks a form property to use the `Recaptcha` editor type. In the template's `SignUpForm`:

```cs
[FormScript("Membership.SignUp")]
public class SignUpForm
{
    // ...
    // make sure you have configured Recaptcha:SiteKey and Recaptcha:SecretKey in appsettings.json
    [DisplayText(""), Recaptcha]
    public string? Recaptcha { get; set; }
}
```

[RecaptchaPropertyProcessor](../api/dotnet/Serenity.Net.Web/Serenity.Web/RecaptchaPropertyProcessor.md) is a `PropertyProcessor` that runs when the form script is generated. It passes the configured `SiteKey` to the client-side editor via the `siteKey` editor parameter. If neither `SiteKey` nor `SecretKey` is configured, it hides the field and disables it (so the form still works without reCAPTCHA configured).

### Server-side validation

[RecaptchaValidation](../api/dotnet/Serenity.Net.Web/Serenity.Web/RecaptchaValidation.md) validates the token the client sends back. `Validate(secretKey, token, localizer)` posts the token to Google's `siteverify` endpoint and throws a `ValidationError` (code `Recaptcha`) if the token is empty or verification fails.

The template's sign-up action calls it only when reCAPTCHA is configured:

```cs
[HttpPost, JsonRequest]
public Result<SignUpResponse> SignUp(SignUpRequest request,
    [FromServices] IEmailSender emailSender,
    // ...
    [FromServices] IOptions<RecaptchaSettings> recaptchaOptions,
    // ...
)
{
    return this.UseConnection("Default", connection =>
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!string.IsNullOrEmpty(recaptchaOptions?.Value?.SiteKey) ||
            !string.IsNullOrEmpty(recaptchaOptions?.Value?.SecretKey))
        {
            RecaptchaValidation.Validate(recaptchaOptions.Value.SecretKey, request.Recaptcha, Localizer);
        }
        // ...
    });
}
```

## Data-Protector Tokens

[DataProtectorBinaryTokenExtensions](../api/dotnet/Serenity.Net.Web/Serenity/DataProtectorBinaryTokenExtensions.md) extends ASP.NET Core's `IDataProtector` to create and read tokens that carry binary data:

- `ProtectBinary(callback)` — writes a token with a `BinaryWriter` (via the callback), protects it with the data protector, and returns it as a base64-url-encoded string.
- `UnprotectBinary(token)` — decodes and unprotects the token, returning a `BinaryReader` over the decrypted data.

These are used for one-time tokens in links — for example, email confirmation or password reset links that carry a user ID and an expiry. The token is opaque to the client and tamper-proof (it is encrypted/signed by the data protector).

## SiteMembershipProvider

[SiteMembershipProvider](../api/dotnet/Serenity.Net.Web/Serenity.Web.Providers/SiteMembershipProvider.md) is a legacy name — it used to be a membership provider but now only contains a single helper:

```cs
public static string ComputeSHA512(string s)
```

It computes the SHA512 hash of a string and returns it as base64 with padding stripped. It is used for hashing values that need a stable, non-reversible digest (e.g. comparing tokens or keys) without storing them in plain text. Don't use it for passwords, as it is too fast for them; see [Password Hashing](accounts.md#password-hashing).

## Content Security Policy (CSP)

Serenity's CSP support lives in `HtmlCspExtensions` — the `CspNonce()`, `AddCspDirective()`, and `GetCspDirective()` helpers that generate per-request nonces and build the CSP header/meta tag. These are documented with the layout helpers in [Script & CSS Bundling](script-bundling.md).

### Uploaded Files

That CSP is a `meta` tag of the layout, so it applies to the pages only, not to the uploaded files that are served
from `/upload`. Those files are served by the [upload file responders](../services/upload.md#uploadresponsehelper), which
create their response with `UploadResponseHelper.CreateResult`: an uploaded image or text file is served inline with a
`Content-Security-Policy: default-src 'none'; img-src data:; font-src data:; style-src 'unsafe-inline'; sandbox` header, so a
script in an SVG file can't run in the origin of the application when the file is opened directly by its URL. PDF files, whose
viewers don't work in a sandboxed document, are served inline without the header. An application that has its own
`IUploadFileResponder` should create its result with the same helper.

## Account Rate Limiting

The account actions (login, external login, forgot and reset password, sign up, elevate), and the token endpoint of an OpenID server, are the ones an attacker can hammer, so the
Serenity.Extensions package can limit them per client IP address and path with ASP.NET Core's rate limiting:

```cs
services.AddAccountRateLimiter(); // in ConfigureServices
// ...
app.UseRateLimiter();             // in the pipeline, after UseRouting
```

`AddAccountServices()` calls `AddAccountRateLimiter()` too. ASP.NET Core has only one `GlobalLimiter`. If you set yours before this call, both
limits apply, and your `OnRejected` is kept. If you set them after it, they replace the ones of the account limiter.

They are configured in the `AccountRateLimit` section ([AccountRateLimitOptions](../api/dotnet/Serenity.Extensions/Serenity.Extensions/AccountRateLimitOptions.md)):

```json
{
  "AccountRateLimit": {
    "Enabled": true,
    "PermitLimit": 20,
    "WindowSeconds": 60,
    "Paths": {
      "/Account/Login": { "PermitLimit": 10 },
      "/Account/SignUp": { "PermitLimit": 0 }
    }
  }
}
```

- `Paths` lists the request paths (without the path base) that are limited for POST requests. Each path has its own
  limit, so failed logins do not use up the forgot password limit. Configuration is **merged** into the defaults (the
  account paths above, where `/Account/ExternalLogin` has a limit of 100, and `/connect/token` with a limit of 60), so you can override or add one without repeating the others.
- `PermitLimit` / `WindowSeconds` are the defaults (20 requests per 60 seconds), overridable per path. `PermitLimit: 0`
  turns a path off, and `Enabled: false` turns the limiter off altogether.
- A rejected request gets a `429 Too Many Requests` response with a `Retry-After` header and a `ServiceResponse` whose error
  has the `TooManyRequests` code and the localized `Validation.TooManyRequests` message, so the page shows it like any
  other service error. A form that the browser opens as a page, e.g. the one of an external login, gets the message as text.

The addresses of an IPv6 /64 network, which one user usually has, are counted together. Users behind the same proxy or NAT
share an IP address, so keep the limits loose enough for a shared office network. If the application is behind a reverse proxy, a load balancer or a CDN, configure the [forwarded headers](#forwarded-headers),
otherwise every client shares the address of the proxy and one limit. This limiter complements the
[limit of the wrong passwords](authorization.md#throttler) of the password validator; it stops the flood before any account logic runs.

A user also gets at most 3 password reset emails in 15 minutes, whichever addresses the requests come from. The page doesn't tell
that the limit is reached. Override `ForgotPasswordLimit` and `ForgotPasswordLimitDuration` in your `AccountPasswordActionsPage` to
change it.

## Sign-Out

`~/Account/Signout` of the templates takes a GET only when the browser opens it as a page, e.g. from a link. If a script of yours calls
it, use a POST, as its GET requests can get `400 Bad Request`.

## Response Headers and Cookies

`Startup.cs` of the templates adds `X-Content-Type-Options: nosniff` to the responses, so browsers don't guess another content type.

It also sends the antiforgery cookie only over HTTPS on an HTTPS site:

```cs
services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
```

## Forwarded Headers

Behind a reverse proxy, a load balancer or a CDN (e.g. Cloudflare), the connection comes from the proxy, so
`HttpContext.Connection.RemoteIpAddress` is the address of the proxy unless the forwarded headers middleware of ASP.NET Core
replaces it with the client address from a header like `X-Forwarded-For`. The [account rate limiter](#account-rate-limiting),
the logs, the account events and the exception log all use that address.

The middleware accepts the headers only from known proxies, which are the **loopback addresses** by default, e.g. a proxy
on the same machine. Enabling it is not enough when the proxy is on another machine or is a CDN: the headers are then
ignored, and every visitor seems to come from the addresses of the proxy. The templates register
`services.AddForwardedHeadersSettings()` (Serenity.Extensions), which reads the `ForwardedHeaders` section
([ForwardedHeadersSettings](../api/dotnet/Serenity.Extensions/Serenity.Extensions/ForwardedHeadersSettings.md)), and call
`app.UseForwardedHeaders()` when `UseForwardedHeaders` is `true`:

```json
{
  "UseForwardedHeaders": true,
  "ForwardedHeaders": {
    "KnownNetworks": [ "173.245.48.0/20", "103.21.244.0/22", "2400:cb00::/32" ],
    "ForwardedForHeaderName": "CF-Connecting-IP"
  }
}
```

- `KnownProxies` lists the IP addresses and `KnownNetworks` the networks (CIDR notation) of the proxies the headers are
  accepted from, in addition to the loopback ones. For a CDN, use its published address ranges (Cloudflare lists them at
  `https://www.cloudflare.com/ips/`), and keep them up to date.
- `ForwardedForHeaderName` is the header with the client address, if not `X-Forwarded-For`, e.g. `CF-Connecting-IP`.
- `ForwardLimit` is the number of proxies to go back through, 1 by default, e.g. 2 for a CDN in front of a load balancer.
- `ForwardedHeaders` are the headers to process, `XForwardedFor, XForwardedProto` by default.
- An address, a network or a `ForwardLimit` that is not valid fails at startup, so a typo can't silently narrow or widen the
  proxies that the headers are accepted from.

Only list the proxies you trust: anyone can send these headers, and a header from an unknown address is ignored, which is
what keeps a visitor from choosing the address the rate limiter sees. For the same reason, there is no setting in the rate
limiter itself to read a client address header.

## Access Denied on Pages and Files

An action may find out only while it runs that the user lacks a permission, e.g. for the record or report it was asked
for. Without help that becomes a `500` error, like any unexpected error. Put
[`[HandleAccessDenied]`](../api/dotnet/Serenity.Net.Web/Serenity.Web/HandleAccessDeniedAttribute.md) on the controller or
action, and an access denied error is answered with `403` and the localized access denied message as plain text. Other
errors are left as they are:

```cs
[HttpGet, HandleAccessDenied]
public IActionResult File(int id) { /* ... */ }
```

The report controller uses it, so downloading a report without its permission is `403`, not `500`. Use
`[PageAuthorize]` for a permission that is known before the action runs. A service endpoint does not need the attribute,
as it returns its errors in its response.

## ESM Access Control

The JavaScript modules under the `esm` folders of the application and of the feature packages are served by static file
middleware, so by default anyone can download every page module, and read the pages they cannot open from the code. The
ESM access control serves a file only to users who may load an entry point (e.g. a page) that reaches it, using the
`build.esm-manifest` that tsbuild writes next to the files. See
[ESM Access Control](static-assets.md#esm-access-control) for the settings and the manifest.

## See Also

- [Authentication & Authorization](authorization.md) — permissions, users, and the security service abstractions
- [Accounts, Sessions and Sign-in](accounts.md) — sign-in policies, sessions, account setup and account events
- [Script & CSS Bundling](script-bundling.md) — CSP helpers (`HtmlCspExtensions`), nonces, and layout rendering
- [Static Assets](static-assets.md) — how the client files of packages are served, and the ESM access control
- [Uploads](../services/upload.md) — upload storage, validation, and serving the uploaded files
- [Antivirus Scan](../av.md) — ClamAV upload scanning
- [Feature Toggles](feature-toggles.md) — gating features behind toggles