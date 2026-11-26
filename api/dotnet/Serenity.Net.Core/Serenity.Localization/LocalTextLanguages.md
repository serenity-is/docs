# LocalTextLanguages class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Works out the language that the texts of the code of an assembly are registered for, see [`LocalTextLanguageAttribute`](../Serenity.ComponentModel/LocalTextLanguageAttribute.md) and [`IBaseLanguage`](./IBaseLanguage.md).

```csharp
public static class LocalTextLanguages
```

## Public Members

| name | description |
| --- | --- |
| const [DefaultBaseLanguage](LocalTextLanguages/DefaultBaseLanguage.md) | The language that the texts of Serenity are written in, and the base language when none is set. |
| static [ForAssembly](LocalTextLanguages/ForAssembly.md)(…) | Gets the language that the texts of the code of an assembly are registered for in a registry: the invariant language when the assembly has no [`LocalTextLanguageAttribute`](../Serenity.ComponentModel/LocalTextLanguageAttribute.md), or its language is the base one, else its language, which is then added to the source languages of the registry. |
| static [ForType](LocalTextLanguages/ForType.md)(…) | Gets the language that the texts of the code of a type are registered for in a registry, see [`ForAssembly`](./LocalTextLanguages/ForAssembly.md). |
| static [IsSameLanguage](LocalTextLanguages/IsSameLanguage.md)(…) | Gets whether two languages are the same as far as the texts are concerned, e.g. "en" and "en-US": a language is the same as a regional one of it. |

## See Also

* **Source:** *[LocalTextLanguages.cs](https://github.com/serenity-is/Serenity/blob/c8a492e7ad46c05dbf617811972eb13279e91644/src/core/Localization/LocalTextLanguages.cs)*