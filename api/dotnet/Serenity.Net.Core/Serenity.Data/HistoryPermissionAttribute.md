# HistoryPermissionAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Sets the permission to see the history of the records of the row, e.g. its changes in the audit log. Without it, the history of a record needs the read permission of its row ([`ReadPermissionAttribute`](./ReadPermissionAttribute.md)), so everyone who can open a record can see who changed what in it. With it, e.g. `[HistoryPermission("Northwind:Management")]`, only the users with that permission can.

```csharp
[AttributeUsage(AttributeTargets.All)]
public class HistoryPermissionAttribute : PermissionAttributeBase
```

## Public Members

| name | description |
| --- | --- |
| [HistoryPermissionAttribute](HistoryPermissionAttribute/HistoryPermissionAttribute.md)(…) | Initializes a new instance of the [`HistoryPermissionAttribute`](./HistoryPermissionAttribute.md) class. (3 constructors) |

## See Also

* class [PermissionAttributeBase](./PermissionAttributeBase.md)
* **Source:** *[HistoryPermissionAttribute.cs](https://github.com/serenity-is/Serenity/blob/2293509409817b7e5d7de05a4ce7e392d77c1c31/src/core/ComponentModel/Permission/HistoryPermissionAttribute.cs)*