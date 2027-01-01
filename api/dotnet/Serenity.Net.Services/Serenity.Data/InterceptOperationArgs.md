# InterceptOperationArgs record
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Base arguments shared by intercepted operations.

```csharp
public abstract record InterceptOperationArgs
```

## Public Members

| name | description |
| --- | --- |
| [CancellationToken](InterceptOperationArgs/CancellationToken.md) { get; set; } | Gets or initializes the cancellation token for asynchronous execution. |
| [IsAsync](InterceptOperationArgs/IsAsync.md) { get; set; } | Gets or initializes whether the operation was invoked asynchronously. |

## Protected Members

| name | description |
| --- | --- |
| [InterceptOperationArgs](InterceptOperationArgs/InterceptOperationArgs.md)() | The default constructor. |

## See Also

* **Source:** *[InterceptOperationArgs.cs](https://github.com/serenity-is/Serenity/blob/master/src/services/Data/Interceptors/InterceptOperationArgs.cs)*