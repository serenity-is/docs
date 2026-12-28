# ClamAVSettings.MaxStreamSize property

The largest file to scan in bytes, default is 100 MB. A larger file is refused. The StreamMaxLength setting of the ClamAV server, which is also 100 MB by default, has to be at least the same.

```csharp
public long MaxStreamSize { get; set; }
```

## See Also

* class [ClamAVSettings](../ClamAVSettings.md)