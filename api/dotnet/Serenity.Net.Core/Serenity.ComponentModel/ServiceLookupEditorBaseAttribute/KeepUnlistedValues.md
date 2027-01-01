# ServiceLookupEditorBaseAttribute.KeepUnlistedValues property

Whether a value that is not in what the service returns, e.g. of an item that is not active any more, is kept, and shown as it is with an exclamation icon, so that the user sees what is stored, and can clear it or select another. Otherwise the editor clears it when a dialog loads its record, which then saves it as empty. The value is still cleared when the cascade or filter value changes. When it is not set, the editor uses ComboboxEditor.defaults.keepUnlistedValues, which is false unless the application changes it.

```csharp
public bool KeepUnlistedValues { get; set; }
```

## See Also

* class [ServiceLookupEditorBaseAttribute](../ServiceLookupEditorBaseAttribute.md)