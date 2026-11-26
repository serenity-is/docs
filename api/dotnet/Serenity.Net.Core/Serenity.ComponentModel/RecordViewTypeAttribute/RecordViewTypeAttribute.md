# RecordViewTypeAttribute constructor

Adds a record view to a property, a client side component that shows something about the record of the property, e.g. a card with the details of the customer of an order when its customer name is hovered in a grid. The view is shown where its [`Placement`](./Placement.md) says, which the host of the property, e.g. a grid, supports or not. The view classes generate their own attributes, which derive from this one, with their options as properties. A property may have more than one view. A view that is not about the value of a property, but about the records of the whole grid, e.g. a card view, is added to its columns class instead.

```csharp
public RecordViewTypeAttribute(string viewType)
```

| parameter | description |
| --- | --- |
| viewType | The key of the view type, e.g. "MyProject.Northwind.CustomerHoverCard". |

## See Also

* class [RecordViewTypeAttribute](../RecordViewTypeAttribute.md)