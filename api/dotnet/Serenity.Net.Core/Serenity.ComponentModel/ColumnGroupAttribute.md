# ColumnGroupAttribute class
**namespace:** *[Serenity.ComponentModel](../README.md#serenity.componentmodel-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Puts the column of a property in a group of columns, which has a header of its own over the headers of its columns. Adjacent columns in the same group share the header, so set it on each of them, with the same name.

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class ColumnGroupAttribute : Attribute, IHasTextKey
```

| parameter | description |
| --- | --- |
| name | The name of the group, or its path, with the names separated by slashes, if it is in other groups. It is `null` for no group. |

## Public Members

| name | description |
| --- | --- |
| [ColumnGroupAttribute](ColumnGroupAttribute/ColumnGroupAttribute.md)(…) | Puts the column of a property in a group of columns, which has a header of its own over the headers of its columns. Adjacent columns in the same group share the header, so set it on each of them, with the same name. |
| [HeaderCssClass](ColumnGroupAttribute/HeaderCssClass.md) { get; set; } | Gets or sets the CSS class of the header of the group. |
| [Hint](ColumnGroupAttribute/Hint.md) { get; set; } | Gets or sets the tooltip of the header of the group. |
| [Name](ColumnGroupAttribute/Name.md) { get; } | Gets the name of the group, or its path if it is in other groups, e.g. "2026/Q1". |
| [TextKey](ColumnGroupAttribute/TextKey.md) { get; set; } | Gets or sets the local text key of the title, if it is not the implied one. |
| [Title](ColumnGroupAttribute/Title.md) { get; set; } | Gets or sets the title of the group, if it is not the same as its name. |
| [UntilNext](ColumnGroupAttribute/UntilNext.md) { get; set; } | Gets or sets whether the columns after this one are also in the group, until the next one with this attribute. |
| [GetPaths](ColumnGroupAttribute/GetPaths.md)() | Gets the paths of the groups that the column is in, from the outermost one, e.g. "2026" and "2026/Q1". |
| const [HintSuffix](ColumnGroupAttribute/HintSuffix.md) | The suffix of the implied local text keys of the hints of the groups. |
| const [TextKeyPrefix](ColumnGroupAttribute/TextKeyPrefix.md) | The prefix of the implied local text keys of the groups. |
| static [GetDefaultTitle](ColumnGroupAttribute/GetDefaultTitle.md)(…) | Gets the title of a group that is not set, which is the last name in its path. |
| static [GetTextKeySuffix](ColumnGroupAttribute/GetTextKeySuffix.md)(…) | Gets the last part of the implied local text key of a group, after the prefix of its columns class, e.g. "ColumnGroups.2026/Q1". It has the slashes of the path, like the keys of the navigation, as a key with dots would be under the one of the outer group, which a JSON file with nested keys can't have. |

## Remarks

The name is also the title of the group, which can be translated with the `ColumnGroups.{Name}` key of the columns class, e.g. `Columns.Northwind.Order.ColumnGroups.Shipping`. The other properties are optional, and are only needed on one of the columns of the group.

## Examples

```csharp
[ColumnGroup("Shipping", Hint = "Where the order is sent")]
public string ShipCity { get; set; }
[ColumnGroup("Shipping")]
public string ShipCountry { get; set; }

[ColumnGroup("2026/Q1")]                        // a group in another one
[ColumnGroup("Shipping", UntilNext = true)]     // also for the columns after it
[ColumnGroup(null)]                             // not in a group, ends a prior one with UntilNext
```

## See Also

* interface [IHasTextKey](../Serenity.Services/IHasTextKey.md)
* **Source:** *[ColumnGroupAttribute.cs](https://github.com/serenity-is/Serenity/blob/0d3542c06896e5ab72352b0f7e0a30dcc590f63e/src/core/ComponentModel/Columns/ColumnGroupAttribute.cs)*