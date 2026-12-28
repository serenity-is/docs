# UserTextsFile.Write method

Writes a file, whose old texts stay when the application stops before the new ones are complete.

```csharp
public static void Write(string path, IEnumerable<KeyValuePair<string, string>> texts)
```

| parameter | description |
| --- | --- |
| path | The path of the file. |
| texts | All the texts by their keys. The empty ones are left out. |

## See Also

* class [UserTextsFile](../UserTextsFile.md)