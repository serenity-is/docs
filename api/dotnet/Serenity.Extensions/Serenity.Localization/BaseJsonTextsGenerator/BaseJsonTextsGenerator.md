# BaseJsonTextsGenerator constructor

Regenerates the JSON texts of the projects of an application: the base template of the texts of each project, `*.texts.__.json`, from the local texts in its assembly, and the other languages from it, keeping the translations that are there. An application derives from this class and says which feature projects it has, see [`GetFeatureTargets`](./GetFeatureTargets.md), and runs it from the command line, e.g. with `json-texts`, see [`RunIf`](./RunIf.md), or from a module initializer, so that a new project can have the texts of its own.

```csharp
protected BaseJsonTextsGenerator(string? projectFolder = null)
```

| parameter | description |
| --- | --- |
| projectFolder | The folder of the project of the application, or null for the one that the application is run from, which is the project folder of it when it is run from there, e.g. with `dotnet run --project YourProject.Web`, or from its folder with `dotnet YourProject.Web.dll json-texts`. |

## Remarks

The template of a project is what its texts are translated from, and what the constants of its text keys are written from, see the TextKeys of a project, so that a key that the code uses is a key that the application has. A project that has no template, e.g. one that is not generated with this one, is not a matter for the texts of the application, as the ones of another project are not, and it is skipped.

Initializes a new instance of the [`BaseJsonTextsGenerator`](../BaseJsonTextsGenerator.md) class.

## See Also

* class [BaseJsonTextsGenerator](../BaseJsonTextsGenerator.md)