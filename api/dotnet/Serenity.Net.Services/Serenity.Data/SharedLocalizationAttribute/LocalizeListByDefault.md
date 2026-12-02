# SharedLocalizationAttribute.LocalizeListByDefault property

If set to true, the list handler (available in Pro.Extensions package) returns the translated values in the language of the user when `ListRequest.Localize` is not set, also in the fields of other rows whose `[Origin]` is a localizable field of this row. `ListRequest.Localize` must then be an empty string to get the original values. The lookup script of the row is translated too, once for each language. Leave it false when code finds the records by their text, e.g. a lookup item by its name.

```csharp
public bool LocalizeListByDefault { get; set; }
```

## See Also

* class [SharedLocalizationAttribute](../SharedLocalizationAttribute.md)