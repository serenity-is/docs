# RecordViewInfo.FromAttribute method

Creates the info of a record view from its attribute.

```csharp
public static RecordViewInfo FromAttribute(RecordViewTypeAttribute attribute, 
    string? idField = null)
```

| parameter | description |
| --- | --- |
| attribute | The attribute. |
| idField | The property that has the id of the record the view shows, when the attribute does not say it, e.g. the one that the join of the property tells. |

## See Also

* class [RecordViewTypeAttribute](../RecordViewTypeAttribute.md)
* class [RecordViewInfo](../RecordViewInfo.md)