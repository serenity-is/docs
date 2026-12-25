# Throttler.IsLimitReached method

Returns true when the limit is reached, so that [`Check`](./Check.md) would return false. It doesn't count a hit, e.g. to check before some work that is only counted when it is done.

```csharp
public bool IsLimitReached()
```

## See Also

* class [Throttler](../Throttler.md)