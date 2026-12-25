# TemporaryUploadLimiter.Add method (1 of 2)

```csharp
public void Add(ClaimsPrincipal? user, string path, long size)
```

## See Also

* class [TemporaryUploadLimiter](../TemporaryUploadLimiter.md)

---

# TemporaryUploadLimiter.Add method (2 of 2)

Adds a new upload of a user, and deletes the oldest ones of the same user that are over the limit.

```csharp
public void Add(string userId, string path, long size)
```

## See Also

* class [TemporaryUploadLimiter](../TemporaryUploadLimiter.md)