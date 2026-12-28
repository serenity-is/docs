# RequestHandlerSettings.PageByKey property

Gets or sets whether list requests read the keys of a page first, and the columns of only these records after, which is faster for the far pages and the sorts of large tables with joins. Default is true. The result is the same, see [`PageByKey`](../../Serenity.Data/SqlQuery/PageByKey.md) for the queries it is used for.

```csharp
public bool PageByKey { get; set; }
```

## See Also

* class [RequestHandlerSettings](../RequestHandlerSettings.md)