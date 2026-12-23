# JsonLocalTextRegistration.ParseLanguageIdFromPath method

Parses the language ID from the file path. A language of three letters without a script or region is only recognized after "texts", e.g. "site.texts.fil.json", as it could be any other word.

```csharp
public static string? ParseLanguageIdFromPath(string path)
```

| parameter | description |
| --- | --- |
| path | The path. |

## Return Value

The language ID, or `null` if it cannot be determined.

## See Also

* class [JsonLocalTextRegistration](../JsonLocalTextRegistration.md)