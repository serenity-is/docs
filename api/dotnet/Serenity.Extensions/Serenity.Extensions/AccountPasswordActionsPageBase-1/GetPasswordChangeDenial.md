# AccountPasswordActionsPageBase&lt;TUserRow&gt;.GetPasswordChangeDenial method

Gets why a user can't change or reset the password here, e.g. as it is the one of a directory, or null when the user can. By default it asks the [`IPasswordChangePolicy`](../IPasswordChangePolicy.md)s.

```csharp
protected virtual string? GetPasswordChangeDenial(string? userId)
```

| parameter | description |
| --- | --- |
| userId | The ID of the user. |

## Return Value

The message, or null.

## See Also

* class [AccountPasswordActionsPageBase&lt;TUserRow&gt;](../AccountPasswordActionsPageBase-1.md)