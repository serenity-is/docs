# PreCompressedFileProvider constructor

A file provider that serves the pre-compressed (.br or .gz) variant of a file, which a publish creates, to the browsers that accept it

```csharp
public PreCompressedFileProvider(IFileProvider provider, IHttpContextAccessor httpContextAccessor, 
    PreCompressedFileProviderOptions? opt = null)
```

| parameter | description |
| --- | --- |
| provider | The provider of the files, e.g. IWebHostEnvironment.WebRootFileProvider |
| httpContextAccessor | HTTP context accessor |
| opt | Options |

## See Also

* class [PreCompressedFileProviderOptions](../PreCompressedFileProviderOptions.md)
* class [PreCompressedFileProvider](../PreCompressedFileProvider.md)