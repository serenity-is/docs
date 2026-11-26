# RecordViewInfo class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

A record view of a [`PropertyItem`](./PropertyItem.md), see [`RecordViewTypeAttribute`](./RecordViewTypeAttribute.md).

```csharp
public class RecordViewInfo
```

## Public Members

| name | description |
| --- | --- |
| [RecordViewInfo](RecordViewInfo/RecordViewInfo.md)() | The default constructor. |
| static [FromAttribute](RecordViewInfo/FromAttribute.md)(…) | Creates the info of a record view from its attribute. |
| [Params](RecordViewInfo/Params.md) { get; set; } | Gets or sets the options of the view, including its "idField". |
| [Placement](RecordViewInfo/Placement.md) { get; set; } | Gets or sets where the view is shown, in camel case, e.g. "trigger", see [`RecordViewPlacement`](./RecordViewPlacement.md). |
| [Type](RecordViewInfo/Type.md) { get; set; } | Gets or sets the key of the view type. |
| [ShouldSerializeParams](RecordViewInfo/ShouldSerializeParams.md)() | Should the Params property be serialized by JSON.NET, used to reduce JSON size. |

## See Also

* **Source:** *[RecordViewInfo.cs](https://github.com/serenity-is/Serenity/blob/fcc820fc59fe694cb25c00cd6fbcd0baa78dd9aa/src/core/ComponentModel/PropertyGrid/RecordViewInfo.cs)*