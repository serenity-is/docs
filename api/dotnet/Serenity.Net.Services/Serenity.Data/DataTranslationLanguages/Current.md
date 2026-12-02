# DataTranslationLanguages.Current method

Gets the language of the current UI culture and its fallback languages.

```csharp
public static string[] Current(ILocalTextRegistry? localTextRegistry)
```

| parameter | description |
| --- | --- |
| localTextRegistry | The local text registry, for the fallback languages, or null for the parent cultures. |

## See Also

* interface [ILocalTextRegistry](../../../Serenity.Net.Core/Serenity.Abstractions/ILocalTextRegistry.md)
* class [DataTranslationLanguages](../DataTranslationLanguages.md)