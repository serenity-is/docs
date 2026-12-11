# PropertyItemsScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Abstract base class for [`ColumnsScript`](./ColumnsScript.md) and [`FormScript`](./FormScript.md).

```csharp
public abstract class PropertyItemsScript : IGetScriptData, INamedDynamicScript
```

| parameter | description |
| --- | --- |
| scriptName | The script name. |
| type | The columns or form type. |
| propertyProvider | The property item provider. |
| serviceProvider | The service provider. |

## Public Members

| name | description |
| --- | --- |
| [Expiration](PropertyItemsScript/Expiration.md) { get; set; } |  |
| [GroupKey](PropertyItemsScript/GroupKey.md) { get; set; } |  |
| [Permission](PropertyItemsScript/Permission.md) { get; set; } | Permission required to access this script. When null, the script is public. |
| [ScriptName](PropertyItemsScript/ScriptName.md) { get; } |  |
| event [ScriptChanged](PropertyItemsScript/ScriptChanged.md) |  |
| [Changed](PropertyItemsScript/Changed.md)() |  |
| [GetScript](PropertyItemsScript/GetScript.md)() |  |
| [GetScriptData](PropertyItemsScript/GetScriptData.md)() |  |
| [HasPermission](PropertyItemsScript/HasPermission.md)(…) | Returns true if [`Permission`](./PropertyItemsScript/Permission.md) is null, or the current user has it. |
| static [Compact](PropertyItemsScript/Compact.md)(…) | Generates a compact version of the scripts. |
| static [GetDefaultPermission](PropertyItemsScript/GetDefaultPermission.md)(…) | Gets the default permission for a form or columns type, which is the ReadPermission attribute on the row type specified with the BasedOnRow attribute. As with rows, if the row has no ReadPermission, access is denied. |

## Protected Members

| name | description |
| --- | --- |
| [PropertyItemsScript](PropertyItemsScript/PropertyItemsScript.md)(…) | Abstract base class for [`ColumnsScript`](./ColumnsScript.md) and [`FormScript`](./FormScript.md). |
| static [CheckName](PropertyItemsScript/CheckName.md)(…) | Checks the name if it is empty or null. |

## Remarks

Creates a new instance of the class.

## See Also

* interface [IGetScriptData](../../Serenity.Net.Core/Serenity.Web/IGetScriptData.md)
* interface [INamedDynamicScript](../../Serenity.Net.Core/Serenity.Web/INamedDynamicScript.md)
* **Source:** *[PropertyItemsScript.cs](https://github.com/serenity-is/Serenity/blob/2fc7635689c95c42a9a1cf9f1ced37dfcffefed5/src/services/DynamicScript/PropertyItemsScript.cs)*