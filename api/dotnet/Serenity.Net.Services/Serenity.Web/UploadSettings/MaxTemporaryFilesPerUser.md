# UploadSettings.MaxTemporaryFilesPerUser property

How many temporary uploads of a signed-in user, which are not saved to a record yet, are kept, 1000 by default. The oldest ones of the user are deleted when there are more, so that they don't push out the ones of the other users. Zero turns the limit off. Each server counts the ones that it takes.

```csharp
public int MaxTemporaryFilesPerUser { get; set; }
```

## See Also

* class [UploadSettings](../UploadSettings.md)