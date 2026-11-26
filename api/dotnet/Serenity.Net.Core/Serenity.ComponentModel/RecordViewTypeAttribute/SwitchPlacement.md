# RecordViewTypeAttribute.SwitchPlacement property

Gets or sets where the buttons that switch between the views of the grid go, when the view is on a columns class, e.g. a card view: Closest, the default, which is at the end of the quick filters, else of the toolbar, else in the title bar, or a part of the grid to put them in. A grid that lacks the part it names puts the buttons in the closest one it has.

```csharp
public CardViewSwitchPlacement? SwitchPlacement { get; set; }
```

## See Also

* enum [CardViewSwitchPlacement](../CardViewSwitchPlacement.md)
* class [RecordViewTypeAttribute](../RecordViewTypeAttribute.md)