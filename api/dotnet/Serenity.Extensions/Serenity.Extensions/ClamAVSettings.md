# ClamAVSettings class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Settings for ClamAV

```csharp
public class ClamAVSettings
```

## Public Members

| name | description |
| --- | --- |
| [ClamAVSettings](ClamAVSettings/ClamAVSettings.md)() | The default constructor. |
| [Enabled](ClamAVSettings/Enabled.md) { get; set; } | If ClamAV scanning is enabled |
| [Host](ClamAVSettings/Host.md) { get; set; } | Host to connect to, default is localhost |
| [MaxStreamSize](ClamAVSettings/MaxStreamSize.md) { get; set; } | The largest file to scan in bytes, default is 100 MB. A larger file is refused. The StreamMaxLength setting of the ClamAV server, which is also 100 MB by default, has to be at least the same. |
| [Port](ClamAVSettings/Port.md) { get; set; } | Port to connect to, default is 3310 |
| [TimeoutSeconds](ClamAVSettings/TimeoutSeconds.md) { get; set; } | How many seconds a scan can take, default is 60. A file whose scan takes longer is refused. Zero or less is no limit. |
| const [SectionKey](ClamAVSettings/SectionKey.md) | Default section key for ClamAV |

## See Also

* **Source:** *[ClamAVSettings.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/ClamAV/ClamAVSettings.cs)*