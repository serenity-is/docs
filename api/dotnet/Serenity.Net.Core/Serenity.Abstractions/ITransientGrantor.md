# ITransientGrantor interface
**namespace:** *[Serenity.Abstractions](../README.md#serenity.abstractions-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Defines a permission service that supports temporarily granting permissions.

```csharp
public interface ITransientGrantor
```

## Members

| name | description |
| --- | --- |
| [GetGranted](ITransientGrantor/GetGranted.md)() | Gets the permissions that were granted via [`Grant`](./ITransientGrantor/Grant.md). |
| [Grant](ITransientGrantor/Grant.md)(…) | Temporarily grants the specified permissions. |
| [GrantAll](ITransientGrantor/GrantAll.md)() | Temporarily grants all permissions. |
| [IsAllGranted](ITransientGrantor/IsAllGranted.md)() | Determines whether all permissions are currently granted via [`GrantAll`](./ITransientGrantor/GrantAll.md). |
| [UndoGrant](ITransientGrantor/UndoGrant.md)() | Reverts the most recent [`Grant`](./ITransientGrantor/Grant.md) or [`GrantAll`](./ITransientGrantor/GrantAll.md) operation. |

## Remarks

A grant applies to the current request. Without a request, it applies to the current asynchronous flow and to the tasks that are started in it, but not to the ones that run at the same time, so undo a grant in the method that made it: a grant or an undo in an async method that is awaited doesn't apply to its caller.

## See Also

* **Source:** *[ITransientGrantor.cs](https://github.com/serenity-is/Serenity/blob/1df3e55e0c8252cd6dd9266ce96dd3cb4d3befc8/src/core/Authorization/ITransientGrantor.cs)*