# AccountEventEmailHandler.GetViewName method

Gets the view of the email of a kind of event: one of its own when there is one, e.g. `AccountEventEmail.PasswordChanged.cshtml` next to the `AccountEventEmail` view, which an application adds at the same path in its project, else the `AccountEventEmail` view.

```csharp
protected virtual string GetViewName(IServiceProvider services, AccountEventKind kind)
```

| parameter | description |
| --- | --- |
| services | The services, which have the view engine. |
| kind | The kind of the event. |

## See Also

* enum [AccountEventKind](../AccountEventKind.md)
* class [AccountEventEmailHandler](../AccountEventEmailHandler.md)