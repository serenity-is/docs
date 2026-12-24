# IReloadTexts.ReloadTexts method

Replaces all the texts with the ones that a method adds to the registry. They are only seen by the method itself until it returns. When it fails, the registry keeps the texts it had.

```csharp
public void ReloadTexts(Action load)
```

| parameter | description |
| --- | --- |
| load | Adds the texts to the registry, on the same thread or in the same asynchronous flow. |

## See Also

* interface [IReloadTexts](../IReloadTexts.md)