# ListRequestHandlerBase&lt;TRow,TListRequest,TListResponse&gt;.GetFullTextCondition method

Gets the full-text search condition for a quick search text. Every word is quoted, as a condition with more than one word, or with characters like &amp; and ( is a syntax error otherwise. The records should have words that start with all of them.

```csharp
protected virtual string GetFullTextCondition(string containsText)
```

| parameter | description |
| --- | --- |
| containsText | Contains text |

## Return Value

The condition, or an empty string if the text has no words

## See Also

* class [ListRequestHandlerBase&lt;TRow,TListRequest,TListResponse&gt;](../ListRequestHandlerBase-3.md)