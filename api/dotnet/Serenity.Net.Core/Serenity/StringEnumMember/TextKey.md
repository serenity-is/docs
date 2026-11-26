# StringEnumMember.TextKey property

Gets the local text key of the member, if it has a text attribute with a key. One that is an empty string is no key: the text of the member is shown as it is, and it is not registered under the key that its enum implies, e.g. for a text that is a name.

```csharp
public string? TextKey { get; }
```

## See Also

* class [StringEnumMember](../StringEnumMember.md)