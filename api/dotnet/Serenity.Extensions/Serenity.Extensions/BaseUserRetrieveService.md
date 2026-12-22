# BaseUserRetrieveService class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Base user retrieve service that provides common functionality for user retrieve services.

```csharp
public abstract class BaseUserRetrieveService : IRemoveAll, IRemoveCachedUser, IUserRetrieveService
```

| parameter | description |
| --- | --- |
| cache | Cache |

## Public Members

| name | description |
| --- | --- |
| virtual [ById](BaseUserRetrieveService/ById.md)(…) |  |
| virtual [ByUsername](BaseUserRetrieveService/ByUsername.md)(…) |  |
| virtual [RemoveAll](BaseUserRetrieveService/RemoveAll.md)() |  |
| virtual [RemoveCachedUser](BaseUserRetrieveService/RemoveCachedUser.md)(…) |  |
| static [NormalizeEmail](BaseUserRetrieveService/NormalizeEmail.md)(…) | Gets the normalized form of the specified email, using the same rule as [`NormalizeUsername`](./BaseUserRetrieveService/NormalizeUsername.md). This is the value to store in the field provided by [`INormalizedEmailRow`](./INormalizedEmailRow.md). |
| static [NormalizeUsername](BaseUserRetrieveService/NormalizeUsername.md)(…) | Gets the normalized form of the specified username, which allows looking it up and comparing it case insensitively, without depending on the collation of the database. This is the value to store in the field provided by [`INormalizedUsernameRow`](./INormalizedUsernameRow.md). |

## Protected Members

| name | description |
| --- | --- |
| [BaseUserRetrieveService](BaseUserRetrieveService/BaseUserRetrieveService.md)(…) | Base user retrieve service that provides common functionality for user retrieve services. |
| virtual [GetCachedById](BaseUserRetrieveService/GetCachedById.md)(…) | Gets the cached user by the specified ID. |
| virtual [GetCachedByUsername](BaseUserRetrieveService/GetCachedByUsername.md)(…) | Gets the cached user by the specified username. |
| virtual [GetCacheDuration](BaseUserRetrieveService/GetCacheDuration.md)() | Gets the cache duration for user retrieval. Default is zero, meaning it will be cached indefinitely unless expired by using the cache group key. |
| abstract [GetCacheGroupKey](BaseUserRetrieveService/GetCacheGroupKey.md)() | Gets the cache group key for user retrieval. |
| virtual [GetIdCacheKey](BaseUserRetrieveService/GetIdCacheKey.md)(…) | Gets the cache key for the specified user ID. |
| virtual [GetMissingUserCacheDuration](BaseUserRetrieveService/GetMissingUserCacheDuration.md)() | Gets how long it is remembered that there is no user with an ID or a username. It is short by default, as anyone can try to log in with any number of usernames, and each of them would otherwise stay in the memory. |
| virtual [GetUsernameCacheKey](BaseUserRetrieveService/GetUsernameCacheKey.md)(…) | Gets the cache key for the specified username. |
| virtual [IsValidUserId](BaseUserRetrieveService/IsValidUserId.md)(…) | Checks if the specified user ID is valid. By default, it checks if it is not null or empty, and not longer than [`DefaultMaxKeyLength`](./BaseUserRetrieveService/DefaultMaxKeyLength.md). |
| virtual [IsValidUsername](BaseUserRetrieveService/IsValidUsername.md)(…) | Checks if the specified username is valid. By default, it checks if it is not null or empty, and not longer than [`DefaultMaxKeyLength`](./BaseUserRetrieveService/DefaultMaxKeyLength.md). |
| abstract [LoadById](BaseUserRetrieveService/LoadById.md)(…) | Loads the user by the specified ID from database. |
| abstract [LoadByUsername](BaseUserRetrieveService/LoadByUsername.md)(…) | Loads the user by the specified username from database |
| const [DefaultMaxKeyLength](BaseUserRetrieveService/DefaultMaxKeyLength.md) | The longest user ID or username that is looked up when the size of the column is not known. |

## See Also

* interface [IRemoveAll](../../Serenity.Net.Core/Serenity.Abstractions/IRemoveAll.md)
* interface [IRemoveCachedUser](../../Serenity.Net.Core/Serenity.Abstractions/IRemoveCachedUser.md)
* interface [IUserRetrieveService](../../Serenity.Net.Core/Serenity.Abstractions/IUserRetrieveService.md)
* **Source:** *[BaseUserRetrieveService.cs](https://github.com/serenity-is/Serenity/blob/5fa63609d43de9e3a32b79700904bb63402a1bad/common-features/src/extensions/Modules/Authorization/BaseUserRetrieveService.cs)*