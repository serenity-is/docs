# UploadPathHelper.CheckFileNameSecurity method

Checks file name security, e.g. it is a relative file (not rooted) that does not contain ".." etc., and that no part of it ends with a dot or white space, as Windows ignores dots and spaces there, and some storages other white space too, so the same file would have more than one name.

```csharp
public static void CheckFileNameSecurity(string path)
```

| parameter | description |
| --- | --- |
| path | The file path to check. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentOutOfRangeException | *path* is not a secure relative file. |

## See Also

* class [UploadPathHelper](../UploadPathHelper.md)