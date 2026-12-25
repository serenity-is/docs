# ITemporaryUploadLimiter.Add method

Counts a new temporary file of a user, and deletes the oldest ones of the same user when there are too many of them. A file of a user who is not signed in is not counted.

```csharp
public void Add(ClaimsPrincipal? user, string path, long size)
```

| parameter | description |
| --- | --- |
| user | The user. |
| path | The path of the temporary file. |
| size | The size of the file in bytes. |

## See Also

* interface [ITemporaryUploadLimiter](../ITemporaryUploadLimiter.md)