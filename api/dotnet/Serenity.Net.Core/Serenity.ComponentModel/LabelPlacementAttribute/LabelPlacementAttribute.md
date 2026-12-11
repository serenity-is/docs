# LabelPlacementAttribute constructor

Sets where the labels of the fields of a form are: beside the editors, which is the default unless the application changes it (`PropertyGrid.defaultOptions.labelPlacement` of the client), or over them, which suits a form whose fields are in columns, e.g. with [`HalfWidthAttribute`](../HalfWidthAttribute.md). It goes on the form class.

```csharp
public LabelPlacementAttribute(string value)
```

| parameter | description |
| --- | --- |
| value | The placement, see [`LabelPlacements`](../LabelPlacements.md). |

## See Also

* class [LabelPlacementAttribute](../LabelPlacementAttribute.md)