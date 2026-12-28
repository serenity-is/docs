# UserTextsFile.Update method

Changes some texts of a file and keeps the others. The changes of others at the same time are kept too, unless they are made on another server.

```csharp
public static void Update(string path, IEnumerable<KeyValuePair<string, string?>> changes)
```

| parameter | description |
| --- | --- |
| path | The path of the file. |
| changes | The texts by their keys. A null or empty one removes the text. |

## See Also

* class [UserTextsFile](../UserTextsFile.md)