# BaseUserRetrieveService.GetMissingUserCacheDuration method

Gets how long it is remembered that there is no user with an ID or a username. It is short by default, as anyone can try to log in with any number of usernames, and each of them would otherwise stay in the memory.

```csharp
protected virtual TimeSpan GetMissingUserCacheDuration()
```

## See Also

* class [BaseUserRetrieveService](../BaseUserRetrieveService.md)