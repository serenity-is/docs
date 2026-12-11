# IHtmlToPdfOptions.DefaultTitle property

The title of the PDF document if the page has no title of its own, e.g. the title of the report. A browser uses the URL of the page as the title otherwise, which PDF viewers show. Only the Puppeteer converter uses it.

```csharp
public string? DefaultTitle { get; set; }
```

## See Also

* interface [IHtmlToPdfOptions](../IHtmlToPdfOptions.md)