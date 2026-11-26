# SelectEditorAttribute.TextKeyField property

The field of an item that holds its local text key, which the editor localizes, or "text" when the text of an item is its key. When it is not set, the text of an item is shown as it is. The items of a [`SelectItemAttribute`](../SelectItemAttribute.md) set it themselves when they have a text key.

```csharp
public string? TextKeyField { get; set; }
```

## See Also

* class [SelectEditorAttribute](../SelectEditorAttribute.md)