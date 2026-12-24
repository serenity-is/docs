# TemporaryFileHelper class
**namespace:** *[Serenity.IO](../README.md#serenity.io-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Contains helper functions for temporary files and folders.

```csharp
public class TemporaryFileHelper
```

## Public Members

| name | description |
| --- | --- |
| [TemporaryFileHelper](TemporaryFileHelper/TemporaryFileHelper.md)() | The default constructor. |
| static readonly [DefaultAutoExpireTime](TemporaryFileHelper/DefaultAutoExpireTime.md) | By default, files older than this duration are cleared. |
| const [DefaultMaxFilesInDirectory](TemporaryFileHelper/DefaultMaxFilesInDirectory.md) | By default, if more than this many files exist in a directory, the oldest ones over it are deleted, unless they are newer than [`DefaultMinAgeForMaxFiles`](./TemporaryFileHelper/DefaultMinAgeForMaxFiles.md). |
| const [DefaultMaxFilesOfAnyAge](TemporaryFileHelper/DefaultMaxFilesOfAnyAge.md) | By default, if more than this many files exist in a directory, the oldest ones over it are deleted whatever their age is, so that listing the directory does not become slow. |
| const [DefaultMaxTotalSize](TemporaryFileHelper/DefaultMaxTotalSize.md) | By default, if the files in a directory take more than this many bytes (10 GB), the oldest ones are deleted whatever their age is, so that the disk does not become full. |
| static readonly [DefaultMinAgeForMaxFiles](TemporaryFileHelper/DefaultMinAgeForMaxFiles.md) | By default, files newer than this duration are not deleted because of the number of files, as somebody may still have a form open that uses them, unless there are more than [`DefaultMaxFilesOfAnyAge`](./TemporaryFileHelper/DefaultMaxFilesOfAnyAge.md). |
| const [DefaultTemporaryCheckFile](TemporaryFileHelper/DefaultTemporaryCheckFile.md) | A signature file that marks a folder as a temporary folder, ensuring that it actually contains temporary files and can be safely cleaned. |
| static [Delete](TemporaryFileHelper/Delete.md)(…) | Deletes the file at the given path. (2 methods) |
| static [PurgeDirectory](TemporaryFileHelper/PurgeDirectory.md)(…) | Clears a folder based on the specified conditions. (2 methods) |
| static [PurgeDirectoryDefault](TemporaryFileHelper/PurgeDirectoryDefault.md)(…) | Clears a folder based on the default conditions. See [`DefaultAutoExpireTime`](./TemporaryFileHelper/DefaultAutoExpireTime.md), [`DefaultMaxFilesInDirectory`](./TemporaryFileHelper/DefaultMaxFilesInDirectory.md), [`DefaultMinAgeForMaxFiles`](./TemporaryFileHelper/DefaultMinAgeForMaxFiles.md), [`DefaultMaxFilesOfAnyAge`](./TemporaryFileHelper/DefaultMaxFilesOfAnyAge.md) and [`DefaultMaxTotalSize`](./TemporaryFileHelper/DefaultMaxTotalSize.md). |
| static [RandomFileCode](TemporaryFileHelper/RandomFileCode.md)() | Gets a 13 character random code that can be used safely in a file name. |
| static [TryDelete](TemporaryFileHelper/TryDelete.md)(…) | Tries to delete the file at the given path, ignoring any errors. |
| static [TryDeleteMarkedFiles](TemporaryFileHelper/TryDeleteMarkedFiles.md)(…) | Tries to delete all files in a folder that were marked for deletion by [`TryDeleteOrMark`](./TemporaryFileHelper/TryDeleteOrMark.md). |
| static [TryDeleteOrMark](TemporaryFileHelper/TryDeleteOrMark.md)(…) | Tries to delete a file, or marks it for deletion by [`TryDeleteMarkedFiles`](./TemporaryFileHelper/TryDeleteMarkedFiles.md) by creating a ".delete" file. |

## See Also

* **Source:** *[TemporaryFileHelper.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/src/core/IO/TemporaryFileHelper.cs)*