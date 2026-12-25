# SafeCriteriaValidator class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Validates a criteria for allowed field names, operators and SQL injection safety

```csharp
public class SafeCriteriaValidator : BaseCriteriaVisitor
```

## Public Members

| name | description |
| --- | --- |
| [SafeCriteriaValidator](SafeCriteriaValidator/SafeCriteriaValidator.md)() | The default constructor. |
| [Validate](SafeCriteriaValidator/Validate.md)(…) | Validates the specified criteria. |

## Protected Members

| name | description |
| --- | --- |
| virtual [IsValidFieldName](SafeCriteriaValidator/IsValidFieldName.md)(…) | Returns whether a name can be the one of a field, which is a bare identifier by default. |
| override [VisitCriteria](SafeCriteriaValidator/VisitCriteria.md)(…) | Visits the criteria, returning a potentially reworked version. |
| override [VisitFunctionCall](SafeCriteriaValidator/VisitFunctionCall.md)(…) | Visits an allowed function call criteria. |
| override [VisitParam](SafeCriteriaValidator/VisitParam.md)(…) | Visits the parameter criteria. A parameter criteria is just a parameter name. |
| override [VisitValue](SafeCriteriaValidator/VisitValue.md)(…) | Visits the value criteria. |

## Remarks

This validator is intended for criteria supplied by clients, such as criteria deserialized from a `ListRequest`. A criteria instance does not indicate whether it came from JSON or was constructed by application code, so the same restrictions apply in either case. This is not a validator for every criteria expression the framework can generate: aliases (e.g. `T0.Name`), quoted identifiers, and free-form expressions such as `1=1` are intentionally rejected, even when they are otherwise valid framework criteria.

## See Also

* class [BaseCriteriaVisitor](./BaseCriteriaVisitor.md)
* **Source:** *[SafeCriteriaValidator.cs](https://github.com/serenity-is/Serenity/blob/4afbcf70fd221c23f466a52f1ee9e16cd1c4245c/src/services/Data/Criteria/SafeCriteriaValidator.cs)*