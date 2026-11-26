# ModulePageLayoutAttribute class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Sets the layout of the module pages of a controller, e.g. the ones created with `GridPage` or `PanelPage`, when the page does not set a layout of its own. It lets a controller, and the ones that derive from it, tell the layout of its pages in one place, which a page that is not based on a view file, e.g. a panel page created from a module script only, has no other way to do.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class ModulePageLayoutAttribute : Attribute
```

| parameter | description |
| --- | --- |
| layout | The layout to use. |

## Public Members

| name | description |
| --- | --- |
| [ModulePageLayoutAttribute](ModulePageLayoutAttribute/ModulePageLayoutAttribute.md)(…) | Sets the layout of the module pages of a controller, e.g. the ones created with `GridPage` or `PanelPage`, when the page does not set a layout of its own. It lets a controller, and the ones that derive from it, tell the layout of its pages in one place, which a page that is not based on a view file, e.g. a panel page created from a module script only, has no other way to do. |
| [Layout](ModulePageLayoutAttribute/Layout.md) { get; } | Gets the layout to use. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | Layout is `null`. |

## See Also

* **Source:** *[ModulePageLayoutAttribute.cs](https://github.com/serenity-is/Serenity/blob/4d8638095d9d16228cf71f1be97105a4abc9e634/common-features/src/extensions/Modules/ModulePage/ModulePageLayoutAttribute.cs)*