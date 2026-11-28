# Unreleased

These notes collect the changes since 10.9.0 until the next release.

## Hardening the Anonymous Surface, Part Two

10.8.0 let the form and columns scripts, the local texts and the ES modules of an application require a permission, so a
visitor who has not logged in learns less about it. A StartSharp customer who replaced their own gate with these settings
reported a few gaps while switching over, which this release closes.

### ES Modules of a Folder Without a Manifest

The ESM access control decides who gets a file from the `build.esm-manifest` that tsbuild writes to an `esm` folder. A
folder without one, e.g. of a package built with an older tsbuild, was served without access control, with only a warning
in the log. `MissingManifestPermission` now sets the permission such a folder requires:

```json
{
  "EsmAccessControl": {
    "MissingManifestPermission": "?",
    "MissingManifestAllowedPaths": "/lib/**"
  }
}
```

The default `"*"` serves them as before, `"?"` makes such a folder fail safe for anonymous visitors, and any other
permission works too. As any folder named `esm` is treated as one, list the folders that tsbuild does not build, e.g.
libraries copied under `wwwroot/lib`, in `MissingManifestAllowedPaths`. See
[Folders Without a Manifest](../framework/static-assets.md#folders-without-a-manifest).

### Client Addresses Behind a CDN

The account rate limiter, the logs and the account events use the address of the connection, which is the address of the
proxy behind a CDN, a load balancer or a reverse proxy, unless the forwarded headers middleware replaces it. That middleware
accepts the headers only from the loopback addresses by default, so turning on `UseForwardedHeaders` was not enough for a
CDN: every visitor shared the addresses of its edge servers, and so one rate limit.

The templates now configure the middleware from a `ForwardedHeaders` section with `services.AddForwardedHeadersSettings()`:

```json
{
  "UseForwardedHeaders": true,
  "ForwardedHeaders": {
    "KnownNetworks": [ "173.245.48.0/20", "2400:cb00::/32" ],
    "ForwardedForHeaderName": "CF-Connecting-IP"
  }
}
```

The headers are only accepted from the listed proxies, so a visitor can't choose the address the rate limiter sees; for
the same reason, the rate limiter has no setting of its own for a client address header. See
[Forwarded Headers](../framework/security.md#forwarded-headers).

### Denied Dynamic Scripts Look Missing

A dynamic script that the user may not access answered `403 Forbidden`, and a missing one `404 Not Found`, so an anonymous
visitor could probe `/DynJS.axd/Form.<Key>.js` or `Lookup.<Key>.js` to learn which forms and lookups exist. An anonymous
visitor now gets the same `404` response for both, like the ES modules. A logged-in user still gets `403`, which the lookup
error message relies on to point at a missing permission.

### Leftover Texts

The Serene and StartSharp templates restrict the `Columns.`, `Db.`, `Enums.` and `Forms.` texts that no class claims to the
logged-in users:

```json
{
  "LocalTextPermissions": {
    "Restrict": { "Columns.": "?", "Db.": "?", "Enums.": "?", "Forms.": "?" }
  }
}
```

The rows, forms and enums keep their own rules, as the longest prefix wins, and the texts used by the forms an anonymous
visitor can open are still sent. What falls back to `"?"` are e.g. texts left over in a JSON file after a row was renamed,
and the texts of the enums no form uses. In StartSharp, this takes 105 more keys out of the texts of an anonymous visitor.
`SiteFormTexts` became public, as the login page shows `Forms.SiteTitle`.

### Upgrading

- Replace `services.Configure<ForwardedHeadersOptions>(...)` in `Startup.cs` with `services.AddForwardedHeadersSettings();`,
  and list your proxies in the `ForwardedHeaders` section if they are not on the same machine.
- Add the `Restrict` entries above to the `LocalTextPermissions` section, and
  `Permission = SpecialPermissionKeys.Public` to the `[NestedLocalTexts]` attribute of `SiteFormTexts`. If an anonymous page of
  your own reads a `Db.`, `Enums.` or `Forms.` text directly, give its texts class a public permission too.
- If your own code relied on a `403` response from `/DynJS.axd/` or `/DynamicData/` for an anonymous visitor, check for
  `404` instead.
- `MissingManifestPermission` needs no change, as its default serves the folders without a manifest as before.
