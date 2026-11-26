# UserPreferenceRepository.Retrieve method

Retrieves a user preference, which is empty for a user without an identifier.

```csharp
public UserPreferenceRetrieveResponse Retrieve(IDbConnection connection, 
    UserPreferenceRetrieveRequest request)
```

| parameter | description |
| --- | --- |
| connection | The database connection. |
| request | The retrieve request. |

## Return Value

The retrieve response.

## See Also

* class [UserPreferenceRetrieveResponse](../../Serenity.Extensions/UserPreferenceRetrieveResponse.md)
* class [UserPreferenceRetrieveRequest](../../Serenity.Extensions/UserPreferenceRetrieveRequest.md)
* class [UserPreferenceRepository](../UserPreferenceRepository.md)