# EmailSender.IsConnectionError method

Gets whether an error of a send is one of the mail server and not of the email, e.g. as it can't be reached, or refuses the username and password, so that another email would fail too.

```csharp
public static bool IsConnectionError(Exception? exception)
```

| parameter | description |
| --- | --- |
| exception | The error. |

## See Also

* class [EmailSender](../EmailSender.md)