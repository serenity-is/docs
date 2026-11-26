# LocalText class
**namespace:** *[Serenity](../README.md#serenity-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Defines a localizable text resource. Contains a local text key and has implicit conversions to and from String.

```csharp
public class LocalText : ILocalText
```

| parameter | description |
| --- | --- |
| key | The local text key. |

## Public Members

| name | description |
| --- | --- |
| [LocalText](LocalText/LocalText.md)(…) | Defines a localizable text resource. Contains a local text key and has implicit conversions to and from String. |
| static readonly [Empty](LocalText/Empty.md) | An empty local text instance, similar to Empty. |
| [Key](LocalText/Key.md) { get; } | Gets the local text key. |
| [ToString](LocalText/ToString.md)(…) | Returns the translation for the current context. |
| const [InvariantLanguageID](LocalText/InvariantLanguageID.md) | The invariant language ID, which is an empty string. |
| const [Literal](LocalText/Literal.md) | An empty local text key, which tells that a text is shown as it is, e.g. a text that is a name. Set it as the `TextKey` of a text attribute, e.g. `[DisplayText("Acme Corporation", TextKey = LocalText.Literal)]`, so that the text is neither used as a key nor registered under the key that its type implies for it, e.g. `Forms.….Field`. A key that is not set is different: the text then takes the implied key, so it can be translated. An empty key is also no key in the texts of the members of an enum and the items of a select editor. |
| static [IsLocalTextKeyCandidate](LocalText/IsLocalTextKeyCandidate.md)(…) | Determines whether the specified text is a candidate for a local text key, optionally restricting to UI key prefixes. |
| static [ResolveFromAttribute](LocalText/ResolveFromAttribute.md)(…) | Resolves the local text key and invariant text for an attribute value. |
| [implicit operator](LocalText/op_Implicit.md) | Implicit conversion from String that creates a new instance of [`LocalText`](./LocalText.md) with the specified key. |

## Remarks

Creates a new [`LocalText`](./LocalText.md) instance that contains the specified local text key.

## See Also

* interface [ILocalText](../Serenity.Localization/ILocalText.md)
* **Source:** *[LocalText.cs](https://github.com/serenity-is/Serenity/blob/61d36dd6c3326b1bdc2aca4af56939e754b4b6b0/src/core/Localization/LocalText.cs)*