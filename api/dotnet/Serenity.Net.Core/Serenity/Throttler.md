# Throttler class
**namespace:** *[Serenity](../README.md#serenity-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Limits the rate of an operation, for example allowing only 10 login attempts per minute.

```csharp
public class Throttler
```

## Public Members

| name | description |
| --- | --- |
| [Throttler](Throttler/Throttler.md)(…) | Initializes a new throttler backed by an in-memory cache. (2 constructors) |
| [CacheKey](Throttler/CacheKey.md) { get; } | Gets the full cache key used to store the throttling state. |
| [Duration](Throttler/Duration.md) { get; } | Gets the sliding window duration. |
| [Key](Throttler/Key.md) { get; } | Gets the logical key identifying the throttled resource. |
| [Limit](Throttler/Limit.md) { get; } | Gets the maximum number of attempts allowed within [`Duration`](./Throttler/Duration.md). |
| [Check](Throttler/Check.md)() | Records an attempt and checks whether the throttling limit has been exceeded. |
| [IsLimitReached](Throttler/IsLimitReached.md)() | Returns true when the limit is reached, so that [`Check`](./Throttler/Check.md) would return false. It doesn't count a hit, e.g. to check before some work that is only counted when it is done. |
| [Reset](Throttler/Reset.md)() | Clears the throttling state for the current key. |

## See Also

* **Source:** *[Throttler.cs](https://github.com/serenity-is/Serenity/blob/d60f0f08addb4bd7854c0058677cacc25089a560/src/core/Authorization/Throttler.cs)*