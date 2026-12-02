# WildcardPattern class
**namespace:** *[Serenity](../README.md#serenity-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

A name pattern with wildcards, e.g. "aud_*" or "Northwind.*", which is compiled once and matched many times: * matches any text, and ? one character unless it is turned off. A pattern without wildcards is compared as a string, and "*" matches any name, without a regular expression. The case is ignored by default.

```csharp
public sealed class WildcardPattern
```

## Public Members

| name | description |
| --- | --- |
| [WildcardPattern](WildcardPattern/WildcardPattern.md)(…) | Creates a pattern. |
| [HasWildcards](WildcardPattern/HasWildcards.md) { get; } | Gets whether the pattern has wildcards. |
| [MatchesAll](WildcardPattern/MatchesAll.md) { get; } | Gets whether the pattern matches any name, e.g. "*". |
| [Pattern](WildcardPattern/Pattern.md) { get; } | Gets the pattern as it was written. |
| [IsMatch](WildcardPattern/IsMatch.md)(…) | Gets whether a name matches the pattern. |
| override [ToString](WildcardPattern/ToString.md)() |  |
| static [Create](WildcardPattern/Create.md)(…) | Creates the patterns of some texts, leaving out the empty ones. |
| static [IsMatchAny](WildcardPattern/IsMatchAny.md)(…) | Gets whether any of the patterns matches any of the names. |

## See Also

* **Source:** *[WildcardPattern.cs](https://github.com/serenity-is/Serenity/blob/ced4bb66b04b291f55f1b3c0f9bcae353e46de23/src/core/Helpers/WildcardPattern.cs)*