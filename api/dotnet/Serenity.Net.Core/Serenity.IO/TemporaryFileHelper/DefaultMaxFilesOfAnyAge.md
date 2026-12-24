# TemporaryFileHelper.DefaultMaxFilesOfAnyAge field

By default, if more than this many files exist in a directory, the oldest ones over it are deleted whatever their age is, so that listing the directory does not become slow.

```csharp
public const int DefaultMaxFilesOfAnyAge;
```

## See Also

* class [TemporaryFileHelper](../TemporaryFileHelper.md)