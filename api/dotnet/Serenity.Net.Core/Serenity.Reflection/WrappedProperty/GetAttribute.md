# WrappedProperty.GetAttribute&lt;TAttr&gt; method

Gets the attribute.

```csharp
public TAttr? GetAttribute<TAttr>(AttributeOrigin origin = AttributeOrigin.All)
    where TAttr : Attribute
```

| parameter | description |
| --- | --- |
| TAttr | The type of the attribute. |
| origin | The attribute origin to search. |

## Return Value

The attribute of the specified type, or `null` if none is found. When there is more than one, e.g. another editor type than the one of its interface, it is the closest one: one of the property itself, then of its combination attributes, of the properties it overrides, and of the interfaces it implements.

## Exceptions

| exception | condition |
| --- | --- |
| AmbiguousMatchException | There is more than one that is equally close. |

## See Also

* enum [AttributeOrigin](../../Serenity/AttributeOrigin.md)
* class [WrappedProperty](../WrappedProperty.md)