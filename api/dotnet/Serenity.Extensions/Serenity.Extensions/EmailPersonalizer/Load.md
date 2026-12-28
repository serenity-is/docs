# EmailPersonalizer.Load method

Reads a message that was written before, whatever the length of its headers is. MimeKit refuses one that is longer than 32 KB otherwise, which the recipients of a message to some hundred addresses are.

```csharp
public static MimeMessage Load(Stream stream)
```

| parameter | description |
| --- | --- |
| stream | The stream of the message. |

## See Also

* class [EmailPersonalizer](../EmailPersonalizer.md)