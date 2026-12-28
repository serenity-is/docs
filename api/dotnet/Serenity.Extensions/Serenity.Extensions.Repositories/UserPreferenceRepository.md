# UserPreferenceRepository class
**namespace:** *[Serenity.Extensions.Repositories](../README.md#serenity.extensions.repositories-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Repository for managing user preferences.

```csharp
public class UserPreferenceRepository : BaseRepository
```

| parameter | description |
| --- | --- |
| context | The request context. |
| options | The limits, or null for the default ones. |

## Public Members

| name | description |
| --- | --- |
| [UserPreferenceRepository](UserPreferenceRepository/UserPreferenceRepository.md)(…) | Repository for managing user preferences. (2 constructors) |
| [Retrieve](UserPreferenceRepository/Retrieve.md)(…) | Retrieves a user preference, which is empty for a user without an identifier. |
| [Update](UserPreferenceRepository/Update.md)(…) | Updates or deletes a user preference of the current user. |

## Protected Members

| name | description |
| --- | --- |
| virtual [GetUserId](UserPreferenceRepository/GetUserId.md)() | Gets the id of the current user, converted to the type of the user ID field, or null when the user has no identifier, e.g. when not logged in, as preferences are kept per user. |

## See Also

* class [BaseRepository](../../Serenity.Net.Services/Serenity.Services/BaseRepository.md)
* **Source:** *[UserPreferenceRepository.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/UserPreference/UserPreferenceRepository.cs)*