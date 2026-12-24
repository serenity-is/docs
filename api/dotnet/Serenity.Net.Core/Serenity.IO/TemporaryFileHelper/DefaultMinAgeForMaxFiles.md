# TemporaryFileHelper.DefaultMinAgeForMaxFiles field

By default, files newer than this duration are not deleted because of the number of files, as somebody may still have a form open that uses them, unless there are more than [`DefaultMaxFilesOfAnyAge`](./DefaultMaxFilesOfAnyAge.md).

```csharp
public static readonly TimeSpan DefaultMinAgeForMaxFiles;
```

## See Also

* class [TemporaryFileHelper](../TemporaryFileHelper.md)