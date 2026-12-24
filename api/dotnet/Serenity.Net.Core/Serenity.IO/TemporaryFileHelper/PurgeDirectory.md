# TemporaryFileHelper.PurgeDirectory method (1 of 2)

Clears a folder based on the specified conditions.

```csharp
public static void PurgeDirectory(string directoryToClean, TimeSpan autoExpireTime, 
    int maxFilesInDirectory, string checkFileName, ITemporaryFileSystem? fileSystem = null)
```

| parameter | description |
| --- | --- |
| directoryToClean | The folder to be cleared. |
| autoExpireTime | Files with a creation time older than this are deleted. If passed as Zero, time-based cleanup is skipped. |
| maxFilesInDirectory | If more than this number of files exist, files are deleted starting from oldest to newest. Passing `0` deletes all files; passing `-1` skips file-count-based cleanup. |
| checkFileName | The safety file to check. If specified and it does not exist, the operation is aborted. |
| fileSystem | The file system to use, or `null` to use the physical file system. |

## Remarks

If any errors occur during cleanup, they are ignored and do not raise an exception. Other errors might raise an exception. As errors are ignored, this method cannot guarantee that fewer than the specified number of files will remain in the folder after it ends.

## See Also

* interface [ITemporaryFileSystem](../../Serenity/ITemporaryFileSystem.md)
* class [TemporaryFileHelper](../TemporaryFileHelper.md)

---

# TemporaryFileHelper.PurgeDirectory method (2 of 2)

Clears a folder based on the specified conditions.

```csharp
public static void PurgeDirectory(string directoryToClean, TimeSpan autoExpireTime, 
    int maxFilesInDirectory, string checkFileName, TimeSpan minAgeForMaxFiles, long maxTotalSize, 
    ITemporaryFileSystem? fileSystem = null)
```

| parameter | description |
| --- | --- |
| directoryToClean | The folder to be cleared. |
| autoExpireTime | Files with a creation time older than this are deleted. If passed as Zero, time-based cleanup is skipped. |
| maxFilesInDirectory | If more than this number of files exist, files are deleted starting from oldest to newest. Passing `0` deletes all files; passing `-1` skips file-count-based cleanup. |
| checkFileName | The safety file to check. If specified and it does not exist, the operation is aborted. |
| minAgeForMaxFiles | Files newer than this are not deleted because of *maxFilesInDirectory*, unless it is `0`, or there are more than [`DefaultMaxFilesOfAnyAge`](./DefaultMaxFilesOfAnyAge.md) files. Pass Zero to delete files of any age. |
| maxTotalSize | If the files take more than this number of bytes, files are deleted starting from oldest to newest, whatever their age is. Passing `-1` skips size-based cleanup. |
| fileSystem | The file system to use, or `null` to use the physical file system. |

## Remarks

If any errors occur during cleanup, they are ignored and do not raise an exception. Other errors might raise an exception. As errors are ignored, this method cannot guarantee that the folder is within the limits after it ends.

## See Also

* interface [ITemporaryFileSystem](../../Serenity/ITemporaryFileSystem.md)
* class [TemporaryFileHelper](../TemporaryFileHelper.md)