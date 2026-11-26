# BaseJsonTextsGenerator.TextsTarget class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A project whose texts are in a folder of the source tree, e.g. the web project itself and the projects of the features that it uses.

```csharp
protected sealed class TextsTarget
```

| parameter | description |
| --- | --- |
| assembly | The assembly that has the texts of the project. |
| folder | The folder of the texts of the project, which is either a path that starts from the root of a drive, e.g. "C:\Projects\MyApp\src\MyApp.Web\texts\resources", or one that starts from the folder of the web project, e.g. "texts/resources" for the one of the application itself, or "../MyFeature/texts/resources" for one of a feature project next to it. |
| prefix | The prefix of the files of the project, e.g. "site.texts", for "site.texts.__.json". |

## Public Members

| name | description |
| --- | --- |
| [TextsTarget](BaseJsonTextsGenerator.TextsTarget/TextsTarget.md)(…) | A project whose texts are in a folder of the source tree, e.g. the web project itself and the projects of the features that it uses. |
| [Assembly](BaseJsonTextsGenerator.TextsTarget/Assembly.md) { get; } | Gets the assembly that has the texts of the project. |
| [Folder](BaseJsonTextsGenerator.TextsTarget/Folder.md) { get; } | Gets the folder of the texts of the project. |
| [Prefix](BaseJsonTextsGenerator.TextsTarget/Prefix.md) { get; } | Gets the prefix of the files of the project, e.g. "site.texts". |

## Remarks

Initializes a new instance of the [`TextsTarget`](./BaseJsonTextsGenerator.TextsTarget.md) class.

## See Also

* class [BaseJsonTextsGenerator](./BaseJsonTextsGenerator.md)