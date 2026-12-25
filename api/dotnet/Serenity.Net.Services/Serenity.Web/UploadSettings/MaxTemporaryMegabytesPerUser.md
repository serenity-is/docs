# UploadSettings.MaxTemporaryMegabytesPerUser property

The total size of the temporary uploads of a signed-in user that are kept, in megabytes, 2048 by default, see [`MaxTemporaryFilesPerUser`](./MaxTemporaryFilesPerUser.md). The last one is kept whatever its size is. Zero turns the limit off.

```csharp
public int MaxTemporaryMegabytesPerUser { get; set; }
```

## See Also

* class [UploadSettings](../UploadSettings.md)