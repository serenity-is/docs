# EnumSelectFormatterAttribute constructor (1 of 2)

Creates a new instance of the `EnumSelectFormatterAttribute` class.

```csharp
public EnumSelectFormatterAttribute()
```

## See Also

* class [EnumSelectFormatterAttribute](../EnumSelectFormatterAttribute.md)

---

# EnumSelectFormatterAttribute constructor (2 of 2)

Creates a new instance of the `EnumSelectFormatterAttribute` class for an enum or a StringEnum type, setting [`EnumKey`](./EnumKey.md) to its key, so it does not have to be written by hand, e.g. when the key is inferred from a module attribute.

```csharp
public EnumSelectFormatterAttribute(Type enumType)
```

| parameter | description |
| --- | --- |
| enumType | The enum or string enumeration type. |

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | *enumType* is null. |
| ArgumentOutOfRangeException | *enumType* is neither an enum nor a string enumeration. |

## See Also

* class [EnumSelectFormatterAttribute](../EnumSelectFormatterAttribute.md)