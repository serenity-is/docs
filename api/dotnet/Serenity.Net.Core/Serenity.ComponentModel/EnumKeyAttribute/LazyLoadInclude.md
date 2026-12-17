# EnumKeyAttribute.LazyLoadInclude property

Makes the enum loaded in the browser when it is first needed, by its key, like a class implementing the `LazyLoadInclude` marker of corelib, e.g. by an enum editor on a page whose scripts don't have the enum, like the Settings page. The server typings generator then generates it even if no other generated type uses it, and the lazy type loader of the project loads it. The layout needs `@Html.LazyTypes()`. Only for an enum, not a [`StringEnum`](../../Serenity/StringEnum.md).

```csharp
public bool LazyLoadInclude { get; set; }
```

## See Also

* class [EnumKeyAttribute](../EnumKeyAttribute.md)