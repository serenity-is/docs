# Unreleased

This release closes many small security gaps, so please update soon. A package can't change the files of your project, so also take over the
template files under [Template Files](#template-files).

## Lookup Fields With Their Own Permission

Since 10.20.0, a lookup script leaves out a `[LookupInclude]` or name field that has another read permission than the lookup, as all of its
users get the same content. If everyone who can read the lookup may see the field, you can now bring it back:

```csharp
[LookupInclude(IgnoreReadPermission = true), ReadPermission("Sales:Margins")]
public string PriceGroup { get => fields.PriceGroup[this]; set => fields.PriceGroup[this] = value; }
```

See [Lookup Scripts](../framework/dynamic-scripts/lookups.md#lookupinclude-attribute).

## Package Updates

All of these stay within their major versions:

- NuGet: MailKit 5.2.0, Markdig 1.8.0, Microsoft.Playwright.Xunit.v3 1.66.1, NUglify 1.24.2, PuppeteerSharp 26.3.0 and Scriban 7.7.0.
- JavaScript: DOMPurify 3.5.2, Tiptap 3.35.3, `@preact/signals-core` 1.15.0, Floating UI 1.8.1 and the Inter font 5.3.2.
- JavaScript (StartSharp): `@preact/signals` 2.12.0, FullCalendar 7.2.0, highlight.js 11.13.0, jsVectorMap 1.7.1, RTLCSS 4.5.0,
  DataTables 3.1.8 and the CodeMirror view package 6.44.4.

## Breaking Changes and Upgrading

### Template Files

Please take over the changes of these files in your project:

- `Startup.cs`: the `X-Content-Type-Options` header, and antiforgery cookies that are sent only over HTTPS on HTTPS sites.
- `AccountPage.cs` and `AccountPage.SignUp.cs`, `UserDeleteHandler.cs` and `SkiaSharpImageProcessor.cs`.
- StartSharp also has changes in `UserSaveHandler.cs` and `RoleListHandler.cs`. If you added external logins by an older
  `docs/openid-client.md`, take over the files that it names now.

### Address of Your Site

Your site logs a warning when it starts in production without `EnvironmentSettings:SiteExternalUrl` or `AllowedHosts`. Please set one of them, as
the links in emails and PDF reports need the address of your site. See
[ISiteAbsoluteUrl](../services/reporting.md#isiteabsoluteurl-and-siteabsoluteurl).

### Users and Accounts

- **Invitations:** users who can invite but not manage users only give roles whose permissions they all have themselves. For the old behavior,
  set `Invitations:UserManagementPermission` to an empty text.
- **Impersonation:** your own `IImpersonationPolicy` is asked at each request, so keep it fast.
- **External logins:** they start only with a POST, up to 100 times a minute for each address.
- **Sign-out:** `Account/Signout` takes a GET only when the browser opens it as a page. If a script of yours calls it, use a POST.
- **User lists:** `IUserListService` searches email addresses only with `UserListOptions.SearchEmail`.

### Rows and Services

- **Joined fields:** if the row has a `[FieldReadPermission]` and the source of the field a `[ReadPermission]`, users need both.
- **Delete date and user:** a save request can't change them anymore. Use the delete service, or add `[Insertable(true)]` or `[Updatable(true)]`.
- **Never selected fields:** a value for one that is not updatable is ignored in an update, with a warning in the log. In-memory lists leave these
  fields out, and need a setter for a property with `[MinSelectLevel(SelectLevel.Never)]`.
- **Distinct values:** these scripts also need the read permission of the row.
- **Grouping:** a list can be grouped by up to 13 fields, and an in-memory list ends with an error after 10 seconds. Change that with
  `InMemoryServiceAdapterOptions.MaxDuration`.

### Uploads

- **File names:** an uploaded file is found only by the name it is stored with. If you have your own `IDiskUploadFileSystem`, its `GetFullPath`
  must return that name.
- **Images:** four images are processed at once, and an upload that waits longer than 5 seconds is refused. Change the number with
  `UploadSettings:MaxParallelImages`.

### Dashboards

- **Datasets:** entity datasets can't use the audit log, account events, invitations, user preferences and meeting series. Add
  `[EntityQuery(EntityQueryMode.Disabled)]` to your own rows that only their endpoint protects.
- **Limits:** the result of a query can be up to 100 MB. If you raised `MaxRows`, you may need to raise
  `DataSources:SqlDataConnector:MaxResultBytes` too. A JSON dataset can have one million cells, and a dashboard 500 widgets and 100 filters.
- **Addons:** `DashboardAddonProvider.CreateAddon` gets filters with only their `Key` and `Hidden` values.

### Code Generation

Sergen leaves out password columns of joined tables that have a prefix now, e.g. `Usr_PasswordHash`. Please check your existing rows for
them.
