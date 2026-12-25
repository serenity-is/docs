# ColumnCriteriaJsonConverter class
**namespace:** *[Serenity.JsonConverters](../README.md#serenity.jsonconverters-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Deserializes and validates the criteria of a request whose fields are the columns of a table or a query, which can have names that are not identifiers, e.g. `Unit Price`. The other checks are the ones of [`SafeCriteriaValidator`](../Serenity.Data/SafeCriteriaValidator.md).

```csharp
public class ColumnCriteriaJsonConverter : CriteriaJsonConverter
```

## Public Members

| name | description |
| --- | --- |
| [ColumnCriteriaJsonConverter](ColumnCriteriaJsonConverter/ColumnCriteriaJsonConverter.md)() | The default constructor. |
| override [Read](ColumnCriteriaJsonConverter/Read.md)(…) |  |

## Remarks

The names of the fields are not checked here, so use it only for a request whose handler looks each of them up in the columns it knows, and writes its own SQL for them.

## See Also

* class [CriteriaJsonConverter](./CriteriaJsonConverter.md)
* **Source:** *[ColumnCriteriaJsonConverter.cs](https://github.com/serenity-is/Serenity/blob/4afbcf70fd221c23f466a52f1ee9e16cd1c4245c/src/services/Data/Criteria/ColumnCriteriaJsonConverter.cs)*