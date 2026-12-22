# BaseUserRetrieveService.IsValidUserId method

Checks if the specified user ID is valid. By default, it checks if it is not null or empty, and not longer than [`DefaultMaxKeyLength`](./DefaultMaxKeyLength.md).

```csharp
protected virtual bool IsValidUserId(string? userId)
```

| parameter | description |
| --- | --- |
| userId | User ID |

## See Also

* class [BaseUserRetrieveService](../BaseUserRetrieveService.md)