# SharedLocalizationBehavior.IsFieldEditable method

Determines whether the field may be edited by the current user for the current operation, like the save handler does. A translation is only saved for such a field, so that the field permissions can't be bypassed by sending values under `SaveRequest.Localizations`.

```csharp
protected virtual bool IsFieldEditable(ISaveRequestHandler handler, Field field)
```

| parameter | description |
| --- | --- |
| handler | The save request handler. |
| field | The field. |

## See Also

* interface [ISaveRequestHandler](../ISaveRequestHandler.md)
* class [Field](../../Serenity.Data/Field.md)
* class [SharedLocalizationBehavior](../SharedLocalizationBehavior.md)