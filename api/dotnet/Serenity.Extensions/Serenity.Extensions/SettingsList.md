# SettingsList class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Splits a list that a setting holds as a single text, e.g. "admin, ops", separated by commas, semicolons or white space. A text, unlike an array, replaces the value of a setting as a whole in every settings file and environment variable, where the items of an array would be merged by their index.

```csharp
public static class SettingsList
```

## Public Members

| name | description |
| --- | --- |
| static [Split](SettingsList/Split.md)(…) | Splits a list into its items, without empty ones. |

## See Also

* **Source:** *[SettingsList.cs](https://github.com/serenity-is/Serenity/blob/174354431e3bb90c931c91f661b8613433e4fbf2/common-features/src/extensions/Modules/Authorization/SettingsList.cs)*