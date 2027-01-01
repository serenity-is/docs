# FileWatcher class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Default file watcher implementation for the physical file system.

```csharp
public class FileWatcher : IDisposable, IFileWatcher
```

## Public Members

| name | description |
| --- | --- |
| [FileWatcher](FileWatcher/FileWatcher.md)(…) | Initializes a new instance of the [`FileWatcher`](./FileWatcher.md) class. |
| [Filter](FileWatcher/Filter.md) { get; } |  |
| [Path](FileWatcher/Path.md) { get; } |  |
| event [Changed](FileWatcher/Changed.md) |  |
| [RaiseChanged](FileWatcher/RaiseChanged.md)(…) |  |

## Protected Members

| name | description |
| --- | --- |
| [Dispose](FileWatcher/Dispose.md)(…) |  |

## See Also

* interface [IFileWatcher](./IFileWatcher.md)
* **Source:** *[FileWatcher.cs](https://github.com/serenity-is/Serenity/blob/master/src/web/Common/FileWatcher.cs)*