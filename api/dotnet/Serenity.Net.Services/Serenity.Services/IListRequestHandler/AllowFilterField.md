# IListRequestHandler.AllowFilterField method

Returns true if the field is allowed to be used in a filter, based on its flags, permissions and SelectLevel.Never.

```csharp
public bool AllowFilterField(Field field)
```

| parameter | description |
| --- | --- |
| field | Field |

## Return Value

True if the field can be used in a filter

## See Also

* class [Field](../../Serenity.Data/Field.md)
* interface [IListRequestHandler](../IListRequestHandler.md)