# TempUploadStorage.PurgeTemporaryFiles method

Purges the temporary files. Each new upload calls this, and the whole folder is listed for it, so it does nothing while another purge of this storage is running, and in the minute after that.

```csharp
public override void PurgeTemporaryFiles()
```

## See Also

* class [TempUploadStorage](../TempUploadStorage.md)