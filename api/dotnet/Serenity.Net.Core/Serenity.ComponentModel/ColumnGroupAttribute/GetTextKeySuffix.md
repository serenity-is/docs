# ColumnGroupAttribute.GetTextKeySuffix method

Gets the last part of the implied local text key of a group, after the prefix of its columns class, e.g. "ColumnGroups.2026/Q1". It has the slashes of the path, like the keys of the navigation, as a key with dots would be under the one of the outer group, which a JSON file with nested keys can't have.

```csharp
public static string GetTextKeySuffix(string path)
```

| parameter | description |
| --- | --- |
| path | The path of the group. |

## See Also

* class [ColumnGroupAttribute](../ColumnGroupAttribute.md)