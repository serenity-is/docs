# BaseUserRetrieveService.IsValidUsername method

Checks if the specified username is valid. By default, it checks if it is not null or empty, and not longer than [`DefaultMaxKeyLength`](./DefaultMaxKeyLength.md).

```csharp
protected virtual bool IsValidUsername(string? username)
```

| parameter | description |
| --- | --- |
| username | Username |

## See Also

* class [BaseUserRetrieveService](../BaseUserRetrieveService.md)