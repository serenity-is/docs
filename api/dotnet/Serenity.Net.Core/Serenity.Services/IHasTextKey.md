# IHasTextKey interface
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

An interface to provide a text key for localization purposes.

```csharp
public interface IHasTextKey
```

## Members

| name | description |
| --- | --- |
| [TextKey](IHasTextKey/TextKey.md) { get; } | Gets the text key used for localization purposes. A text key that is empty, i.e. [`Literal`](../Serenity/LocalText/Literal.md), means the text is not a local text key: it is neither used as one, nor registered under the key that its type might imply for it, and it is shown as it is, which is what a text that is a name, e.g. of a company, needs. One that is not set leaves the decision to the attribute, which usually implies a key, e.g. "Forms.MyForm.CompanyName". As an attribute is the only way to set a key, an empty one is always a deliberate choice, and it works the same for the members of an enum, whose texts the client gets with the key and the text that its enum carries. |

## See Also

* **Source:** *[IHasTextKey.cs](https://github.com/serenity-is/Serenity/blob/61d36dd6c3326b1bdc2aca4af56939e754b4b6b0/src/core/Interface/IHasTextKey.cs)*