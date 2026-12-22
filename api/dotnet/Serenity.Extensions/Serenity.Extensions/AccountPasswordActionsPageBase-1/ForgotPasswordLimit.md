# AccountPasswordActionsPageBase&lt;TUserRow&gt;.ForgotPasswordLimit property

How many reset password emails a user can get in [`ForgotPasswordLimitDuration`](./ForgotPasswordLimitDuration.md), whoever asks for them, 3 by default. Zero or less means no limit.

```csharp
protected virtual int ForgotPasswordLimit { get; }
```

## See Also

* class [AccountPasswordActionsPageBase&lt;TUserRow&gt;](../AccountPasswordActionsPageBase-1.md)