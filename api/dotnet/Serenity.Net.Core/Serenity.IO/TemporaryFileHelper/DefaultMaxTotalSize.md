# TemporaryFileHelper.DefaultMaxTotalSize field

By default, if the files in a directory take more than this many bytes (10 GB), the oldest ones are deleted whatever their age is, so that the disk does not become full.

```csharp
public const long DefaultMaxTotalSize;
```

## See Also

* class [TemporaryFileHelper](../TemporaryFileHelper.md)