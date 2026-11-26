# LocalTextLanguages.ForType method

Gets the language that the texts of the code of a type are registered for in a registry, see [`ForAssembly`](./ForAssembly.md).

```csharp
public static string ForType(ILocalTextRegistry registry, Type? type, string languageID = "")
```

| parameter | description |
| --- | --- |
| registry | The registry. |
| type | The type. |
| languageID | The language that the caller asked for; the one of the assembly of the type is used only when this is the invariant language. |

## See Also

* interface [ILocalTextRegistry](../../Serenity.Abstractions/ILocalTextRegistry.md)
* class [LocalTextLanguages](../LocalTextLanguages.md)