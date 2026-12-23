# ValueCriteria class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Criteria object with one value

```csharp
public class ValueCriteria : BaseCriteria
```

| parameter | description |
| --- | --- |
| value | The value. |

## Public Members

| name | description |
| --- | --- |
| [ValueCriteria](ValueCriteria/ValueCriteria.md)(…) | Criteria object with one value |
| [RawValue](ValueCriteria/RawValue.md) { get; set; } | Gets the value as it was in the source, which is the same as [`Value`](./ValueCriteria/Value.md) except for a criteria read from JSON: a string that looks like a date is a DateTime in [`Value`](./ValueCriteria/Value.md), and still the original string here. Use this one to compare with a text column. |
| [Value](ValueCriteria/Value.md) { get; } | Gets the value. |
| override [ToString](ValueCriteria/ToString.md)(…) | Converts the criteria to string. |

## Remarks

Initializes a new instance of the [`ValueCriteria`](./ValueCriteria.md) class.

## See Also

* class [BaseCriteria](./BaseCriteria.md)
* **Source:** *[ValueCriteria.cs](https://github.com/serenity-is/Serenity/blob/a0f0aa1b6b32d98f970367c7994967eafc23839d/src/services/Data/Criteria/ValueCriteria.cs)*