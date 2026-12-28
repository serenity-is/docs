# UserPreferenceOptions class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

The limits of the preferences that users save, read from the "UserPreferences" section of the settings.

```csharp
public class UserPreferenceOptions
```

## Public Members

| name | description |
| --- | --- |
| [UserPreferenceOptions](UserPreferenceOptions/UserPreferenceOptions.md)() | The default constructor. |
| [MaxCountPerUser](UserPreferenceOptions/MaxCountPerUser.md) { get; set; } | The most preferences a user can have. Defaults to 1,000. Zero or less is no limit. |
| [MaxValueLength](UserPreferenceOptions/MaxValueLength.md) { get; set; } | The most characters a preference can have. Defaults to 1,000,000. Zero or less is no limit. |
| const [SectionKey](UserPreferenceOptions/SectionKey.md) | The default section key in appsettings.json |

## See Also

* **Source:** *[UserPreferenceOptions.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/common-features/src/extensions/Modules/UserPreference/UserPreferenceOptions.cs)*