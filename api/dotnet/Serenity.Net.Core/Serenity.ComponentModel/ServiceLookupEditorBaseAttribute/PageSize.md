# ServiceLookupEditorBaseAttribute.PageSize property

Page size used while loading records, default 100. A value of zero or less leaves the page size to the editor, removing one that was set before, as a nullable property is not a valid argument of an attribute.

```csharp
public int PageSize { get; set; }
```

## See Also

* class [ServiceLookupEditorBaseAttribute](../ServiceLookupEditorBaseAttribute.md)