# SensitiveTablePattern.Parse method

Parses a pattern, e.g. "aud_*", "dbo.Users" or "[sales].[Payments]".

```csharp
public static SensitiveTablePattern? Parse(string? pattern)
```

| parameter | description |
| --- | --- |
| pattern | The pattern. |

## Return Value

The pattern, or null for an empty one.

## See Also

* record [SensitiveTablePattern](../SensitiveTablePattern.md)