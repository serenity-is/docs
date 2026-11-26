# BaseJsonTextsGenerator.EnsureProjectFolder method

Checks that the folder that the application is run from is the folder of its project, which the generator assumes, as it writes the texts of the application there, and throws when it is not, rather than write a folder of texts somewhere else.

```csharp
protected virtual void EnsureProjectFolder()
```

## Exceptions

| exception | condition |
| --- | --- |
| InvalidOperationException | The folder is not the one of the project of the application. |

## See Also

* class [BaseJsonTextsGenerator](../BaseJsonTextsGenerator.md)