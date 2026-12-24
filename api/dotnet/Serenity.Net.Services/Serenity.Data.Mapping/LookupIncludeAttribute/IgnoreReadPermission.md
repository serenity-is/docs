# LookupIncludeAttribute.IgnoreReadPermission property

Set this to `true` to have the property in the lookup script of the row also when its read permission is not the one of the lookup. All users of a lookup script get the same content, so by default it leaves out such a property, including the name property, for everyone. With this, whoever can read the lookup sees its values, so use it only where that is intended. It doesn't change what the services return, and has no effect for the ones that are never selected, e.g. a password hash.

```csharp
public bool IgnoreReadPermission { get; set; }
```

## See Also

* class [LookupIncludeAttribute](../LookupIncludeAttribute.md)