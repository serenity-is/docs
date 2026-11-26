# TranslationItem.BuiltInText property

The translation the application has in the target language under the user translation, which the target text goes back to when the user translation is removed. It is only set for an item with a user translation: an empty string when the application has no translation of it, and null when it is not known.

```csharp
public string? BuiltInText { get; set; }
```

## See Also

* class [TranslationItem](../TranslationItem.md)