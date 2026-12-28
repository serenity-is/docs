# UserTextsFile class
**namespace:** *[Serenity.Localization](../README.md#serenity.localization-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Reads and changes the JSON files that have the translations of the users, e.g. `App_Data/texts/user.texts.de.json`.

```csharp
public static class UserTextsFile
```

## Public Members

| name | description |
| --- | --- |
| static [Read](UserTextsFile/Read.md)(…) | Reads the texts of a file. |
| static [Update](UserTextsFile/Update.md)(…) | Changes some texts of a file and keeps the others. The changes of others at the same time are kept too, unless they are made on another server. |
| static [Write](UserTextsFile/Write.md)(…) | Writes a file, whose old texts stay when the application stops before the new ones are complete. |

## See Also

* **Source:** *[UserTextsFile.cs](https://github.com/serenity-is/Serenity/blob/f6e8fbd471acf749bf428fea3e2e6e4ed5117595/common-features/src/extensions/Modules/Localization/UserTextsFile.cs)*