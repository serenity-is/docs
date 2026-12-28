# UserPreferenceEndpoint.Update method

Updates or deletes a user preference.

```csharp
public ServiceResponse Update(IUnitOfWork uow, UserPreferenceUpdateRequest request, 
    IOptions<UserPreferenceOptions>? options = null)
```

| parameter | description |
| --- | --- |
| uow | The unit of work. |
| request | The update request. |
| options | The limits. |

## Return Value

The save response.

## See Also

* class [ServiceResponse](../../../Serenity.Net.Services/Serenity.Services/ServiceResponse.md)
* interface [IUnitOfWork](../../../Serenity.Net.Services/Serenity.Data/IUnitOfWork.md)
* class [UserPreferenceUpdateRequest](../../Serenity.Extensions/UserPreferenceUpdateRequest.md)
* class [UserPreferenceOptions](../../Serenity.Extensions/UserPreferenceOptions.md)
* class [UserPreferenceEndpoint](../UserPreferenceEndpoint.md)