# RowLookupScript&lt;TRow&gt;.CacheSuffix property

Gets the suffix of the cache key of the lookup: the language of the user when its items are translated, for a row with a SharedLocalizationAttribute or a LocalizationRowAttribute whose `LocalizeListByDefault` is true, else an empty string.

```csharp
public virtual string CacheSuffix { get; }
```

## See Also

* class [RowLookupScript&lt;TRow&gt;](../RowLookupScript-1.md)