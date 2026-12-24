# IImpersonator interface
**namespace:** *[Serenity.Abstractions](../README.md#serenity.abstractions-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Defines a service that supports temporary user impersonation.

```csharp
public interface IImpersonator
```

## Members

| name | description |
| --- | --- |
| [Impersonate](IImpersonator/Impersonate.md)(…) | Temporarily impersonates the specified user. |
| [UndoImpersonate](IImpersonator/UndoImpersonate.md)() | Ends the most recent impersonation and restores the previous principal. |

## Remarks

It applies to the current request. Without a request, it applies to the current asynchronous flow and to the tasks that are started in it, but not to the ones that run at the same time, so undo it in the method that started it: a call in an async method that is awaited doesn't apply to its caller.

## See Also

* **Source:** *[IImpersonator.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/Authorization/IImpersonator.cs)*