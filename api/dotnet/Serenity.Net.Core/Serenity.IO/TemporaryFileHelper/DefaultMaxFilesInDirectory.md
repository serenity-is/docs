# TemporaryFileHelper.DefaultMaxFilesInDirectory field

By default, if more than this many files exist in a directory, the oldest ones over it are deleted, unless they are newer than [`DefaultMinAgeForMaxFiles`](./DefaultMinAgeForMaxFiles.md).

```csharp
public const int DefaultMaxFilesInDirectory;
```

## See Also

* class [TemporaryFileHelper](../TemporaryFileHelper.md)