# BaseJsonTextsGenerator.GetSiteTarget method

Gets the project of the application itself, which is the one that the generator is in, and whose texts are written to its "texts/resources" folder, as "site.texts", e.g. "site.texts.__.json", which is what the texts of an application are translated from.

```csharp
protected virtual TextsTarget GetSiteTarget()
```

## Return Value

The project of the application itself.

## See Also

* class [TextsTarget](../BaseJsonTextsGenerator.TextsTarget.md)
* class [BaseJsonTextsGenerator](../BaseJsonTextsGenerator.md)