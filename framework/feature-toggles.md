# Feature Toggles

Feature toggles (also known as feature flags) let you enable or disable parts of your application at runtime, without deploying new code. Serenity provides a small abstraction (`IFeatureToggles`) and integrates it with configuration, type discovery, navigation, and MVC.

## IFeatureToggles

The core abstraction is the [IFeatureToggles](../api/dotnet/Serenity.Net.Core/Serenity.Abstractions/IFeatureToggles.md) interface:

```cs
public interface IFeatureToggles
{
    bool IsEnabled(string feature);
}
```

The default implementation, [ConfigurationFeatureToggles](../api/dotnet/Serenity.Net.Core/Serenity/ConfigurationFeatureToggles.md), reads from the `FeatureToggles` section of the configuration. Unless a feature is explicitly set to `"false"`, it is considered enabled:

```json
{
  "FeatureToggles": {
    "DataAuditLog": false,
    "EmailQueue": true
  }
}
```

## Registration

`AddFeatureToggles()` registers the `IFeatureToggles` service:

```cs
services.AddFeatureToggles(configuration);
```

In a typical Serene/StartSharp application you don't call it directly. The template calls `AddApplicationPartsFeatureToggles(Configuration)` in `Startup.cs` (see [Initialization and Startup](initialization.md)), which scans the application parts for feature key sets, applies defaults and dependencies, and registers the service:

```cs
services.AddApplicationPartsFeatureToggles(Configuration);
```

StartSharp also passes the features that are off by default, as `disableByDefault`. They are listed in
`Startup.FeatureToggles.cs`. Turn one on in the `FeatureToggles` section of your settings.

It registers the toggles as a singleton **instance** and not through a factory, because
[AddApplicationPartsTypeSource](../api/dotnet/Serenity.Net.Web/Serenity.Extensions.DependencyInjection/ApplicationPartsServiceCollectionExtensions/AddApplicationPartsTypeSource.md)
reads the instance from the service collection to leave out the types of the disabled features, see
[Filtering by the Type Source](#filtering-by-the-type-source).

If an `IFeatureToggles` is already registered when it is called, it returns without registering another one, so an
application that registers its own toggles keeps them. Register that one as an instance as well, or pass it to
`AddApplicationPartsTypeSource(featureToggles: ...)`, if the type source should filter types by it.

## Defining Feature Keys

Features are usually defined as an enum marked with the [FeatureKeySet](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/FeatureKeySetAttribute.md) attribute:

```cs
[FeatureKeySet]
public enum FeatureKeys
{
    [DescriptionText("Data Audit Log")]
    DataAuditLog,

    [DescriptionText("Email Queue")]
    EmailQueue,

    [DefaultValue(false)]
    DataExplorer
}
```

`AddApplicationPartsFeatureToggles` scans for such enums:

- Members marked with `[DefaultValue(false)]` are disabled by default (unless explicitly enabled in configuration).
- [RequiresFeature](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/RequiresFeatureAttribute.md) attributes on the enum or its members declare dependencies: a feature is only enabled when all (or any, via `RequireAny`) of its dependencies are enabled.

## Unknown Features

A typo in a feature key used to enable a feature silently, since an undeclared key is enabled unless configuration
says otherwise. `ConfigurationFeatureToggles` can now tell a key that is declared anywhere from one that isn't:

| Member | Meaning |
| --- | --- |
| `knownFeatures` | The keys that are declared. `AddApplicationPartsFeatureToggles` collects them from the scanned `[FeatureKeySet]` enums |
| `disableUnknown` | Disable unknown keys instead of only reporting them |
| `onUnknownFeature` | Callback invoked once per unknown key, e.g. to log it |
| `UnknownFeatures` | The keys that were queried but not declared |

A key counts as **declared** when it is in `knownFeatures`, in `disableByDefault`, in the dependency map, or when it
appears in the configuration (even with a value that can't be parsed). Merely referencing a key from a
`[RequiresFeature]` does not declare it. Feature keys are matched **case insensitively** everywhere, and dependency map
entries that differ only by case, or have null values, are tolerated.

Serene and StartSharp disable unknown keys, so a feature that is mistyped stays off and a warning points at the typo.

Unless another `onUnknownFeature` is passed, the reports are logged as warnings. A key is usually queried while the
services are configured, before there is a logger, so the reports made at that time are queued and logged as the
application starts, so a typo in a feature key is in the log of each start.

## Checking Features

Inject `IFeatureToggles` and call `IsEnabled`:

```cs
public class SomeService(IFeatureToggles featureToggles)
{
    public void DoSomething()
    {
        if (featureToggles.IsEnabled(FeatureKeys.DataExplorer))
        {
            // ...
        }
    }
}
```

The [FeatureTogglesExtensions](../api/dotnet/Serenity.Net.Core/Serenity/FeatureTogglesExtensions.md) class provides overloads that accept enum values directly, or sets of features (requiring all or any of them).

## Restricting Pages and Actions

The [FeatureBarrierAttribute](../api/dotnet/Serenity.Net.Web/Serenity.Web/FeatureBarrierAttribute.md) (in `Serenity.Net.Web`) can be placed on MVC controllers, actions, or Razor pages. When a required feature is disabled, the action/page is not accessible (returns 404):

```cs
[FeatureBarrier(FeatureKeys.DataExplorer)]
public class DataExplorerPage : Controller
{
    // ...
}
```

## Filtering by the Type Source

The type source itself respects feature toggles. `BaseAssemblyTypeSource` (which `ApplicationPartsTypeSource` derives from) excludes assemblies and types marked with `[RequiresFeature]` whose features are disabled. This means a disabled feature's types — including its navigation attributes, rows, and services — are not discovered at all, so their navigation links and other UI elements simply don't appear.

In other words, placing `[RequiresFeature]` or `[FeatureBarrier]` on a page/controller is usually enough to hide everything related to it.

## See Also

- [Initialization and Startup](initialization.md)
- [Configuration](configuration.md)
