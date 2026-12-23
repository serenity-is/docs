# BaseUniqueConstraintSaveBehavior class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Base class for unique constraint save behaviors (e.g. [`UniqueFieldSaveBehavior`](./UniqueFieldSaveBehavior.md) and [`UniqueConstraintSaveBehavior`](./UniqueConstraintSaveBehavior.md)). Contains the shared query building and validation logic, with virtual hooks so applications can customize how the pre-check query is built, for example to apply row-level (tenant/owner) scoping so the pre-check matches the actual database unique constraint.

```csharp
public abstract class BaseUniqueConstraintSaveBehavior : BaseSaveBehaviorAsync, ISaveBehaviorSync, 
    IUndeleteBehaviorAsync, IUndeleteBehaviorSync
```

## Protected Members

| name | description |
| --- | --- |
| [BaseUniqueConstraintSaveBehavior](BaseUniqueConstraintSaveBehavior/BaseUniqueConstraintSaveBehavior.md)() | The default constructor. |
| virtual [BuildUndeleteUniqueConstraintQuery](BaseUniqueConstraintSaveBehavior/BuildUndeleteUniqueConstraintQuery.md)(…) | Builds the query that is used to check the unique constraint before an undelete. If a derived class overrides [`BuildUniqueConstraintQuery`](./BaseUniqueConstraintSaveBehavior/BuildUniqueConstraintQuery.md), e.g. to apply tenant scoping, it should override this too. |
| virtual [BuildUniqueConstraintQuery](BaseUniqueConstraintSaveBehavior/BuildUniqueConstraintQuery.md)(…) | Builds the query used to check the unique constraint. Override this method to customize the pre-check, for example to add row-level scoping (tenant/owner filters) so that the check matches the actual database unique constraint, or to skip the pre-check entirely. |
| virtual [ValidateUndeleteUniqueConstraint](BaseUniqueConstraintSaveBehavior/ValidateUndeleteUniqueConstraint.md)(…) | Throws a unique violation error if there is another record with the same values as the one that is undeleted. The deleted records are not in the check, so it is only needed if they were not in the check of the save. |
| virtual [ValidateUndeleteUniqueConstraintAsync](BaseUniqueConstraintSaveBehavior/ValidateUndeleteUniqueConstraintAsync.md)(…) |  |
| virtual [ValidateUniqueConstraint](BaseUniqueConstraintSaveBehavior/ValidateUniqueConstraint.md)(…) | Validates that no record violates the unique constraint defined by the passed fields. |
| virtual [ValidateUniqueConstraintAsync](BaseUniqueConstraintSaveBehavior/ValidateUniqueConstraintAsync.md)(…) | Asynchronous version of [`ValidateUniqueConstraint`](./BaseUniqueConstraintSaveBehavior/ValidateUniqueConstraint.md). |
| static [UniqueViolation](BaseUniqueConstraintSaveBehavior/UniqueViolation.md)(…) | Creates the validation error that is thrown when a unique constraint is violated. |

## See Also

* class [BaseSaveBehaviorAsync](./BaseSaveBehaviorAsync.md)
* interface [ISaveBehaviorSync](./ISaveBehaviorSync.md)
* interface [IUndeleteBehaviorAsync](./IUndeleteBehaviorAsync.md)
* interface [IUndeleteBehaviorSync](./IUndeleteBehaviorSync.md)
* **Source:** *[BaseUniqueConstraintSaveBehavior.cs](https://github.com/serenity-is/Serenity/blob/f70b4fb2e851606d7aa0b48022f2ffc6edb92d90/src/services/RequestHandlers/IntegratedFeatures/UniqueConstraints/BaseUniqueConstraintSaveBehavior.cs)*