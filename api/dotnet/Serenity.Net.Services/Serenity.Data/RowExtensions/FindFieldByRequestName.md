# RowExtensions.FindFieldByRequestName method

Finds a field by a name that comes from a request. It is the same as [`FindFieldByPublicName`](./FindFieldByPublicName.md), or as [`FindFieldByPropertyOrFieldName`](./FindFieldByPropertyOrFieldName.md) if [`AllowFieldNamesInRequests`](../EntitySettings/AllowFieldNamesInRequests.md) is on.

```csharp
public static Field? FindFieldByRequestName(this IRow row, string? name)
```

| parameter | description |
| --- | --- |
| row | The row. |
| name | The name in the request. |

## Return Value

The matching field, or `null` if no eligible field matches.

## See Also

* class [Field](../Field.md)
* interface [IRow](../IRow.md)
* class [RowExtensions](../RowExtensions.md)