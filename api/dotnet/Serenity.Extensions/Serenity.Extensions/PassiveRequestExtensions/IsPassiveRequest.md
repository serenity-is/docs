# PassiveRequestExtensions.IsPassiveRequest method

Gets whether a request is one that a page made by itself. The routing has to run before, as it does in front of the authentication.

```csharp
public static bool IsPassiveRequest(this HttpContext context)
```

| parameter | description |
| --- | --- |
| context | The context of the request. |

## See Also

* class [PassiveRequestExtensions](../PassiveRequestExtensions.md)