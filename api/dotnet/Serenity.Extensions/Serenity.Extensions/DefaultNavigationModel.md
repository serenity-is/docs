# DefaultNavigationModel class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The navigation model that [`BaseNavigationModelFactory`](./BaseNavigationModelFactory.md) creates. Its active path has the active item and the ones above it.

```csharp
public class DefaultNavigationModel : INavigationModel
```

## Public Members

| name | description |
| --- | --- |
| [DefaultNavigationModel](DefaultNavigationModel/DefaultNavigationModel.md)() | The default constructor. |
| [ActiveItem](DefaultNavigationModel/ActiveItem.md) { get; set; } | The item of the current page, if there is one. |
| [Items](DefaultNavigationModel/Items.md) { get; set; } | The items at the top. |

## See Also

* interface [INavigationModel](../../Serenity.Net.Core/Serenity.Navigation/INavigationModel.md)
* **Source:** *[DefaultNavigationModel.cs](https://github.com/serenity-is/Serenity/blob/78c3ce92f2c16f828eefb68c92243916a0874d2b/common-features/src/extensions/Modules/Navigation/DefaultNavigationModel.cs)*