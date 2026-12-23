# Configuration

Serenity integrates with the built-in Configuration system of ASP.NET Core.

We also prefer the `Options` pattern where possible, which provides an abstraction of 
configuration retrieval, and from its storage location. This is achieved using the dependency injection pattern.

The configuration for a typical Serene / StartSharp application resides in the `appsettings.json` file
by default but it is possible to move some parts or all of it to a database, cloud, or any other location.

## appsettings.machine.json

In addition to the standard `appsettings.json` and `appsettings.{Environment}.json` files, the template also loads an optional `appsettings.machine.json` file. It is added in `Program.cs`:

```cs
return Host.CreateDefaultBuilder(args)
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.UseStaticWebAssets();
        webBuilder.UseStartup<Startup>();
    })
    .ConfigureAppConfiguration((builderContext, config) =>
    {
        config.AddJsonFile("appsettings.bundles.json");
        config.AddJsonFile("appsettings.machine.json", optional: true);
    });
```

Because it is loaded after the other `appsettings` files, any value it contains **overrides** the corresponding ones. It is intended for machine-specific local settings that differ from developer to developer, such as connection strings, SMTP settings, or toggling features locally.

`appsettings.machine.json` is local only:

- It is **ignored by source control** — the template's `.gitignore` contains `appsettings*.machine.json`, so it is never committed.
- It should **not be deployed** — it only exists on the machine it was created on. As it overrides the other settings, a copy on the server would replace the settings of the server.

New projects leave the file, and the `App_Data` folder, out of a publish. If you created your project with version 10.19 or older, add this line to an `ItemGroup` of its project file, and check that the file is not on your servers:

```xml
<Content Update="appsettings*.machine.json;App_Data\**" CopyToPublishDirectory="Never" />
```

If a value should take effect for everyone, put it in `appsettings.json` (or `appsettings.{Environment}.json`) instead.

## Environment Variables

Any setting can also come from an environment variable. Write `__` (two underscores) between the levels of its name, e.g. `SmtpSettings__Host` for the `Host` in the `SmtpSettings` section. This is a good place for passwords and API keys, as they are not in a file of the project.

Such a variable is for every application that can see it, and `appsettings.machine.json` overrides it. To set a value only for one application, start the name with the name of the project and `_` (a single underscore):

| Variable | Used by | Overrides `appsettings.machine.json` |
| -------- | ------- | ------------------------------------ |
| `SmtpSettings__Host` | every application | no |
| `StartSharp_SmtpSettings__Host` | only the `StartSharp` project | yes |

The prefix is in `Program.cs`, after the settings files:

```cs
builder.Configuration.AddJsonFile("appsettings.machine.json", optional: true);
builder.Configuration.AddEnvironmentVariables("StartSharp_");
```

New projects have this line with their own name. Add it to an existing project to use such variables. In a project whose `Program.cs` has `ConfigureAppConfiguration`, like the ones created from Serene, it is `config.AddEnvironmentVariables("Serene_");`.

- If the name of the project has a dot or a dash, e.g. `Acme.Crm`, change the prefix to one like `AcmeCrm_`, as most shells don't allow these in the names of variables.
- The prefix keeps the settings of the applications apart, but it doesn't hide them. Other programs of the same user can read the variable.
- A program sees a new variable only after it is started again, also the terminal or the IDE that you start the application from.
- Sergen doesn't read the variables with the prefix.

## Options Pattern

Here is a sample of configuration classes that are using the options pattern:

| assembly              | class |
| --------------------- | ----- |
| Serenity.Net.Services | [ConnectionStringOptions](../api/dotnet/Serenity.Net.Services/Serenity.Data/ConnectionStringOptions.md) |
| Serenity.Net.Services | [UploadSettings](../api/dotnet/Serenity.Net.Services/Serenity.Web/UploadSettings.md) |
| Serenity.Net.Web      | [CssBundlingOptions](../api/dotnet/Serenity.Net.Web/Serenity.Web/CssBundlingOptions.md) |
| Serenity.Net.Web      | [ScriptBundlingOptions](../api/dotnet/Serenity.Net.Web/Serenity.Web/ScriptBundlingOptions.md) |

### Automatic Configuration with ConfigureSections

Each option class declares the name of the configuration section it binds to through the `[DefaultSectionKey]` attribute:

```cs
[DefaultSectionKey(SectionKey)]
public class ConnectionStringOptions : Dictionary<string, ConnectionStringEntry>,
    IOptions<ConnectionStringOptions>
{
    /// <summary>
    /// Default section key for ConnectionStringOptions
    /// </summary>
    public const string SectionKey = "Data";

    //...

}
```

The `ConfigureSections` extension method, called once in `Startup.cs`, scans the type source for every option class marked with `[DefaultSectionKey]` and automatically calls `services.Configure<TOptions>(Configuration.GetSection(...))` for it:

```cs
services.ConfigureSections(Configuration);
```

With that single call, Serenity's built-in settings — connection strings, upload, script/CSS bundling, SMTP, ClamAV, membership, environment, and more — are all bound to their configuration sections. You no longer need to write the manual `services.Configure<...>` calls yourself.

You only have to configure an option class manually if it doesn't carry a `[DefaultSectionKey]` attribute, e.g. one of your own custom options classes:

```cs
services.Configure<MyCustomOptions>(Configuration.GetSection("MyCustom"));
```

## Settings in the Database

Some settings are better changed by an administrator in the application than by editing `appsettings.json` on the server.
An options class opts in with
[`[DbSettings]`](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/DbSettingsAttribute.md) and a `[DefaultSectionKey]`
under `DbSettings:`, e.g. `DbSettings:Site`:

```cs
[DbSettings, DefaultSectionKey("DbSettings:Site")]
public class SiteDbSettings
{
    public string? SupportEmail { get; set; }
    public int PageSize { get; set; } = 20;
}
```

- The public read/write properties of simple types (texts, numbers, booleans, enumerations, dates) are the settings. A
  property with `[Ignore]` is left out, and one that is read-only is shown but not changed.
- An enumeration is shown as a list of its values, with their texts from the server, so its TypeScript enum doesn't need to be
  in the scripts of the Settings page; this also works for one of .NET, like `DayOfWeek`. One with
  `[EnumKey(LazyLoadInclude = true)]` keeps the enum editor, which loads it, see
  [Lazy Loading Enums](ui/type-registration.md#lazy-loading-enums), and so does a `[Flags]` enumeration, which needs its
  TypeScript enum.
- A value is only ever provided under the `DbSettings` section, so a row of the table can't set a connection string, a secret
  or any other key: the provider reads only the rows of the settings that the classes declare, and not the read-only ones.
  [`[OverlayConfig]`](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/OverlayConfigAttribute.md) on a property also
  provides its value for one key of another section, so an existing options class gets it:
  `[OverlayConfig(typeof(LocalizationSettings), nameof(LocalizationSettings.BaseLanguage))]`. An overlay can't name the
  `ConnectionStrings`, `Data` or `DbSettings` sections, and two settings can't overlay the same key.
- [`[RequiresRestart]`](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/RequiresRestartAttribute.md) marks a setting
  whose change applies after a restart, e.g. one that is read once from `IOptions<T>` rather than from
  `IOptionsMonitor<T>`.
- The permission attributes work as on a row, and the texts are translated with the keys of a form of the section key, e.g.
  `Forms.DbSettings.Site.PageSize` and `Forms.DbSettings.Site.PageSize_Hint`, and the display name and the description of
  the class `Forms.DbSettings.Site.GroupTitle` and `Forms.DbSettings.Site.GroupDescription`, see
  [Property Items](property-items.md#text-keys-of-property-items).

Pro.Extensions keeps the values in the `cfg_Settings` table with `services.AddDbSettings(Configuration)`, and StartSharp shows
them on its Settings page, where a setting has a check box: ticked, its value is kept in the database (also when it is the
default), unticked, the setting has its default and can't be edited. See [Settings Page](../release-notes/10.10.0.md#settings-page-startsharp).

See the documents below for more information about ASP.NET Core configuration and options pattern:

[Configuration in ASP.NET Core - Microsoft Docs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0)

[Options Pattern in ASP.NET Core - Microsoft Docs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0)