# IAccountSetupRequirement.Order property

The order of the requirement among the others, the first that a user must do is asked first, e.g. a password change (10) before the setup of two-factor authentication (20).

```csharp
public int Order { get; }
```

## See Also

* interface [IAccountSetupRequirement](../IAccountSetupRequirement.md)