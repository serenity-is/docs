# DbSettingsAttribute.GetPropertyItemsTextPrefix method

Gets the prefix of the local text keys of the settings of a class: `Forms.`, its section key with dots, and a dot, e.g. `Forms.DbSettings.Site.`. Null when the class has no section key.

```csharp
public string? GetPropertyItemsTextPrefix(Type type)
```

| parameter | description |
| --- | --- |
| type | The type that has the attribute. |

## See Also

* class [DbSettingsAttribute](../DbSettingsAttribute.md)