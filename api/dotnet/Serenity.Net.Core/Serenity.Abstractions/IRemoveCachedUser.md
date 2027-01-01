# IRemoveCachedUser interface
**namespace:** *[Serenity.Abstractions](../README.md#serenity.abstractions-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Removes a cached user entry by identifier or username.

```csharp
public interface IRemoveCachedUser
```

## Members

| name | description |
| --- | --- |
| [RemoveCachedUser](IRemoveCachedUser/RemoveCachedUser.md)(…) | Removes the cached user with the specified identifier and/or username. |

## Remarks

Users are cached in the memory of each server, and this is only for the current one. After a change that the others should see too, e.g. of the ways a user signs in, expire the cache group of the user table.

## See Also

* **Source:** *[IRemoveCachedUser.cs](https://github.com/serenity-is/Serenity/blob/master/src/core/Authorization/IRemoveCachedUser.cs)*