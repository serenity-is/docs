# EsmPathPattern class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

A glob pattern for [`EsmAccessControlOptions`](./EsmAccessControlOptions.md), which matches a path relative to an `esm` folder, or the full request path if it starts with a slash. Supports `**` (any characters), `*` (any characters except a slash) and `?` (a single character except a slash). Matching is case-insensitive.

```csharp
public class EsmPathPattern
```

## Public Members

| name | description |
| --- | --- |
| [EsmPathPattern](EsmPathPattern/EsmPathPattern.md)(…) | Creates a new pattern. |
| [IsFullPath](EsmPathPattern/IsFullPath.md) { get; } | True if the pattern matches the full request path, e.g. it starts with a slash. |
| [Pattern](EsmPathPattern/Pattern.md) { get; } | The glob pattern. |
| [IsMatch](EsmPathPattern/IsMatch.md)(…) | Returns true if the pattern matches the file. |
| static [ParseList](EsmPathPattern/ParseList.md)(…) | Parses semicolon separated patterns. |

## See Also

* **Source:** *[EsmPathPattern.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/EsmAccess/EsmPathPattern.cs)*