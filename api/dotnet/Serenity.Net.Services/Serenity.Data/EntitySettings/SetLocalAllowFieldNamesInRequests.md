# EntitySettings.SetLocalAllowFieldNamesInRequests method

Sets [`AllowFieldNamesInRequests`](./AllowFieldNamesInRequests.md) for the current thread and async context. Useful for unit tests.

```csharp
public static bool? SetLocalAllowFieldNamesInRequests(bool? value)
```

| parameter | description |
| --- | --- |
| value | The value, or null to use the global one. |

## Return Value

The old local value, if any.

## See Also

* class [EntitySettings](../EntitySettings.md)