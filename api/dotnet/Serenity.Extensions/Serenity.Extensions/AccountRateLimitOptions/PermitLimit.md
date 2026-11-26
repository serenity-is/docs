# AccountRateLimitOptions.PermitLimit property

Maximum number of requests allowed per client IP address and path within [`WindowSeconds`](./WindowSeconds.md). Default is 20. Keep in mind that users behind the same proxy or NAT share an IP address.

```csharp
public int PermitLimit { get; set; }
```

## See Also

* class [AccountRateLimitOptions](../AccountRateLimitOptions.md)