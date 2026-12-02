# LocalTextDataScript class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

Local text data script to access local texts from an external app like mobile.

```csharp
public class LocalTextDataScript : DataScript<IDictionary<string, string>>, ICacheSuffix
```

| parameter | description |
| --- | --- |
| localTextRegistry | The local text registry. |
| localTextPackages | The package list. |
| httpContextAccessor | The HTTP context accessor. |
| permissionFilter | Optional filter for texts by the permissions of the current user. |

## Public Members

| name | description |
| --- | --- |
| [LocalTextDataScript](LocalTextDataScript/LocalTextDataScript.md)(…) | Local text data script to access local texts from an external app like mobile. |
| [CacheSuffix](LocalTextDataScript/CacheSuffix.md) { get; } |  |
| static [GetPackageData](LocalTextDataScript/GetPackageData.md)(…) | Gets a local text package as a dictionary. |

## Protected Members

| name | description |
| --- | --- |
| override [GetData](LocalTextDataScript/GetData.md)() |  |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | One of the arguments is `null`. |

## Remarks

Initializes a new instance of the [`LocalTextDataScript`](./LocalTextDataScript.md) class.

## See Also

* class [DataScript&lt;TData&gt;](../../Serenity.Net.Services/Serenity.Web/DataScript-1.md)
* interface [ICacheSuffix](../../Serenity.Net.Core/Serenity.Web/ICacheSuffix.md)
* **Source:** *[LocalTextDataScript.cs](https://github.com/serenity-is/Serenity/blob/ced4bb66b04b291f55f1b3c0f9bcae353e46de23/src/web/DynamicScript/DynamicScriptTypes/LocalTextDataScript.cs)*