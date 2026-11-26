# BaseJsonTextsGenerator.GetFeatureTargets method

Gets the projects of the features that the application uses, whose texts are written along with the ones of the application itself, before them, so that a text that the application has as well is its own. An application that has no such projects, e.g. one that uses them as packages, which have their templates in them, has none.

```csharp
protected virtual IEnumerable<TextsTarget> GetFeatureTargets()
```

## Return Value

The projects of the features, whose folders are either paths that start from the root of a drive, or ones that start from the folder of the web project, e.g. "../MyFeature/texts/resources".

## See Also

* class [TextsTarget](../BaseJsonTextsGenerator.TextsTarget.md)
* class [BaseJsonTextsGenerator](../BaseJsonTextsGenerator.md)