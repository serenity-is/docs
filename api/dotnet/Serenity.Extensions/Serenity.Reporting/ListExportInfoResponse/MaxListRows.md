# ListExportInfoResponse.MaxListRows property

The most records that a List call for all the records (a take of zero) returns, by the DefaultPageSize and MaxPageSize of the request context, or null when there is no limit. It limits the exports that read the records with List calls, e.g. a PDF or a file that the browser writes, and not the ones of the filter. A handler that overrides its settings may return fewer, which the Take of its response tells.

```csharp
public int? MaxListRows { get; set; }
```

## See Also

* class [ListExportInfoResponse](../ListExportInfoResponse.md)