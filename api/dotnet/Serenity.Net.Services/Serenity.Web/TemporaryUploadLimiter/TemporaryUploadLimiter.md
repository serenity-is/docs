# TemporaryUploadLimiter constructor (1 of 2)

Creates an instance with the limits of the upload settings.

```csharp
public TemporaryUploadLimiter(IUploadStorage uploadStorage, 
    IOptions<UploadSettings>? settings = null)
```

| parameter | description |
| --- | --- |
| uploadStorage | The upload storage. |
| settings | The upload settings, or null for the defaults. |

## See Also

* interface [IUploadStorage](../IUploadStorage.md)
* class [UploadSettings](../UploadSettings.md)
* class [TemporaryUploadLimiter](../TemporaryUploadLimiter.md)

---

# TemporaryUploadLimiter constructor (2 of 2)

Limits the temporary uploads that are kept for each user, see [`MaxTemporaryFilesPerUser`](../UploadSettings/MaxTemporaryFilesPerUser.md).

```csharp
public TemporaryUploadLimiter(IUploadStorage uploadStorage, int maxFiles, long maxSize)
```

| parameter | description |
| --- | --- |
| uploadStorage | The upload storage. |
| maxFiles | The most files of a user, or zero for any number. |
| maxSize | The most bytes of a user, or zero for any size. |

## See Also

* interface [IUploadStorage](../IUploadStorage.md)
* class [TemporaryUploadLimiter](../TemporaryUploadLimiter.md)