# ServerVersionParser.Parse method

Reads the first version in a text, e.g. 8.0.36 of "8.0.36", 3.0.10.33601 of "WI-V3.0.10.33601 Firebird 3.0", or 10.6.12 of "5.5.5-10.6.12-MariaDB", which MariaDB gives through the protocol of MySQL. A single number, e.g. "8", is 8.0.

```csharp
public static Version? Parse(string? text)
```

| parameter | description |
| --- | --- |
| text | The text. |

## Return Value

The version, or null when the text has none.

## See Also

* class [ServerVersionParser](../ServerVersionParser.md)