# PropertyItemsScriptOptions class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Options for form and columns scripts permissions.

```csharp
public class PropertyItemsScriptOptions
```

## Public Members

| name | description |
| --- | --- |
| [PropertyItemsScriptOptions](PropertyItemsScriptOptions/PropertyItemsScriptOptions.md)() | The default constructor. |
| [FallbackPermission](PropertyItemsScriptOptions/FallbackPermission.md) { get; set; } | Permission used for form and columns scripts without a BasedOnRow attribute, when [`PublicByDefault`](./PropertyItemsScriptOptions/PublicByDefault.md) is false. Defaults to Deny. It does not apply to scripts based on a row without a ReadPermission, which are always denied. |
| [PublicByDefault](PropertyItemsScriptOptions/PublicByDefault.md) { get; set; } | When true (default), form and columns scripts without an explicit Permission in their attribute are public, as in previous versions. When false, they require the ReadPermission of the row type in their BasedOnRow attribute (DENY if the row has none, like lookup scripts), or the [`FallbackPermission`](./PropertyItemsScriptOptions/FallbackPermission.md) if they have no BasedOnRow attribute. An explicit Permission in FormScript / ColumnsScript attribute is always used. |
| [GetPermissionFor](PropertyItemsScriptOptions/GetPermissionFor.md)(…) | Determines the permission for a form or columns type. |
| const [SectionKey](PropertyItemsScriptOptions/SectionKey.md) | Default section key for these options |

## See Also

* **Source:** *[PropertyItemsScriptOptions.cs](https://github.com/serenity-is/Serenity/blob/bbc37dd0921ed941646baa8f467277d37bfe09a8/src/web/DynamicScript/DynamicScript/PropertyItemsScriptOptions.cs)*