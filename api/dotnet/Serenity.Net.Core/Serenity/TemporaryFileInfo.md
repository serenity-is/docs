# TemporaryFileInfo class
**namespace:** *[Serenity](../README.md#serenity-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Represents basic information about a temporary file, as used by [`TemporaryFileHelper`](../Serenity.IO/TemporaryFileHelper.md).

```csharp
public class TemporaryFileInfo
```

## Public Members

| name | description |
| --- | --- |
| [TemporaryFileInfo](TemporaryFileInfo/TemporaryFileInfo.md)() | The default constructor. |
| [CreationTime](TemporaryFileInfo/CreationTime.md) { get; set; } | Gets or sets the creation time of the file. |
| [FullName](TemporaryFileInfo/FullName.md) { get; set; } | Gets or sets the full name of the file, including its directory. |
| [Name](TemporaryFileInfo/Name.md) { get; set; } | Gets or sets the name of the file. |
| [Size](TemporaryFileInfo/Size.md) { get; set; } | Gets or sets the size of the file in bytes, or null if it isn't known without asking for each file. |

## See Also

* **Source:** *[TemporaryFileInfo.cs](https://github.com/serenity-is/Serenity/blob/30a925db3b6e7312f835f3444007138f40d1b062/src/core/IO/TemporaryFileInfo.cs)*