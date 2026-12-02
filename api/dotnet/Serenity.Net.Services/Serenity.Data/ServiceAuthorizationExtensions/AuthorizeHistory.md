# ServiceAuthorizationExtensions.AuthorizeHistory method

Authorizes seeing the history of the records of a row type, by its History, else Read permission attribute.

```csharp
public static void AuthorizeHistory(this IRequestContext context, Type rowType)
```

| parameter | description |
| --- | --- |
| context | Request context |
| rowType | The row type. |

## See Also

* interface [IRequestContext](../../Serenity.Services/IRequestContext.md)
* class [ServiceAuthorizationExtensions](../ServiceAuthorizationExtensions.md)