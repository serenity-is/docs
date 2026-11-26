# BaseJsonTextsGenerator class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Regenerates the JSON texts of the projects of an application: the base template of the texts of each project, `*.texts.__.json`, from the local texts in its assembly, and the other languages from it, keeping the translations that are there. An application derives from this class and says which feature projects it has, see [`GetFeatureTargets`](./BaseJsonTextsGenerator/GetFeatureTargets.md), and runs it from the command line, e.g. with `json-texts`, see [`RunIf`](./BaseJsonTextsGenerator/RunIf.md), or from a module initializer, so that a new project can have the texts of its own.

```csharp
public abstract class BaseJsonTextsGenerator
```

| parameter | description |
| --- | --- |
| projectFolder | The folder of the project of the application, or null for the one that the application is run from, which is the project folder of it when it is run from there, e.g. with `dotnet run --project YourProject.Web`, or from its folder with `dotnet YourProject.Web.dll json-texts`. |

## Public Members

| name | description |
| --- | --- |
| [ProjectFolder](BaseJsonTextsGenerator/ProjectFolder.md) { get; } | Gets the folder of the project of the application, e.g. "…/YourProject.Web", which the application is run from by default, as its texts are in it. |
| virtual [Run](BaseJsonTextsGenerator/Run.md)() | Regenerates the json texts of the projects of the application, which are the ones that [`GetFeatureTargets`](./BaseJsonTextsGenerator/GetFeatureTargets.md) and [`GetSiteTarget`](./BaseJsonTextsGenerator/GetSiteTarget.md) return, in the folder of the project that it is run from, see [`EnsureProjectFolder`](./BaseJsonTextsGenerator/EnsureProjectFolder.md). |
| virtual [RunIf](BaseJsonTextsGenerator/RunIf.md)(…) | Runs the generator when the first argument is [`Command`](./BaseJsonTextsGenerator/Command.md), as the dynamic data generator does for its own command, so that the application can exit with the code that it returns. |
| const [Command](BaseJsonTextsGenerator/Command.md) | The command that runs the generator, which an application passes to [`RunIf`](./BaseJsonTextsGenerator/RunIf.md). |
| const [TemplateComment](BaseJsonTextsGenerator/TemplateComment.md) | The comment that the template of a project starts with, which tells that nothing else in it is to be changed. |
| static [UpdateOutOfDateTranslations](BaseJsonTextsGenerator/UpdateOutOfDateTranslations.md)(…) | Keeps the list of the translations that are out of date, as the text of their key changed after they were made, in a file next to the texts of the project, which is ignored at runtime like the template. A translation is kept in the language files as it is, as an old one is still better than the one of the template, and it is listed with the text it was made for until someone changes it. An entry is removed when the translation is changed or emptied, the text is back to the old one, or the key is gone, and the file is removed when nothing is left. |

## Protected Members

| name | description |
| --- | --- |
| [BaseJsonTextsGenerator](BaseJsonTextsGenerator/BaseJsonTextsGenerator.md)(…) | Regenerates the JSON texts of the projects of an application: the base template of the texts of each project, `*.texts.__.json`, from the local texts in its assembly, and the other languages from it, keeping the translations that are there. An application derives from this class and says which feature projects it has, see [`GetFeatureTargets`](./BaseJsonTextsGenerator/GetFeatureTargets.md), and runs it from the command line, e.g. with `json-texts`, see [`RunIf`](./BaseJsonTextsGenerator/RunIf.md), or from a module initializer, so that a new project can have the texts of its own. |
| virtual [EnsureProjectFolder](BaseJsonTextsGenerator/EnsureProjectFolder.md)() | Checks that the folder that the application is run from is the folder of its project, which the generator assumes, as it writes the texts of the application there, and throws when it is not, rather than write a folder of texts somewhere else. |
| virtual [GetFeatureTargets](BaseJsonTextsGenerator/GetFeatureTargets.md)() | Gets the projects of the features that the application uses, whose texts are written along with the ones of the application itself, before them, so that a text that the application has as well is its own. An application that has no such projects, e.g. one that uses them as packages, which have their templates in them, has none. |
| virtual [GetSiteTarget](BaseJsonTextsGenerator/GetSiteTarget.md)() | Gets the project of the application itself, which is the one that the generator is in, and whose texts are written to its "texts/resources" folder, as "site.texts", e.g. "site.texts.__.json", which is what the texts of an application are translated from. |
| virtual [GetUserTargets](BaseJsonTextsGenerator/GetUserTargets.md)() | Gets the folders of the texts that an application has in it, e.g. the ones that its users add through the translation page, which are read for the translations of a key, but are not written by the generator. It is the "App_Data/texts" folder of the project of the application, which is where the translation page puts them. |
| virtual [ShouldResetTranslation](BaseJsonTextsGenerator/ShouldResetTranslation.md)(…) | Whether a translation of a key is to be reset, as it can not be what the text of the key needs, e.g. one that lost the placeholders of it, which would show a text without them. |
| class [TextsTarget](BaseJsonTextsGenerator.TextsTarget.md) | A project whose texts are in a folder of the source tree, e.g. the web project itself and the projects of the features that it uses. |

## Remarks

The template of a project is what its texts are translated from, and what the constants of its text keys are written from, see the TextKeys of a project, so that a key that the code uses is a key that the application has. A project that has no template, e.g. one that is not generated with this one, is not a matter for the texts of the application, as the ones of another project are not, and it is skipped.

Initializes a new instance of the [`BaseJsonTextsGenerator`](./BaseJsonTextsGenerator.md) class.

## See Also

* **Source:** *[BaseJsonTextsGenerator.cs](https://github.com/serenity-is/Serenity/blob/307e5aab2d5bb91d457b8ba272c7629cf79fc661/common-features/src/extensions/Modules/Localization/BaseJsonTextsGenerator.cs)*