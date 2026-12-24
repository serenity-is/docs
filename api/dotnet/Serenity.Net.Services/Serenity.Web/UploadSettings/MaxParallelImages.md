# UploadSettings.MaxParallelImages property

How many images are loaded and scaled at the same time, 4 by default, 1 at least. An image takes much more memory than its file. The others wait for their turn for up to 5 seconds, and are refused after that.

```csharp
public int MaxParallelImages { get; set; }
```

## See Also

* class [UploadSettings](../UploadSettings.md)