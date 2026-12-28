# UserPreferenceRepository constructor (1 of 2)

Creates an instance with the default limits.

```csharp
public UserPreferenceRepository(IRequestContext context)
```

| parameter | description |
| --- | --- |
| context | The request context. |

## See Also

* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* class [UserPreferenceRepository](../UserPreferenceRepository.md)

---

# UserPreferenceRepository constructor (2 of 2)

Repository for managing user preferences.

```csharp
public UserPreferenceRepository(IRequestContext context, UserPreferenceOptions? options)
```

| parameter | description |
| --- | --- |
| context | The request context. |
| options | The limits, or null for the default ones. |

## See Also

* interface [IRequestContext](../../../Serenity.Net.Services/Serenity.Services/IRequestContext.md)
* class [UserPreferenceOptions](../../Serenity.Extensions/UserPreferenceOptions.md)
* class [UserPreferenceRepository](../UserPreferenceRepository.md)