# IImpersonationPolicy interface
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Decides whether a user can impersonate another one, see [`IImpersonationManager`](./IImpersonationManager.md): a denial of any policy wins, else at least one must allow it, so nobody can impersonate unless a policy says so. The default one of Pro (`DefaultImpersonationPolicy`) allows the holders of a permission, and denies the super admins as targets; an application adds its own, e.g. one that lets a teacher impersonate the own students, with `services.TryAddEnumerable(ServiceDescriptor.Singleton<IImpersonationPolicy, MyPolicy>())`.

```csharp
public interface IImpersonationPolicy
```

## Members

| name | description |
| --- | --- |
| [Check](IImpersonationPolicy/Check.md)(…) | Decides whether the impersonator, the current user, can impersonate the target. It is asked at the start, and again at each request of the impersonation, which ends when it isn't allowed anymore. So it should be fast, and use *impersonator* instead of the user of the HTTP context. |

## See Also

* **Source:** *[IImpersonationPolicy.cs](https://github.com/serenity-is/Serenity/blob/8e5d2781e1133d82c161f3ea0b0c7f632db28877/common-features/src/extensions/Modules/Impersonation/IImpersonationPolicy.cs)*