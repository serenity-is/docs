# ResolveLocalTextResult record
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Contains the local text key, invariant text, and fallback behavior resolved from an attribute.

```csharp
public record ResolveLocalTextResult
```

## Public Members

| name | description |
| --- | --- |
| [ResolveLocalTextResult](ResolveLocalTextResult/ResolveLocalTextResult.md)(…) | Initializes a new instance of the [`ResolveLocalTextResult`](./ResolveLocalTextResult.md) record. |
| [IsKey](ResolveLocalTextResult/IsKey.md) { get; } | Whether the resolved key should be used as fallback text. |
| [Key](ResolveLocalTextResult/Key.md) { get; } | The resolved local text key, or `null` if none is available. |
| [Literal](ResolveLocalTextResult/Literal.md) { get; } | Whether the text is shown as it is, as the attribute that gives it has an empty text key, which is no key. Nothing is registered for such a text, and the key that its type would imply for it is not used. |
| [Text](ResolveLocalTextResult/Text.md) { get; } | The invariant text, if specified. |

## See Also

* **Source:** *[ResolveLocalTextResult.cs](https://github.com/serenity-is/Serenity/blob/61d36dd6c3326b1bdc2aca4af56939e754b4b6b0/src/core/Localization/ResolveLocalTextResult.cs)*